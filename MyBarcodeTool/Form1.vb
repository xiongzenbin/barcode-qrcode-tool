Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

''' <summary>主窗口：生成 / 识别 / 批量生成。</summary>
Public Class Form1

    ' ================= 常量与状态 =================

    Private Const SizeAutoText As String = "自动（推荐）"
    Private Const SizeCustomText As String = "自定义"

    Private Shared ReadOnly SizePresets As String() = {
        SizeAutoText, "200 × 200", "300 × 300", "400 × 400", "500 × 500",
        "600 × 600", "800 × 800", SizeCustomText}

    Private Shared ReadOnly CharsetNames As String() = {"自动检测", "UTF-8", "GB18030", "GBK", "ISO-8859-1"}
    Private Shared ReadOnly CharsetValues As String() = {"", "UTF-8", "GB18030", "GBK", "ISO-8859-1"}

    Private Shared ReadOnly EcNames As String() = {
        "L（低，约 7%）", "M（中，约 15%）", "Q（较高，约 25%）", "H（高，约 30%）"}
    Private Shared ReadOnly EcValues As String() = {"L", "M", "Q", "H"}

    Private Shared ReadOnly NameTemplates As String() = {
        "{序号}_{内容}", "{内容}", "{序号}_{类型}_{内容}", "{类型}_{序号}_{内容}", "{序号}"}

    Private ReadOnly _settings As AppSettings = AppSettings.Current
    Private _currentImage As Bitmap = Nothing
    Private _zoom As Double = 0.0R              ' 0 表示"适应窗口"
    Private _suppressEvents As Boolean = False
    Private _showTextTouched As Boolean = False ' 用户是否手动改过「显示底部文字」

    Private _batchWorker As BackgroundWorker = Nothing
    Private _batchFailed As New List(Of String())
    Private _batchOutputDir As String = ""

    Private _decodeWorker As BackgroundWorker = Nothing
    Private _gridMenu As ContextMenuStrip = Nothing

    Public Sub New()
        InitializeComponent()
        AppInfo.ApplyIcon(Me)
    End Sub

    ' ================= 初始化 =================

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _suppressEvents = True
        Try
            Me.Text = AppInfo.Title
            Me.MinimumSize = New Size(900, 640)
            lblVersion.Text = "v" & AppInfo.AppVersion & "　开发者：" & AppInfo.Developer
            lblVersion.ToolTipText = AppInfo.AppName & " v" & AppInfo.AppVersion & "　" & AppInfo.CopyrightText &
                                     Environment.NewLine & "开发者：" & AppInfo.Developer & "　邮箱：" & AppInfo.DeveloperEmail

            ' 下拉框选项
            For Each k As BarcodeKind In BarcodeCatalog.Kinds
                cmbType.Items.Add(k)
            Next
            cmbSize.Items.AddRange(SizePresets)
            cmbEC.Items.AddRange(EcNames)
            cmbCharset.Items.AddRange(CharsetNames)
            cmbNameTemplate.Items.AddRange(NameTemplates)

            ' 还原上次设置
            cmbType.SelectedItem = BarcodeCatalog.Find(_settings.GetString("LastKind", "qrcode"))
            SelectComboByText(cmbSize, _settings.GetString("LastSize", SizeAutoText), 0)
            SetNumeric(numWidth, _settings.GetInt("LastWidth", 400), 64, 2000)
            SetNumeric(numHeight, _settings.GetInt("LastHeight", 400), 64, 2000)
            SetNumeric(numMargin, _settings.GetInt("LastMargin", 10), 0, 200)
            SelectComboByText(cmbEC, _settings.GetString("LastEC", "M（中，约 15%）"), 1)
            SetColorButton(btnForeColor, _settings.GetColor("ForeColor", Color.Black))
            SetColorButton(btnBackColor, _settings.GetColor("BackColor", Color.White))

            ' 底部文字设置：用户没手动改过时，一维码默认显示、二维码默认不显示
            cmbTextFont.Items.AddRange(BarcodeService.TextFontChoices)
            SelectComboByText(cmbTextFont, _settings.GetString("TextFont", BarcodeService.DefaultTextFont), 0)
            SetNumeric(numTextSize, _settings.GetInt("TextSize", 20), 8, 72)
            SetNumeric(numTextPad, _settings.GetInt("TextPad", 6), 0, 60)
            _showTextTouched = _settings.GetBool("ShowTextTouched", False)
            chkShowText.Checked = If(_showTextTouched,
                                     _settings.GetBool("ShowText", False),
                                     DefaultShowTextFor(CurrentKind()))

            SelectComboByText(cmbCharset, _settings.GetString("Charset", CharsetNames(0)), 0)
            chkTryHarder.Checked = _settings.GetBool("TryHarder", True)
            chkAutoRotate.Checked = _settings.GetBool("AutoRotate", True)
            chkTryInverted.Checked = _settings.GetBool("TryInverted", True)
            chkMultiCode.Checked = _settings.GetBool("MultiCode", False)
            SelectComboByText(cmbNameTemplate, _settings.GetString("NameTemplate", NameTemplates(0)), 0)
            txtPath.Text = _settings.GetString("LastFolder", "")

            ' 窗口大小与位置
            Dim w As Integer = _settings.GetInt("WinW", 0)
            Dim h As Integer = _settings.GetInt("WinH", 0)
            If w >= Me.MinimumSize.Width AndAlso h >= Me.MinimumSize.Height Then
                Me.Size = New Size(w, h)
            End If
            Dim x As Integer = _settings.GetInt("WinX", Integer.MinValue)
            Dim y As Integer = _settings.GetInt("WinY", Integer.MinValue)
            If x <> Integer.MinValue AndAlso y <> Integer.MinValue Then
                Dim screen As Screen = Screen.FromPoint(New Point(x, y))
                If screen.Bounds.Contains(New Point(x, y)) Then
                    Me.StartPosition = FormStartPosition.Manual
                    Me.Location = New Point(x, y)
                End If
            End If
        Finally
            _suppressEvents = False
        End Try

        BuildResultsContextMenu()
        SetupDragDrop()
        SetupToolTips()
        SyncSizeBoxes()
        UpdateGenHint()
        UpdateDecodeHint()
        UpdateDecodeStatus()
        UpdateListCount()

        lblStatus.Text = "就绪。先在「生成条码 / 二维码」页输入内容，然后点击「生成」。"
        HandleCommandLine()
    End Sub

    ''' <summary>
    ''' 支持安装包里的快捷方式以 "MyBarcodeTool.exe /doc usage|disclaimer" 直接打开内置文档。
    ''' 这样快捷方式的目标仍是 exe，图标就会自动使用应用图标（Windows 的快捷方式图标取自目标文件）。
    ''' </summary>
    Private Sub HandleCommandLine()
        Try
            Dim args As Collections.ObjectModel.ReadOnlyCollection(Of String) = My.Application.CommandLineArgs
            If args Is Nothing OrElse args.Count < 2 Then Return
            If Not String.Equals(args(0).Trim(), "/doc", StringComparison.OrdinalIgnoreCase) Then Return
            Dim which As String = args(1).Trim().ToLowerInvariant()
            BeginInvoke(New Action(Sub()
                                       Select Case which
                                           Case "usage"
                                               mnuUsage.PerformClick()
                                           Case "disclaimer"
                                               mnuDisclaimer.PerformClick()
                                       End Select
                                   End Sub))
        Catch ex As Exception
            AppLog.Write("处理命令行参数", ex)
        End Try
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        SaveSettings()
        If _currentImage IsNot Nothing Then
            picPreview.Image = Nothing
            _currentImage.Dispose()
            _currentImage = Nothing
        End If
        If _gridMenu IsNot Nothing Then
            dgvResults.ContextMenuStrip = Nothing
            _gridMenu.Dispose()
            _gridMenu = Nothing
        End If
    End Sub

    Private Sub SaveSettings()
        Try
            _settings.SetValue("LastKind", If(CurrentKind() IsNot Nothing, CurrentKind().Key, "qrcode"))
            _settings.SetValue("LastSize", CStr(cmbSize.SelectedItem))
            _settings.SetValue("LastWidth", CInt(numWidth.Value))
            _settings.SetValue("LastHeight", CInt(numHeight.Value))
            _settings.SetValue("LastMargin", CInt(numMargin.Value))
            _settings.SetValue("LastEC", CStr(cmbEC.SelectedItem))
            _settings.SetColor("ForeColor", btnForeColor.BackColor)
            _settings.SetColor("BackColor", btnBackColor.BackColor)
            _settings.SetValue("ShowText", chkShowText.Checked)
            _settings.SetValue("ShowTextTouched", _showTextTouched)
            _settings.SetValue("TextFont", CStr(cmbTextFont.SelectedItem))
            _settings.SetValue("TextSize", CInt(numTextSize.Value))
            _settings.SetValue("TextPad", CInt(numTextPad.Value))
            _settings.SetValue("Charset", CStr(cmbCharset.SelectedItem))
            _settings.SetValue("TryHarder", chkTryHarder.Checked)
            _settings.SetValue("AutoRotate", chkAutoRotate.Checked)
            _settings.SetValue("TryInverted", chkTryInverted.Checked)
            _settings.SetValue("MultiCode", chkMultiCode.Checked)
            _settings.SetValue("LastFolder", txtPath.Text.Trim())
            _settings.SetValue("NameTemplate", CStr(cmbNameTemplate.SelectedItem))
            If Me.WindowState = FormWindowState.Normal Then
                _settings.SetValue("WinW", Me.Width)
                _settings.SetValue("WinH", Me.Height)
                _settings.SetValue("WinX", Me.Left)
                _settings.SetValue("WinY", Me.Top)
            End If
            _settings.Save()
        Catch ex As Exception
            AppLog.Write("保存设置", ex)
        End Try
    End Sub

    Private Sub BuildResultsContextMenu()
        _gridMenu = New ContextMenuStrip()
        Dim miCopy As New ToolStripMenuItem("复制识别内容(&C)")
        AddHandler miCopy.Click, Sub()
                                     CopySelectedResult(False)
                                 End Sub
        Dim miCopyRow As New ToolStripMenuItem("复制整行(&R)")
        AddHandler miCopyRow.Click, Sub()
                                        CopySelectedResult(True)
                                    End Sub
        Dim miOpen As New ToolStripMenuItem("打开图片位置(&O)")
        AddHandler miOpen.Click, Sub()
                                     OpenSelectedResultFolder()
                                 End Sub
        Dim miView As New ToolStripMenuItem("查看大图(&V)")
        AddHandler miView.Click, Sub()
                                     ShowSelectedResultImage()
                                 End Sub
        Dim miRemove As New ToolStripMenuItem("移除该行(&D)")
        AddHandler miRemove.Click, Sub()
                                       For Each row As DataGridViewRow In dgvResults.SelectedRows
                                           If Not row.IsNewRow Then dgvResults.Rows.Remove(row)
                                       Next
                                       UpdateDecodeStatus()
                                   End Sub
        _gridMenu.Items.Add(miView)
        _gridMenu.Items.Add(miCopy)
        _gridMenu.Items.Add(miCopyRow)
        _gridMenu.Items.Add(miOpen)
        _gridMenu.Items.Add(New ToolStripSeparator())
        _gridMenu.Items.Add(miRemove)
        dgvResults.ContextMenuStrip = _gridMenu
    End Sub

    Private Sub SetupDragDrop()
        tabDecode.AllowDrop = True
        dgvResults.AllowDrop = True
        AddHandler tabDecode.DragEnter, AddressOf DecodeArea_DragEnter
        AddHandler tabDecode.DragDrop, AddressOf DecodeArea_DragDrop
        AddHandler dgvResults.DragEnter, AddressOf DecodeArea_DragEnter
        AddHandler dgvResults.DragDrop, AddressOf DecodeArea_DragDrop
    End Sub

    Private Sub SetupToolTips()
        ToolTip1.SetToolTip(cmbType, "选择要生成的码制；切换后下方会显示该码制的内容格式要求。")
        ToolTip1.SetToolTip(cmbSize, "自动：二维码头默认 400×400 像素，一维码默认 420×140 像素。")
        ToolTip1.SetToolTip(numMargin, "码周围的静区宽度（像素）。静区太小会导致扫码设备无法识别。")
        ToolTip1.SetToolTip(cmbEC, "QR Code 纠错级别：级别越高越耐污损，但同样内容码面更密。")
        ToolTip1.SetToolTip(btnForeColor, "码点的颜色。深色前景 + 浅色背景识读率最高。")
        ToolTip1.SetToolTip(btnBackColor, "码的底色。请保持与前景色有足够对比度。")
        ToolTip1.SetToolTip(chkShowText, "在码的下方显示内容文字，便于人工核对。一维码默认开启，二维码默认关闭。")
        ToolTip1.SetToolTip(numTextSize, "底部文字的字号（像素）。内容过长时会自动逐级缩小，最低 8 像素。")
        ToolTip1.SetToolTip(cmbTextFont, "底部文字使用的字体。")
        ToolTip1.SetToolTip(numTextPad, "底部文字与条码之间的间距（像素）。")
        ToolTip1.SetToolTip(btnZoomFit, "缩放预览以完整显示整个码。")
        ToolTip1.SetToolTip(btnZoom100, "按图片的真实像素显示（1 像素 = 1 屏幕像素）。")
        ToolTip1.SetToolTip(chkTryHarder, "尝试更多解码路径，可提高模糊 / 破损图片的识别率，速度略慢。")
        ToolTip1.SetToolTip(chkAutoRotate, "自动把图片旋转 90°、180°、270° 后再识别。")
        ToolTip1.SetToolTip(chkTryInverted, "同时尝试反色（浅色码 + 深色底）识别。")
        ToolTip1.SetToolTip(chkMultiCode, "一张图片中可能出现多个码时，逐个全部识别出来。")
        ToolTip1.SetToolTip(cmbCharset, "识别中文乱码时，可手动指定 UTF-8 或 GB18030 重试。")
        ToolTip1.SetToolTip(cmbNameTemplate, "{序号}=行号（4 位），{内容}=内容前 20 字符，{类型}=码类型。")
        ToolTip1.SetToolTip(progressBar, "批量生成进度。")
    End Sub

    ' ================= 生成页 =================

    Private Function CurrentKind() As BarcodeKind
        Return TryCast(cmbType.SelectedItem, BarcodeKind)
    End Function

    Private Sub cmbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbType.SelectedIndexChanged
        If _suppressEvents Then Return
        ' 用户没手动改过「显示底部文字」时，按码制给默认值（一维码开、二维码关）
        If Not _showTextTouched Then
            _suppressEvents = True
            Try
                chkShowText.Checked = DefaultShowTextFor(CurrentKind())
            Finally
                _suppressEvents = False
            End Try
        End If
        SyncSizeBoxes()
        UpdateGenHint()
    End Sub

    Private Sub cmbSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSize.SelectedIndexChanged
        If _suppressEvents Then Return
        SyncSizeBoxes()
        UpdateGenHint()
    End Sub

    Private Sub GenOption_Changed(sender As Object, e As EventArgs) _
        Handles numWidth.ValueChanged, numHeight.ValueChanged, numMargin.ValueChanged,
                cmbEC.SelectedIndexChanged,
                numTextSize.ValueChanged, numTextPad.ValueChanged, cmbTextFont.SelectedIndexChanged
        If _suppressEvents Then Return
        UpdateGenHint()
    End Sub

    Private Sub chkShowText_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowText.CheckedChanged
        If _suppressEvents Then Return
        _showTextTouched = True
        UpdateGenHint()
    End Sub

    ''' <summary>一维码默认显示底部文字，二维码默认不显示。</summary>
    Private Shared Function DefaultShowTextFor(kind As BarcodeKind) As Boolean
        If kind Is Nothing Then Return False
        Return Not kind.TwoDimensional
    End Function

    ''' <summary>按当前界面设置组装生成参数（生成页与批量页共用）。</summary>
    Private Function BuildGenerateOptions() As GenerateOptions
        Dim kind As BarcodeKind = CurrentKind()
        Dim s As Size = ResolveSize(kind)
        Return New GenerateOptions With {
            .Kind = kind,
            .Width = s.Width,
            .Height = s.Height,
            .Margin = CInt(numMargin.Value),
            .ForeColor = btnForeColor.BackColor,
            .BackColor = btnBackColor.BackColor,
            .ErrorCorrection = EcValues(Math.Max(0, cmbEC.SelectedIndex)),
            .ShowText = chkShowText.Checked,
            .TextFontFamily = If(CStr(cmbTextFont.SelectedItem), BarcodeService.DefaultTextFont),
            .TextFontSize = CInt(numTextSize.Value),
            .TextPadding = CInt(numTextPad.Value)
        }
    End Function

    ''' <summary>根据码制与预设，把尺寸框同步成合适的值。</summary>
    Private Sub SyncSizeBoxes()
        Dim kind As BarcodeKind = CurrentKind()
        Dim preset As String = CStr(cmbSize.SelectedItem)
        Dim isCustom As Boolean = String.Equals(preset, SizeCustomText, StringComparison.Ordinal)

        numWidth.Enabled = isCustom
        numHeight.Enabled = isCustom
        cmbEC.Enabled = (kind IsNot Nothing AndAlso kind.Format = ZXing.BarcodeFormat.QR_CODE)

        If Not isCustom Then
            Dim s As Size = ResolveSize(kind)
            _suppressEvents = True
            Try
                SetNumeric(numWidth, s.Width, 64, 2000)
                SetNumeric(numHeight, s.Height, 64, 2000)
            Finally
                _suppressEvents = False
            End Try
        End If
    End Sub

    Private Function ResolveSize(kind As BarcodeKind) As Size
        Dim preset As String = CStr(cmbSize.SelectedItem)
        Dim twoD As Boolean = (kind Is Nothing) OrElse kind.TwoDimensional

        If String.IsNullOrEmpty(preset) OrElse preset = SizeAutoText Then
            Return If(twoD, New Size(400, 400), New Size(420, 140))
        End If
        If preset = SizeCustomText Then
            Return New Size(CInt(numWidth.Value), CInt(numHeight.Value))
        End If

        Dim parts As String() = preset.Split("×"c)
        Dim side As Integer = 400
        If parts.Length > 0 Then Integer.TryParse(parts(0).Trim(), side)
        If side < 64 Then side = 64
        If twoD Then Return New Size(side, side)
        Return New Size(side, Math.Max(80, side \ 3))
    End Function

    Private Sub UpdateGenHint()
        Dim kind As BarcodeKind = CurrentKind()
        If kind Is Nothing Then
            lblGenHint.Text = ""
            Return
        End If
        Dim s As Size = ResolveSize(kind)
        Dim sb As New StringBuilder()
        sb.AppendLine("内容要求：" & kind.Rule)
        sb.AppendLine("示例：" & kind.Sample & "　　|　　当前输出尺寸：" & s.Width & " × " & s.Height & " 像素")
        If chkShowText.Checked Then
            sb.AppendLine("底部文字：开启，字号 " & CInt(numTextSize.Value) & " px、" & CStr(cmbTextFont.SelectedItem) &
                          "，文字画在码下方（不改变图片总尺寸）；一行放不下时自动缩小字号。")
        Else
            sb.AppendLine("底部文字：关闭（一维码默认开启，二维码默认关闭）。")
        End If
        lblGenHint.Text = sb.ToString().TrimEnd()
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        GenerateNow()
    End Sub

    ''' <summary>生成当前内容并显示在预览区。返回是否成功。</summary>
    Private Function GenerateNow() As Boolean
        Dim kind As BarcodeKind = CurrentKind()
        If kind Is Nothing Then
            MessageBox.Show(Me, "请先选择码类型。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return False
        End If

        Dim content As String = txtContent.Text
        Dim problem As String = BarcodeContent.Validate(kind, content)
        If problem IsNot Nothing Then
            MessageBox.Show(Me, problem, "内容不符合要求", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContent.Focus()
            Return False
        End If
        content = BarcodeContent.Normalize(kind, content)

        Dim opt As GenerateOptions = BuildGenerateOptions()

        Cursor = Cursors.WaitCursor
        Dim generated As Bitmap = Nothing
        Try
            generated = BarcodeService.Generate(content, opt)
        Catch ex As Exception
            AppLog.Write("生成", ex)
            Cursor = Cursors.Default
            MessageBox.Show(Me, ex.Message, "生成失败", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            Cursor = Cursors.Default
        End Try

        If _currentImage IsNot Nothing Then
            picPreview.Image = Nothing
            _currentImage.Dispose()
        End If
        _currentImage = generated
        picPreview.Image = _currentImage
        _zoom = 0.0R
        ApplyZoom()

        Dim normalizedNote As String = ""
        If Not String.Equals(content, txtContent.Text.Trim(), StringComparison.Ordinal) Then
            normalizedNote = "（已自动整理为：" & content & "）"
        End If
        lblGenStatus.Text = "生成成功：" & kind.Name & "，" & _currentImage.Width & " × " & _currentImage.Height & " 像素" & normalizedNote
        lblStatus.Text = "已生成 " & kind.Name & "，" & _currentImage.Width & " × " & _currentImage.Height & " 像素。"
        Return True
    End Function

    Private Sub btnCopyImage_Click(sender As Object, e As EventArgs) Handles btnCopyImage.Click
        If _currentImage Is Nothing Then
            MessageBox.Show(Me, "请先生成一个码。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Clipboard.SetDataObject(New Bitmap(_currentImage), True)
            lblStatus.Text = "图片已复制到剪贴板，可直接粘贴到 Word / 聊天窗口。"
        Catch ex As Exception
            AppLog.Write("复制图片", ex)
            MessageBox.Show(Me, "复制到剪贴板失败：" & ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnSaveAs_Click(sender As Object, e As EventArgs) Handles btnSaveAs.Click
        SaveCurrentImage()
    End Sub

    Private Sub SaveCurrentImage()
        If _currentImage Is Nothing Then
            If Not GenerateNow() Then Return
        End If
        If _currentImage Is Nothing Then Return

        Dim kind As BarcodeKind = CurrentKind()
        Using dlg As New SaveFileDialog()
            dlg.Title = "保存条码 / 二维码图片"
            dlg.Filter = "PNG 图片 (*.png)|*.png|JPEG 图片 (*.jpg)|*.jpg|BMP 图片 (*.bmp)|*.bmp|GIF 图片 (*.gif)|*.gif|TIFF 图片 (*.tif)|*.tif"
            dlg.FilterIndex = 1
            dlg.AddExtension = True
            dlg.OverwritePrompt = True
            dlg.FileName = BuildDefaultFileName(kind)
            If Not String.IsNullOrEmpty(_settings.GetString("LastFolder", "")) AndAlso Directory.Exists(_settings.GetString("LastFolder", "")) Then
                dlg.InitialDirectory = _settings.GetString("LastFolder", "")
            End If
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                Dim imgFormat As ImageFormat = BarcodeService.ImageFormatFromExtension(Path.GetExtension(dlg.FileName))
                ' JPEG 不支持透明通道，先铺白底再保存
                If imgFormat.Equals(ImageFormat.Jpeg) Then
                    Using flat As New Bitmap(_currentImage.Width, _currentImage.Height, PixelFormat.Format24bppRgb)
                        Using g As Graphics = Graphics.FromImage(flat)
                            g.Clear(btnBackColor.BackColor)
                            g.DrawImageUnscaled(_currentImage, 0, 0)
                        End Using
                        flat.Save(dlg.FileName, imgFormat)
                    End Using
                Else
                    _currentImage.Save(dlg.FileName, imgFormat)
                End If

                _settings.SetValue("LastFolder", Path.GetDirectoryName(dlg.FileName))
                lblStatus.Text = "已保存：" & dlg.FileName
                If MessageBox.Show(Me, "图片已保存到：" & Environment.NewLine & dlg.FileName & Environment.NewLine & Environment.NewLine & "是否打开所在文件夹？",
                                   "保存成功", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    OpenFolder(Path.GetDirectoryName(dlg.FileName))
                End If
            Catch ex As Exception
                AppLog.Write("保存图片", ex)
                MessageBox.Show(Me, "保存失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Function BuildDefaultFileName(kind As BarcodeKind) As String
        Dim content As String = BarcodeContent.Normalize(kind, txtContent.Text)
        Dim safe As String = BuildSafeName(content, 20)
        Return BuildSafeName(AppInfo.AppName & "_" & If(kind IsNot Nothing, kind.Key, "code") & "_" & safe & "_" & DateTime.Now.ToString("yyyyMMdd_HHmmss"), 120) & ".png"
    End Function

    ' ================= 预览缩放 =================

    Private Sub ApplyZoom()
        If _currentImage Is Nothing Then
            lblZoom.Text = "适应窗口"
            Return
        End If
        If _zoom <= 0.0R Then
            picPreview.Dock = DockStyle.Fill
            picPreview.SizeMode = PictureBoxSizeMode.Zoom
            lblZoom.Text = "适应窗口"
        Else
            picPreview.Dock = DockStyle.None
            picPreview.SizeMode = PictureBoxSizeMode.Zoom
            picPreview.Location = New Point(0, 0)
            picPreview.Size = New Size(Math.Max(16, CInt(_currentImage.Width * _zoom)),
                                       Math.Max(16, CInt(_currentImage.Height * _zoom)))
            lblZoom.Text = CInt(_zoom * 100) & "%"
        End If
    End Sub

    Private Sub btnZoomIn_Click(sender As Object, e As EventArgs) Handles btnZoomIn.Click
        If _currentImage Is Nothing Then Return
        _zoom = If(_zoom <= 0.0R, 1.0R, Math.Min(8.0R, _zoom * 1.25R))
        ApplyZoom()
    End Sub

    Private Sub btnZoomOut_Click(sender As Object, e As EventArgs) Handles btnZoomOut.Click
        If _currentImage Is Nothing Then Return
        _zoom = If(_zoom <= 0.0R, 0.8R, Math.Max(0.1R, _zoom / 1.25R))
        ApplyZoom()
    End Sub

    Private Sub btnZoomFit_Click(sender As Object, e As EventArgs) Handles btnZoomFit.Click
        _zoom = 0.0R
        ApplyZoom()
    End Sub

    Private Sub btnZoom100_Click(sender As Object, e As EventArgs) Handles btnZoom100.Click
        If _currentImage Is Nothing Then Return
        _zoom = 1.0R
        ApplyZoom()
    End Sub

    Private Sub picPreview_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles picPreview.MouseDoubleClick
        If _currentImage Is Nothing Then Return
        _zoom = If(_zoom <= 0.0R, 1.0R, 0.0R)
        ApplyZoom()
    End Sub

    ' ================= 颜色选择 =================

    Private Sub btnForeColor_Click(sender As Object, e As EventArgs) Handles btnForeColor.Click
        PickColor(btnForeColor, "选择码点（前景）颜色")
    End Sub

    Private Sub btnBackColor_Click(sender As Object, e As EventArgs) Handles btnBackColor.Click
        PickColor(btnBackColor, "选择背景颜色")
    End Sub

    Private Sub PickColor(target As Button, title As String)
        Using dlg As New ColorDialog()
            dlg.FullOpen = True
            dlg.AnyColor = True
            dlg.Color = target.BackColor
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                SetColorButton(target, dlg.Color)
                UpdateGenHint()
            End If
        End Using
    End Sub

    Private Shared Sub SetColorButton(btn As Button, color As Color)
        btn.BackColor = color
        btn.Text = ColorText(color)
        btn.ForeColor = If(color.GetBrightness() < 0.5, Color.White, Color.Black)
    End Sub

    Private Shared Function ColorText(color As Color) As String
        If color.ToArgb() = Color.Black.ToArgb() Then Return "黑色"
        If color.ToArgb() = Color.White.ToArgb() Then Return "白色"
        If color.A < 255 Then Return "带透明"
        Return "#" & color.R.ToString("X2") & color.G.ToString("X2") & color.B.ToString("X2")
    End Function

    ' ================= 识别页 =================

    Private Sub UpdateDecodeHint()
        lblDecHint.Text = "支持识别：" & Join(FormatNames(), "、") & vbCrLf &
                          "提示：可把图片文件直接拖到本页；识别结果可双击查看大图，右键可复制内容或打开图片所在位置。"
    End Sub

    Private Function FormatNames() As String()
        Dim names As New List(Of String)
        For Each k As BarcodeKind In BarcodeCatalog.Kinds
            names.Add(k.Name)
        Next
        names.Add("以及 ZXing 支持的其他一维码")
        Return names.ToArray()
    End Function

    Private Sub DecodeArea_DragEnter(sender As Object, e As DragEventArgs)
        If e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) Then
            Dim files As String() = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
            If files IsNot Nothing AndAlso files.Length > 0 AndAlso IsImageFile(files(0)) Then
                e.Effect = DragDropEffects.Copy
                Return
            End If
        End If
        e.Effect = DragDropEffects.None
    End Sub

    Private Sub DecodeArea_DragDrop(sender As Object, e As DragEventArgs)
        If _decodeWorker IsNot Nothing AndAlso _decodeWorker.IsBusy Then Return
        Dim files As String() = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If files Is Nothing OrElse files.Length = 0 Then Return
        Dim images As New List(Of String)
        For Each f As String In files
            If IsImageFile(f) Then images.Add(f)
        Next
        If images.Count = 0 Then
            MessageBox.Show(Me, "拖入的文件中没有可识别的图片。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        TabControl1.SelectedTab = tabDecode
        StartDecode(images.ToArray())
    End Sub

    Private Shared Function IsImageFile(filePath As String) As Boolean
        Select Case Path.GetExtension(filePath).ToLowerInvariant()
            Case ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Private Sub btnAddImages_Click(sender As Object, e As EventArgs) Handles btnAddImages.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "请选择要识别的图片（可按住 Ctrl / Shift 多选）"
            dlg.Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|所有文件|*.*"
            dlg.Multiselect = True
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            StartDecode(dlg.FileNames)
        End Using
    End Sub

    Private Sub btnFromClipboard_Click(sender As Object, e As EventArgs) Handles btnFromClipboard.Click
        If Not Clipboard.ContainsImage() Then
            MessageBox.Show(Me, "剪贴板中没有图片。" & Environment.NewLine & "可先用截图工具截图，再点击本按钮。",
                            AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim source As Image = Nothing
        Try
            source = Clipboard.GetImage()
            If source Is Nothing Then Return
            Using bmp As New Bitmap(source)
                dgvResults.Rows.Clear()
                Dim row As String() = DecodeOneImage(bmp, "剪贴板图片")
                dgvResults.Rows.Add(CType(row, Object()))
                UpdateDecodeStatus()
                lblStatus.Text = "剪贴板图片识别完成。"
            End Using
        Catch ex As Exception
            AppLog.Write("识别剪贴板图片", ex)
            MessageBox.Show(Me, "识别失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If source IsNot Nothing Then source.Dispose()
        End Try
    End Sub

    ''' <summary>识别一张内存位图，返回一行结果（文件名、码类型、内容、耗时）。</summary>
    Private Function DecodeOneImage(bmp As Bitmap, displayName As String) As String()
        Dim ms As Long = 0
        Dim hits As List(Of DecodeHit) = BarcodeService.Decode(bmp, CurrentDecodeOptions(), ms)
        If hits.Count = 0 Then
            Return New String() {displayName, "", "未识别到条码 / 二维码", ms & " ms"}
        End If
        Dim hit As DecodeHit = hits(0)
        Dim text As String = hit.Text.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbCr, " ")
        Dim note As String = If(hits.Count > 1, "（本图共 " & hits.Count & " 个码，此处显示第 1 个）", "")
        Return New String() {displayName, hit.FormatName, text & note, ms & " ms"}
    End Function

    Private Function CurrentDecodeOptions() As DecodeOptions
        Dim idx As Integer = Math.Max(0, cmbCharset.SelectedIndex)
        Return New DecodeOptions With {
            .TryHarder = chkTryHarder.Checked,
            .AutoRotate = chkAutoRotate.Checked,
            .TryInverted = chkTryInverted.Checked,
            .MultiCode = chkMultiCode.Checked,
            .CharacterSet = CharsetValues(idx)
        }
    End Function

    Private Sub StartDecode(files As String())
        dgvResults.Rows.Clear()
        _lastDecodeFiles.Clear()
        For Each f As String In files
            _lastDecodeFiles.Add(f)
        Next
        SetDecodeBusy(True)

        Dim job As New DecodeJob()
        job.Files = files
        job.Options = CurrentDecodeOptions()

        _decodeWorker = New BackgroundWorker()
        _decodeWorker.WorkerReportsProgress = True
        AddHandler _decodeWorker.DoWork, AddressOf DecodeWorker_DoWork
        AddHandler _decodeWorker.ProgressChanged, AddressOf DecodeWorker_Progress
        AddHandler _decodeWorker.RunWorkerCompleted, AddressOf DecodeWorker_Completed
        _decodeWorker.RunWorkerAsync(job)
        lblStatus.Text = "正在识别 " & files.Length & " 张图片..."
    End Sub

    Private Sub DecodeWorker_DoWork(sender As Object, e As DoWorkEventArgs)
        Dim job As DecodeJob = CType(e.Argument, DecodeJob)
        Dim total As Integer = job.Files.Length
        Dim ok As Integer = 0
        Dim fail As Integer = 0

        For i As Integer = 0 To total - 1
            Dim filePath As String = job.Files(i)
            Dim name As String = Path.GetFileName(filePath)
            Dim rows As New List(Of String())
            Try
                Using source As Image = Image.FromFile(filePath)
                    Using bmp As New Bitmap(source)
                        Dim ms As Long = 0
                        Dim hits As List(Of DecodeHit) = BarcodeService.Decode(bmp, job.Options, ms)
                        If hits.Count = 0 Then
                            rows.Add(New String() {name, "", "未识别到条码 / 二维码", ms & " ms"})
                            fail += 1
                        Else
                            ok += 1
                            For Each hit As DecodeHit In hits
                                Dim text As String = hit.Text.Replace(vbCrLf, " ").Replace(vbLf, " ").Replace(vbCr, " ")
                                rows.Add(New String() {name, hit.FormatName, text, ms & " ms"})
                            Next
                        End If
                    End Using
                End Using
            Catch ex As Exception
                AppLog.Write("识别 " & filePath, ex)
                rows.Add(New String() {name, "", "读取失败：" & ex.Message, ""})
                fail += 1
            End Try

            Dim payload As New DecodePayload()
            payload.Rows = rows
            payload.Index = i + 1
            payload.Total = total
            payload.Ok = ok
            payload.Fail = fail
            CType(sender, BackgroundWorker).ReportProgress(CInt((i + 1) * 100 \ Math.Max(1, total)), payload)
        Next

        e.Result = New Integer() {ok, fail, total}
    End Sub

    Private Sub DecodeWorker_Progress(sender As Object, e As ProgressChangedEventArgs)
        Dim p As DecodePayload = TryCast(e.UserState, DecodePayload)
        If p Is Nothing Then Return
        For Each row As String() In p.Rows
            dgvResults.Rows.Add(CType(row, Object()))
        Next
        lblDecStatus.Text = "已处理 " & p.Index & " / " & p.Total & " 张　成功 " & p.Ok & "　失败 " & p.Fail
    End Sub

    Private Sub DecodeWorker_Completed(sender As Object, e As RunWorkerCompletedEventArgs)
        SetDecodeBusy(False)
        If e.Error IsNot Nothing Then
            AppLog.Write("识别任务", e.Error)
            MessageBox.Show(Me, "识别过程中出现错误：" & e.Error.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim r As Integer() = TryCast(e.Result, Integer())
        If r Is Nothing Then Return
        UpdateDecodeStatus()
        lblStatus.Text = "识别完成：共 " & r(2) & " 张，成功 " & r(0) & " 张，未识别 " & r(1) & " 张。"
        If _decodeWorker IsNot Nothing Then
            _decodeWorker.Dispose()
            _decodeWorker = Nothing
        End If
    End Sub

    Private Sub SetDecodeBusy(busy As Boolean)
        btnAddImages.Enabled = Not busy
        btnFromClipboard.Enabled = Not busy
        btnClearResults.Enabled = Not busy
        Cursor = If(busy, Cursors.WaitCursor, Cursors.Default)
    End Sub

    Private Sub UpdateDecodeStatus()
        lblDecStatus.Text = "共 " & dgvResults.Rows.Count & " 条结果"
        btnExportCsv.Enabled = dgvResults.Rows.Count > 0
        btnCopyAll.Enabled = dgvResults.Rows.Count > 0
    End Sub

    Private Sub btnClearResults_Click(sender As Object, e As EventArgs) Handles btnClearResults.Click
        dgvResults.Rows.Clear()
        _lastDecodeFiles.Clear()
        UpdateDecodeStatus()
        lblStatus.Text = "识别结果已清空。"
    End Sub

    Private Sub dgvResults_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResults.CellDoubleClick
        If e.RowIndex < 0 Then Return
        ShowSelectedResultImage()
    End Sub

    Private Sub dgvResults_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvResults.KeyDown
        If e.KeyCode = Keys.Delete AndAlso dgvResults.SelectedRows.Count > 0 Then
            For Each row As DataGridViewRow In dgvResults.SelectedRows
                If Not row.IsNewRow Then dgvResults.Rows.Remove(row)
            Next
            UpdateDecodeStatus()
            e.Handled = True
        End If
    End Sub

    Private Function SelectedRowPath() As String
        If dgvResults.CurrentRow Is Nothing Then Return ""
        For Each f As String In _lastDecodeFiles
            If String.Equals(Path.GetFileName(f), CStr(dgvResults.CurrentRow.Cells(0).Value), StringComparison.OrdinalIgnoreCase) Then
                Return f
            End If
        Next
        Return ""
    End Function

    Private ReadOnly _lastDecodeFiles As New List(Of String)

    Private Sub ShowSelectedResultImage()
        Dim filePath As String = SelectedRowPath()
        If String.IsNullOrEmpty(filePath) OrElse Not File.Exists(filePath) Then
            MessageBox.Show(Me, "找不到对应的图片文件（可能是从剪贴板识别的，或文件已被移动）。",
                            AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Process.Start(New ProcessStartInfo(filePath) With {.UseShellExecute = True})
        Catch ex As Exception
            AppLog.Write("打开图片", ex)
            MessageBox.Show(Me, "无法打开图片：" & ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub OpenSelectedResultFolder()
        Dim filePath As String = SelectedRowPath()
        If String.IsNullOrEmpty(filePath) Then
            MessageBox.Show(Me, "找不到对应的图片文件。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OpenFolder(Path.GetDirectoryName(filePath))
    End Sub

    Private Sub CopySelectedResult(wholeRow As Boolean)
        If dgvResults.CurrentRow Is Nothing Then Return
        Dim row As DataGridViewRow = dgvResults.CurrentRow
        Dim text As String
        If wholeRow Then
            text = CStr(row.Cells(0).Value) & vbTab & CStr(row.Cells(1).Value) & vbTab & CStr(row.Cells(2).Value)
        Else
            text = CStr(row.Cells(2).Value)
        End If
        Try
            Clipboard.SetText(text)
            lblStatus.Text = "已复制到剪贴板。"
        Catch ex As Exception
            AppLog.Write("复制文本", ex)
        End Try
    End Sub

    Private Sub btnCopyAll_Click(sender As Object, e As EventArgs) Handles btnCopyAll.Click
        If dgvResults.Rows.Count = 0 Then Return
        Dim sb As New StringBuilder()
        For Each row As DataGridViewRow In dgvResults.Rows
            If row.IsNewRow Then Continue For
            sb.AppendLine(CStr(row.Cells(0).Value) & vbTab & CStr(row.Cells(1).Value) & vbTab & CStr(row.Cells(2).Value))
        Next
        Try
            Clipboard.SetText(sb.ToString())
            lblStatus.Text = "已复制 " & dgvResults.Rows.Count & " 条识别结果。"
        Catch ex As Exception
            AppLog.Write("复制全部", ex)
            MessageBox.Show(Me, "复制失败：" & ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
        If dgvResults.Rows.Count = 0 Then
            MessageBox.Show(Me, "没有识别结果可以导出，请先识别图片。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using dlg As New SaveFileDialog()
            dlg.Title = "导出识别结果"
            dlg.Filter = "CSV 文件 (*.csv)|*.csv|文本文件 (*.txt)|*.txt"
            dlg.DefaultExt = "csv"
            dlg.AddExtension = True
            dlg.FileName = "识别结果_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return

            Try
                Dim sep As String = If(dlg.FilterIndex = 2, vbTab, ",")
                Using writer As New StreamWriter(dlg.FileName, False, New UTF8Encoding(True))
                    writer.WriteLine("文件名" & sep & "码类型" & sep & "识别内容" & sep & "耗时")
                    For Each row As DataGridViewRow In dgvResults.Rows
                        If row.IsNewRow Then Continue For
                        writer.WriteLine(CsvField(CStr(row.Cells(0).Value), sep) & sep &
                                         CsvField(CStr(row.Cells(1).Value), sep) & sep &
                                         CsvField(CStr(row.Cells(2).Value), sep) & sep &
                                         CsvField(CStr(row.Cells(3).Value), sep))
                    Next
                End Using
                lblStatus.Text = "已导出：" & dlg.FileName
                If MessageBox.Show(Me, "导出成功：" & Environment.NewLine & dlg.FileName & Environment.NewLine & Environment.NewLine & "是否打开所在文件夹？",
                                   "导出完成", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    OpenFolder(Path.GetDirectoryName(dlg.FileName))
                End If
            Catch ex As Exception
                AppLog.Write("导出 CSV", ex)
                MessageBox.Show(Me, "导出失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ''' <summary>CSV 字段转义：包含分隔符、引号、换行时用双引号包裹，内部引号加倍。</summary>
    Private Shared Function CsvField(value As String, separator As String) As String
        Dim v As String = If(value, "")
        If v.IndexOf(separator, StringComparison.Ordinal) >= 0 OrElse
           v.IndexOf(""""c) >= 0 OrElse v.IndexOf(vbCr) >= 0 OrElse v.IndexOf(vbLf) >= 0 OrElse
           v.StartsWith(" ") OrElse v.EndsWith(" ") Then
            Return """" & v.Replace("""", """""") & """"
        End If
        Return v
    End Function

    ' ================= 批量页 =================

    Private Sub txtBatchList_TextChanged(sender As Object, e As EventArgs) Handles txtBatchList.TextChanged
        UpdateListCount()
    End Sub

    Private Sub UpdateListCount()
        lblListCount.Text = "共 " & ParseBatchLines(txtBatchList.Text).Count & " 条"
    End Sub

    Private Shared Function ParseBatchLines(text As String) As List(Of String)
        Dim list As New List(Of String)
        If String.IsNullOrEmpty(text) Then Return list
        Dim normalized As String = text.Replace(vbCrLf, vbLf).Replace(vbCr, vbLf)
        For Each raw As String In normalized.Split(New Char() {ControlChars.Lf}, StringSplitOptions.None)
            Dim s As String = raw.Trim()
            If s.Length = 0 Then Continue For
            If s.StartsWith("#", StringComparison.Ordinal) Then Continue For
            list.Add(s)
        Next
        Return list
    End Function

    Private Sub btnPickList_Click(sender As Object, e As EventArgs) Handles btnPickList.Click
        Using dlg As New OpenFileDialog()
            dlg.Title = "选择包含内容的文本文件（每行一条）"
            dlg.Filter = "文本文件 (*.txt)|*.txt|CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim encoding As Encoding = DetectEncoding(dlg.FileName)
                txtBatchList.Text = File.ReadAllText(dlg.FileName, encoding)
                lblStatus.Text = "已载入 " & dlg.FileName & "（" & ParseBatchLines(txtBatchList.Text).Count & " 条）"
            Catch ex As Exception
                AppLog.Write("读取清单", ex)
                MessageBox.Show(Me, "读取失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ''' <summary>优先按 UTF-8 读取；若出现替换字符则退回 GB18030（兼容记事本另存的 ANSI 文本）。</summary>
    Private Shared Function DetectEncoding(filePath As String) As Encoding
        Try
            Dim bytes As Byte() = File.ReadAllBytes(filePath)
            If bytes.Length >= 3 AndAlso bytes(0) = &HEF AndAlso bytes(1) = &HBB AndAlso bytes(2) = &HBF Then
                Return New UTF8Encoding(True)
            End If
            Try
                Dim strictUtf8 As New UTF8Encoding(False, True)
                strictUtf8.GetString(bytes)
                Return New UTF8Encoding(False)
            Catch
                Return Encoding.GetEncoding("GB18030")
            End Try
        Catch
            Return Encoding.UTF8
        End Try
    End Function

    Private Sub btnPasteList_Click(sender As Object, e As EventArgs) Handles btnPasteList.Click
        If Not Clipboard.ContainsText() Then
            MessageBox.Show(Me, "剪贴板中没有文本内容。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        txtBatchList.Text = Clipboard.GetText()
        lblStatus.Text = "已从剪贴板粘贴 " & ParseBatchLines(txtBatchList.Text).Count & " 条内容。"
    End Sub

    Private Sub btnClearList_Click(sender As Object, e As EventArgs) Handles btnClearList.Click
        txtBatchList.Clear()
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "选择批量生成图片的保存文件夹"
            dlg.ShowNewFolderButton = True
            Dim current As String = txtPath.Text.Trim()
            If current.Length > 0 AndAlso Directory.Exists(current) Then dlg.SelectedPath = current
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                txtPath.Text = dlg.SelectedPath
                _settings.SetValue("LastFolder", dlg.SelectedPath)
            End If
        End Using
    End Sub

    Private Sub btnOpenFolder_Click(sender As Object, e As EventArgs) Handles btnOpenFolder.Click
        Dim dir As String = txtPath.Text.Trim()
        If dir.Length = 0 Then
            MessageBox.Show(Me, "请先选择输出目录。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not Directory.Exists(dir) Then
            MessageBox.Show(Me, "目录不存在：" & dir, AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OpenFolder(dir)
    End Sub

    Private Sub btnBatchStart_Click(sender As Object, e As EventArgs) Handles btnBatchStart.Click
        Dim kind As BarcodeKind = CurrentKind()
        If kind Is Nothing Then
            MessageBox.Show(Me, "请先在「生成条码 / 二维码」页选择码类型。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim lines As List(Of String) = ParseBatchLines(txtBatchList.Text)
        If lines.Count = 0 Then
            MessageBox.Show(Me, "数据源为空。" & Environment.NewLine & "请选择文本文件，或直接把内容粘贴到上方文本框（每行一条）。",
                            AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim dir As String = txtPath.Text.Trim()
        If dir.Length = 0 Then
            MessageBox.Show(Me, "请先选择输出目录。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' 先做内容校验，把不合格的行一次性提示出来
        Dim bad As New List(Of String)
        For i As Integer = 0 To lines.Count - 1
            Dim problem As String = BarcodeContent.Validate(kind, lines(i))
            If problem IsNot Nothing Then
                bad.Add("第 " & (i + 1) & " 行：" & problem)
                If bad.Count >= 8 Then Exit For
            End If
        Next
        If bad.Count > 0 Then
            MessageBox.Show(Me, "以下内容不符合 " & kind.Name & " 的要求，请先修正：" & Environment.NewLine & Environment.NewLine &
                            Join(bad.ToArray(), Environment.NewLine),
                            "内容校验未通过", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Directory.CreateDirectory(dir)
        Catch ex As Exception
            MessageBox.Show(Me, "无法创建输出目录：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' 批量生成沿用生成页的码类型、尺寸、边距、配色与底部文字设置
        Dim opt As GenerateOptions = BuildGenerateOptions()

        Dim job As New BatchJob()
        job.Lines = lines
        job.OutputDir = dir
        job.Options = opt
        job.Template = CStr(cmbNameTemplate.SelectedItem)
        job.KindName = kind.Name

        _batchFailed = New List(Of String())
        _batchOutputDir = dir
        progressBar.Minimum = 0
        progressBar.Maximum = 100
        progressBar.Value = 0
        btnExportFailed.Enabled = False

        SetBatchBusy(True)
        _batchWorker = New BackgroundWorker()
        _batchWorker.WorkerReportsProgress = True
        _batchWorker.WorkerSupportsCancellation = True
        AddHandler _batchWorker.DoWork, AddressOf BatchWorker_DoWork
        AddHandler _batchWorker.ProgressChanged, AddressOf BatchWorker_Progress
        AddHandler _batchWorker.RunWorkerCompleted, AddressOf BatchWorker_Completed
        _batchWorker.RunWorkerAsync(job)
        lblStatus.Text = "正在批量生成 " & lines.Count & " 个码..."
    End Sub

    Private Sub btnBatchCancel_Click(sender As Object, e As EventArgs) Handles btnBatchCancel.Click
        If _batchWorker IsNot Nothing AndAlso _batchWorker.IsBusy Then
            _batchWorker.CancelAsync()
            lblBatchStatus.Text = "正在取消..."
        End If
    End Sub

    Private Sub BatchWorker_DoWork(sender As Object, e As DoWorkEventArgs)
        Dim worker As BackgroundWorker = CType(sender, BackgroundWorker)
        Dim job As BatchJob = CType(e.Argument, BatchJob)
        Dim total As Integer = job.Lines.Count
        Dim ok As Integer = 0
        Dim fail As Integer = 0
        Dim cancelled As Boolean = False
        Dim failed As New List(Of String())

        For i As Integer = 0 To total - 1
            If worker.CancellationPending Then
                cancelled = True
                Exit For
            End If

            Dim line As String = job.Lines(i)
            Dim normalized As String = BarcodeContent.Normalize(job.Options.Kind, line)
            Try
                Using img As Bitmap = BarcodeService.Generate(normalized, job.Options)
                    Dim baseName As String = ResolveFileName(job.Template, i + 1, line, job.KindName)
                    Dim filePath As String = MakeUniquePath(job.OutputDir, baseName, ".png")
                    img.Save(filePath, ImageFormat.Png)
                    ok += 1
                End Using
            Catch ex As Exception
                fail += 1
                AppLog.Write("批量生成第 " & (i + 1) & " 行", ex)
                failed.Add(New String() {(i + 1).ToString(), line, ex.Message})
            End Try

            Dim p As New BatchPayload()
            p.Index = i + 1
            p.Total = total
            p.Ok = ok
            p.Fail = fail
            p.Current = line
            worker.ReportProgress(CInt((i + 1) * 100 \ Math.Max(1, total)), p)
        Next

        Dim result As New BatchResult()
        result.Ok = ok
        result.Fail = fail
        result.Total = total
        result.Failed = failed
        result.Cancelled = cancelled
        e.Result = result
    End Sub

    Private Sub BatchWorker_Progress(sender As Object, e As ProgressChangedEventArgs)
        Dim p As BatchPayload = TryCast(e.UserState, BatchPayload)
        If p Is Nothing Then Return
        If e.ProgressPercentage >= progressBar.Minimum AndAlso e.ProgressPercentage <= progressBar.Maximum Then
            progressBar.Value = e.ProgressPercentage
        End If
        lblBatchStatus.Text = p.Index & " / " & p.Total & "　成功 " & p.Ok & "　失败 " & p.Fail
        lblStatus.Text = "正在生成第 " & p.Index & " / " & p.Total & " 条：" & Truncate(p.Current, 40)
    End Sub

    Private Sub BatchWorker_Completed(sender As Object, e As RunWorkerCompletedEventArgs)
        SetBatchBusy(False)
        If _batchWorker IsNot Nothing Then
            _batchWorker.Dispose()
            _batchWorker = Nothing
        End If

        If e.Error IsNot Nothing Then
            AppLog.Write("批量生成", e.Error)
            MessageBox.Show(Me, "批量生成出错：" & e.Error.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim result As BatchResult = TryCast(e.Result, BatchResult)
        If result Is Nothing Then Return
        _batchFailed = result.Failed
        btnExportFailed.Enabled = (result.Failed.Count > 0)

        Dim sb As New StringBuilder()
        If result.Cancelled Then
            sb.AppendLine("批量生成已取消（已生成的图片保留在输出目录中）。")
        Else
            sb.AppendLine("批量生成完成。")
        End If
        sb.AppendLine("总数：" & result.Total & "　成功：" & result.Ok & "　失败：" & result.Fail)
        sb.AppendLine("输出目录：" & _batchOutputDir)
        If result.Failed.Count > 0 Then
            sb.AppendLine()
            sb.AppendLine("失败明细（最多显示 8 条，可点「导出失败清单」查看全部）：")
            For i As Integer = 0 To Math.Min(7, result.Failed.Count - 1)
                sb.AppendLine("  第 " & result.Failed(i)(0) & " 行 " & Truncate(result.Failed(i)(1), 20) & " → " & result.Failed(i)(2))
            Next
        End If

        lblBatchStatus.Text = "完成：成功 " & result.Ok & "，失败 " & result.Fail
        lblStatus.Text = "批量生成结束，成功 " & result.Ok & " 个，失败 " & result.Fail & " 个。"
        MessageBox.Show(Me, sb.ToString(), "批量生成", MessageBoxButtons.OK,
                        If(result.Fail = 0, MessageBoxIcon.Information, MessageBoxIcon.Warning))
    End Sub

    Private Sub SetBatchBusy(busy As Boolean)
        btnBatchStart.Enabled = Not busy
        btnBatchCancel.Enabled = busy
        btnPickList.Enabled = Not busy
        btnPasteList.Enabled = Not busy
        btnClearList.Enabled = Not busy
        btnBrowse.Enabled = Not busy
        If Not busy Then progressBar.Value = 0
    End Sub

    Private Sub btnExportFailed_Click(sender As Object, e As EventArgs) Handles btnExportFailed.Click
        If _batchFailed Is Nothing OrElse _batchFailed.Count = 0 Then
            MessageBox.Show(Me, "没有失败记录。", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using dlg As New SaveFileDialog()
            dlg.Title = "导出失败清单"
            dlg.Filter = "CSV 文件 (*.csv)|*.csv"
            dlg.DefaultExt = "csv"
            dlg.FileName = "批量生成失败清单_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Using writer As New StreamWriter(dlg.FileName, False, New UTF8Encoding(True))
                    writer.WriteLine("行号,内容,失败原因")
                    For Each item As String() In _batchFailed
                        writer.WriteLine(CsvField(item(0), ",") & "," & CsvField(item(1), ",") & "," & CsvField(item(2), ","))
                    Next
                End Using
                lblStatus.Text = "失败清单已导出：" & dlg.FileName
            Catch ex As Exception
                AppLog.Write("导出失败清单", ex)
                MessageBox.Show(Me, "导出失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ''' <summary>按模板生成文件名（不含扩展名）。</summary>
    Private Shared Function ResolveFileName(template As String, index As Integer, content As String, kindName As String) As String
        Dim t As String = If(String.IsNullOrEmpty(template), "{序号}_{内容}", template)
        Dim s As String = t.Replace("{序号}", index.ToString("D4"))
        s = s.Replace("{内容}", BuildSafeName(content, 20))
        s = s.Replace("{类型}", BuildSafeName(kindName, 20))
        Return BuildSafeName(s, 80)
    End Function

    Private Shared Function BuildSafeName(text As String, maxLength As Integer) As String
        Dim s As String = If(text, "")
        For Each c As Char In Path.GetInvalidFileNameChars()
            s = s.Replace(c, "_"c)
        Next
        s = s.Replace(vbCr, " "c).Replace(vbLf, " "c).Replace(vbTab, " "c)
        s = s.Trim()
        If s.Length > maxLength Then s = s.Substring(0, maxLength)
        s = s.TrimEnd("."c, " "c)
        If s.Length = 0 Then s = "code"
        Return s
    End Function

    Private Shared Function MakeUniquePath(dir As String, baseName As String, extension As String) As String
        Dim filePath As String = Path.Combine(dir, baseName & extension)
        Dim n As Integer = 1
        While File.Exists(filePath)
            filePath = Path.Combine(dir, baseName & "_" & n.ToString() & extension)
            n += 1
        End While
        Return filePath
    End Function

    Private Shared Function Truncate(text As String, maxLength As Integer) As String
        Dim s As String = If(text, "")
        If s.Length <= maxLength Then Return s
        Return s.Substring(0, maxLength) & "…"
    End Function

    ' ================= 菜单与快捷键 =================

    Private Sub mnuFileSaveAs_Click(sender As Object, e As EventArgs) Handles mnuFileSaveAs.Click
        SaveCurrentImage()
    End Sub

    Private Sub mnuFileDecode_Click(sender As Object, e As EventArgs) Handles mnuFileDecode.Click
        TabControl1.SelectedTab = tabDecode
        btnAddImages_Click(sender, e)
    End Sub

    Private Sub mnuFileExit_Click(sender As Object, e As EventArgs) Handles mnuFileExit.Click
        Me.Close()
    End Sub

    Private Sub mnuUsage_Click(sender As Object, e As EventArgs) Handles mnuUsage.Click
        Using frm As New Form2()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub mnuDisclaimer_Click(sender As Object, e As EventArgs) Handles mnuDisclaimer.Click
        Using frm As New Form4()
            frm.ShowDisclaimerOnly()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub mnuAbout_Click(sender As Object, e As EventArgs) Handles mnuAbout.Click
        Using frm As New Form3()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.Control AndAlso e.KeyCode = Keys.Enter Then
            GenerateNow()
            e.Handled = True
        ElseIf e.KeyCode = Keys.F5 Then
            ResetAll()
            e.Handled = True
        End If
    End Sub

    Private Sub ResetAll()
        txtContent.Clear()
        txtBatchList.Clear()
        If _currentImage IsNot Nothing Then
            picPreview.Image = Nothing
            _currentImage.Dispose()
            _currentImage = Nothing
        End If
        _zoom = 0.0R
        lblGenStatus.Text = ""
        lblZoom.Text = "适应窗口"
        dgvResults.Rows.Clear()
        UpdateDecodeStatus()
        UpdateListCount()
        lblStatus.Text = "已重置。"
    End Sub

    ' ================= 通用工具 =================

    Private Shared Sub SetNumeric(box As NumericUpDown, value As Integer, min As Integer, max As Integer)
        box.Minimum = min
        box.Maximum = max
        If value < min Then value = min
        If value > max Then value = max
        box.Value = value
    End Sub

    Private Shared Sub SelectComboByText(box As ComboBox, text As String, fallbackIndex As Integer)
        For i As Integer = 0 To box.Items.Count - 1
            If String.Equals(CStr(box.Items(i)), text, StringComparison.Ordinal) Then
                box.SelectedIndex = i
                Return
            End If
        Next
        If box.Items.Count > 0 Then box.SelectedIndex = Math.Min(fallbackIndex, box.Items.Count - 1)
    End Sub

    Private Shared Sub OpenFolder(filePath As String)
        Try
            If String.IsNullOrEmpty(filePath) OrElse Not Directory.Exists(filePath) Then Return
            Process.Start(New ProcessStartInfo(filePath) With {.UseShellExecute = True})
        Catch ex As Exception
            AppLog.Write("打开目录 " & filePath, ex)
        End Try
    End Sub

    ' ================= 后台任务数据 =================

    Private Class BatchJob
        Public Property Lines As List(Of String)
        Public Property OutputDir As String
        Public Property Options As GenerateOptions
        Public Property Template As String
        Public Property KindName As String
    End Class

    Private Class BatchPayload
        Public Property Index As Integer
        Public Property Total As Integer
        Public Property Ok As Integer
        Public Property Fail As Integer
        Public Property Current As String
    End Class

    Private Class BatchResult
        Public Property Ok As Integer
        Public Property Fail As Integer
        Public Property Total As Integer
        Public Property Cancelled As Boolean
        Public Property Failed As List(Of String())
    End Class

    Private Class DecodeJob
        Public Property Files As String()
        Public Property Options As DecodeOptions
    End Class

    Private Class DecodePayload
        Public Property Rows As List(Of String())
        Public Property Index As Integer
        Public Property Total As Integer
        Public Property Ok As Integer
        Public Property Fail As Integer
    End Class
End Class
