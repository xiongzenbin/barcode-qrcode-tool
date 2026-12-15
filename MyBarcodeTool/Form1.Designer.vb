<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form 重写 Dispose，以清理组件列表。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows 窗体设计器所必需的
    Private components As System.ComponentModel.IContainer

    '注意: 以下过程是 Windows 窗体设计器所必需的
    '可以使用 Windows 窗体设计器修改它。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSaveAs = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileDecode = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuFileSep1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuFileExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuUsage = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuDisclaimer = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tabGenerate = New System.Windows.Forms.TabPage()
        Me.tlpGen = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpContent = New System.Windows.Forms.TableLayoutPanel()
        Me.lblContent = New System.Windows.Forms.Label()
        Me.txtContent = New System.Windows.Forms.TextBox()
        Me.flpGenOptions = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblType = New System.Windows.Forms.Label()
        Me.cmbType = New System.Windows.Forms.ComboBox()
        Me.lblSize = New System.Windows.Forms.Label()
        Me.cmbSize = New System.Windows.Forms.ComboBox()
        Me.numWidth = New System.Windows.Forms.NumericUpDown()
        Me.lblTimes = New System.Windows.Forms.Label()
        Me.numHeight = New System.Windows.Forms.NumericUpDown()
        Me.lblPx = New System.Windows.Forms.Label()
        Me.lblMargin = New System.Windows.Forms.Label()
        Me.numMargin = New System.Windows.Forms.NumericUpDown()
        Me.lblMarginUnit = New System.Windows.Forms.Label()
        Me.lblEC = New System.Windows.Forms.Label()
        Me.cmbEC = New System.Windows.Forms.ComboBox()
        Me.flpColors = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblFore = New System.Windows.Forms.Label()
        Me.btnForeColor = New System.Windows.Forms.Button()
        Me.lblBack = New System.Windows.Forms.Label()
        Me.btnBackColor = New System.Windows.Forms.Button()
        Me.flpText = New System.Windows.Forms.FlowLayoutPanel()
        Me.chkShowText = New System.Windows.Forms.CheckBox()
        Me.lblTextSize = New System.Windows.Forms.Label()
        Me.numTextSize = New System.Windows.Forms.NumericUpDown()
        Me.lblTextFont = New System.Windows.Forms.Label()
        Me.cmbTextFont = New System.Windows.Forms.ComboBox()
        Me.lblTextPad = New System.Windows.Forms.Label()
        Me.numTextPad = New System.Windows.Forms.NumericUpDown()
        Me.lblTextPadUnit = New System.Windows.Forms.Label()
        Me.flpGenActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.btnCopyImage = New System.Windows.Forms.Button()
        Me.btnSaveAs = New System.Windows.Forms.Button()
        Me.lblGenStatus = New System.Windows.Forms.Label()
        Me.grpPreview = New System.Windows.Forms.GroupBox()
        Me.tlpPreview = New System.Windows.Forms.TableLayoutPanel()
        Me.flpZoom = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnZoomOut = New System.Windows.Forms.Button()
        Me.btnZoomIn = New System.Windows.Forms.Button()
        Me.btnZoomFit = New System.Windows.Forms.Button()
        Me.btnZoom100 = New System.Windows.Forms.Button()
        Me.lblZoom = New System.Windows.Forms.Label()
        Me.pnlPreviewHost = New System.Windows.Forms.Panel()
        Me.picPreview = New System.Windows.Forms.PictureBox()
        Me.lblGenHint = New System.Windows.Forms.Label()
        Me.tabDecode = New System.Windows.Forms.TabPage()
        Me.tlpDec = New System.Windows.Forms.TableLayoutPanel()
        Me.flpDecActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnAddImages = New System.Windows.Forms.Button()
        Me.btnFromClipboard = New System.Windows.Forms.Button()
        Me.btnClearResults = New System.Windows.Forms.Button()
        Me.chkTryHarder = New System.Windows.Forms.CheckBox()
        Me.chkAutoRotate = New System.Windows.Forms.CheckBox()
        Me.chkTryInverted = New System.Windows.Forms.CheckBox()
        Me.chkMultiCode = New System.Windows.Forms.CheckBox()
        Me.lblCharset = New System.Windows.Forms.Label()
        Me.cmbCharset = New System.Windows.Forms.ComboBox()
        Me.dgvResults = New System.Windows.Forms.DataGridView()
        Me.colFile = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFormat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colContent = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCost = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.flpDecBottom = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnExportCsv = New System.Windows.Forms.Button()
        Me.btnCopyAll = New System.Windows.Forms.Button()
        Me.lblDecStatus = New System.Windows.Forms.Label()
        Me.lblDecHint = New System.Windows.Forms.Label()
        Me.tabBatch = New System.Windows.Forms.TabPage()
        Me.tlpBatch = New System.Windows.Forms.TableLayoutPanel()
        Me.lblBatchSource = New System.Windows.Forms.Label()
        Me.txtBatchList = New System.Windows.Forms.TextBox()
        Me.flpBatchSrc = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnPickList = New System.Windows.Forms.Button()
        Me.btnPasteList = New System.Windows.Forms.Button()
        Me.btnClearList = New System.Windows.Forms.Button()
        Me.lblListCount = New System.Windows.Forms.Label()
        Me.tlpPath = New System.Windows.Forms.TableLayoutPanel()
        Me.lblPath = New System.Windows.Forms.Label()
        Me.txtPath = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.btnOpenFolder = New System.Windows.Forms.Button()
        Me.flpNaming = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblNaming = New System.Windows.Forms.Label()
        Me.cmbNameTemplate = New System.Windows.Forms.ComboBox()
        Me.lblNamingHint = New System.Windows.Forms.Label()
        Me.flpBatchActions = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnBatchStart = New System.Windows.Forms.Button()
        Me.btnBatchCancel = New System.Windows.Forms.Button()
        Me.progressBar = New System.Windows.Forms.ProgressBar()
        Me.lblBatchStatus = New System.Windows.Forms.Label()
        Me.flpBatchBottom = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnExportFailed = New System.Windows.Forms.Button()
        Me.lblBatchHint = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.tabGenerate.SuspendLayout()
        Me.tlpGen.SuspendLayout()
        Me.tlpContent.SuspendLayout()
        Me.flpGenOptions.SuspendLayout()
        CType(Me.numWidth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numMargin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpColors.SuspendLayout()
        Me.flpText.SuspendLayout()
        CType(Me.numTextSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numTextPad, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpGenActions.SuspendLayout()
        Me.grpPreview.SuspendLayout()
        Me.tlpPreview.SuspendLayout()
        Me.flpZoom.SuspendLayout()
        Me.pnlPreviewHost.SuspendLayout()
        CType(Me.picPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabDecode.SuspendLayout()
        Me.tlpDec.SuspendLayout()
        Me.flpDecActions.SuspendLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpDecBottom.SuspendLayout()
        Me.tabBatch.SuspendLayout()
        Me.tlpBatch.SuspendLayout()
        Me.flpBatchSrc.SuspendLayout()
        Me.tlpPath.SuspendLayout()
        Me.flpNaming.SuspendLayout()
        Me.flpBatchActions.SuspendLayout()
        Me.flpBatchBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuHelp})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(6, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(1000, 25)
        Me.MenuStrip1.TabIndex = 0
        '
        'mnuFile
        '
        Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFileSaveAs, Me.mnuFileDecode, Me.mnuFileSep1, Me.mnuFileExit})
        Me.mnuFile.Name = "mnuFile"
        Me.mnuFile.Size = New System.Drawing.Size(58, 21)
        Me.mnuFile.Text = "文件(&F)"
        '
        'mnuFileSaveAs
        '
        Me.mnuFileSaveAs.Name = "mnuFileSaveAs"
        Me.mnuFileSaveAs.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.S), System.Windows.Forms.Keys)
        Me.mnuFileSaveAs.Size = New System.Drawing.Size(240, 22)
        Me.mnuFileSaveAs.Text = "生成并另存为(&S)..."
        '
        'mnuFileDecode
        '
        Me.mnuFileDecode.Name = "mnuFileDecode"
        Me.mnuFileDecode.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.mnuFileDecode.Size = New System.Drawing.Size(240, 22)
        Me.mnuFileDecode.Text = "打开图片识别(&O)..."
        '
        'mnuFileSep1
        '
        Me.mnuFileSep1.Name = "mnuFileSep1"
        Me.mnuFileSep1.Size = New System.Drawing.Size(237, 6)
        '
        'mnuFileExit
        '
        Me.mnuFileExit.Name = "mnuFileExit"
        Me.mnuFileExit.Size = New System.Drawing.Size(240, 22)
        Me.mnuFileExit.Text = "退出(&X)"
        '
        'mnuHelp
        '
        Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuUsage, Me.mnuDisclaimer, Me.mnuAbout})
        Me.mnuHelp.Name = "mnuHelp"
        Me.mnuHelp.Size = New System.Drawing.Size(61, 21)
        Me.mnuHelp.Text = "帮助(&H)"
        '
        'mnuUsage
        '
        Me.mnuUsage.Name = "mnuUsage"
        Me.mnuUsage.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.mnuUsage.Size = New System.Drawing.Size(180, 22)
        Me.mnuUsage.Text = "使用说明(&U)"
        '
        'mnuDisclaimer
        '
        Me.mnuDisclaimer.Name = "mnuDisclaimer"
        Me.mnuDisclaimer.Size = New System.Drawing.Size(180, 22)
        Me.mnuDisclaimer.Text = "免责声明(&D)"
        '
        'mnuAbout
        '
        Me.mnuAbout.Name = "mnuAbout"
        Me.mnuAbout.Size = New System.Drawing.Size(180, 22)
        Me.mnuAbout.Text = "关于(&A)"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatus, Me.lblVersion})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 675)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.SizingGrip = False
        Me.StatusStrip1.Size = New System.Drawing.Size(1000, 25)
        Me.StatusStrip1.TabIndex = 1
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Spring = True
        Me.lblStatus.Text = "就绪"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatus.AutoSize = True
        '
        'lblVersion
        '
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Text = "版本"
        Me.lblVersion.ToolTipText = ""
        Me.lblVersion.AutoSize = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.tabGenerate)
        Me.TabControl1.Controls.Add(Me.tabDecode)
        Me.TabControl1.Controls.Add(Me.tabBatch)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 25)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1000, 650)
        Me.TabControl1.TabIndex = 2
        '
        'tabGenerate
        '
        Me.tabGenerate.Controls.Add(Me.tlpGen)
        Me.tabGenerate.Location = New System.Drawing.Point(4, 24)
        Me.tabGenerate.Name = "tabGenerate"
        Me.tabGenerate.Padding = New System.Windows.Forms.Padding(3)
        Me.tabGenerate.Size = New System.Drawing.Size(992, 622)
        Me.tabGenerate.TabIndex = 0
        Me.tabGenerate.Text = "生成条码 / 二维码"
        Me.tabGenerate.UseVisualStyleBackColor = True
        '
        'tlpGen
        '
        Me.tlpGen.ColumnCount = 1
        Me.tlpGen.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpGen.Controls.Add(Me.tlpContent, 0, 0)
        Me.tlpGen.Controls.Add(Me.flpGenOptions, 0, 1)
        Me.tlpGen.Controls.Add(Me.flpColors, 0, 2)
        Me.tlpGen.Controls.Add(Me.flpText, 0, 3)
        Me.tlpGen.Controls.Add(Me.flpGenActions, 0, 4)
        Me.tlpGen.Controls.Add(Me.grpPreview, 0, 5)
        Me.tlpGen.Controls.Add(Me.lblGenHint, 0, 6)
        Me.tlpGen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpGen.Location = New System.Drawing.Point(3, 3)
        Me.tlpGen.Name = "tlpGen"
        Me.tlpGen.RowCount = 7
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66.0!))
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpGen.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpGen.Size = New System.Drawing.Size(986, 616)
        Me.tlpGen.TabIndex = 0
        '
        'tlpContent
        '
        Me.tlpContent.ColumnCount = 2
        Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tlpContent.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpContent.Controls.Add(Me.lblContent, 0, 0)
        Me.tlpContent.Controls.Add(Me.txtContent, 1, 0)
        Me.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpContent.Location = New System.Drawing.Point(0, 0)
        Me.tlpContent.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpContent.Name = "tlpContent"
        Me.tlpContent.RowCount = 1
        Me.tlpContent.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpContent.Size = New System.Drawing.Size(986, 66)
        Me.tlpContent.TabIndex = 0
        '
        'lblContent
        '
        Me.lblContent.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblContent.AutoSize = True
        Me.lblContent.Location = New System.Drawing.Point(3, 6)
        Me.lblContent.Margin = New System.Windows.Forms.Padding(3, 6, 3, 0)
        Me.lblContent.Name = "lblContent"
        Me.lblContent.Size = New System.Drawing.Size(56, 17)
        Me.lblContent.TabIndex = 0
        Me.lblContent.Text = "内容："
        '
        'txtContent
        '
        Me.txtContent.AcceptsReturn = True
        Me.txtContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtContent.Location = New System.Drawing.Point(68, 3)
        Me.txtContent.Multiline = True
        Me.txtContent.Name = "txtContent"
        Me.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtContent.Size = New System.Drawing.Size(915, 60)
        Me.txtContent.TabIndex = 1
        '
        'flpGenOptions
        '
        Me.flpGenOptions.AutoSize = True
        Me.flpGenOptions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpGenOptions.Controls.Add(Me.lblType)
        Me.flpGenOptions.Controls.Add(Me.cmbType)
        Me.flpGenOptions.Controls.Add(Me.lblSize)
        Me.flpGenOptions.Controls.Add(Me.cmbSize)
        Me.flpGenOptions.Controls.Add(Me.numWidth)
        Me.flpGenOptions.Controls.Add(Me.lblTimes)
        Me.flpGenOptions.Controls.Add(Me.numHeight)
        Me.flpGenOptions.Controls.Add(Me.lblPx)
        Me.flpGenOptions.Controls.Add(Me.lblMargin)
        Me.flpGenOptions.Controls.Add(Me.numMargin)
        Me.flpGenOptions.Controls.Add(Me.lblMarginUnit)
        Me.flpGenOptions.Controls.Add(Me.lblEC)
        Me.flpGenOptions.Controls.Add(Me.cmbEC)
        Me.flpGenOptions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpGenOptions.Location = New System.Drawing.Point(0, 66)
        Me.flpGenOptions.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
        Me.flpGenOptions.Name = "flpGenOptions"
        Me.flpGenOptions.Size = New System.Drawing.Size(986, 33)
        Me.flpGenOptions.TabIndex = 1
        Me.flpGenOptions.WrapContents = False
        '
        'lblType
        '
        Me.lblType.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblType.AutoSize = True
        Me.lblType.Location = New System.Drawing.Point(3, 8)
        Me.lblType.Name = "lblType"
        Me.lblType.Size = New System.Drawing.Size(68, 17)
        Me.lblType.TabIndex = 0
        Me.lblType.Text = "码类型："
        '
        'cmbType
        '
        Me.cmbType.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbType.Location = New System.Drawing.Point(77, 4)
        Me.cmbType.Name = "cmbType"
        Me.cmbType.Size = New System.Drawing.Size(170, 25)
        Me.cmbType.TabIndex = 1
        '
        'lblSize
        '
        Me.lblSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSize.AutoSize = True
        Me.lblSize.Location = New System.Drawing.Point(260, 8)
        Me.lblSize.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblSize.Name = "lblSize"
        Me.lblSize.Size = New System.Drawing.Size(56, 17)
        Me.lblSize.TabIndex = 2
        Me.lblSize.Text = "尺寸："
        '
        'cmbSize
        '
        Me.cmbSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSize.Location = New System.Drawing.Point(322, 4)
        Me.cmbSize.Name = "cmbSize"
        Me.cmbSize.Size = New System.Drawing.Size(120, 25)
        Me.cmbSize.TabIndex = 3
        '
        'numWidth
        '
        Me.numWidth.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.numWidth.Location = New System.Drawing.Point(448, 5)
        Me.numWidth.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
        Me.numWidth.Minimum = New Decimal(New Integer() {64, 0, 0, 0})
        Me.numWidth.Name = "numWidth"
        Me.numWidth.Size = New System.Drawing.Size(64, 23)
        Me.numWidth.TabIndex = 4
        Me.numWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.numWidth.Value = New Decimal(New Integer() {400, 0, 0, 0})
        '
        'lblTimes
        '
        Me.lblTimes.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTimes.AutoSize = True
        Me.lblTimes.Location = New System.Drawing.Point(515, 8)
        Me.lblTimes.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTimes.Name = "lblTimes"
        Me.lblTimes.Size = New System.Drawing.Size(14, 17)
        Me.lblTimes.TabIndex = 5
        Me.lblTimes.Text = "×"
        '
        'numHeight
        '
        Me.numHeight.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.numHeight.Location = New System.Drawing.Point(532, 5)
        Me.numHeight.Maximum = New Decimal(New Integer() {2000, 0, 0, 0})
        Me.numHeight.Minimum = New Decimal(New Integer() {64, 0, 0, 0})
        Me.numHeight.Name = "numHeight"
        Me.numHeight.Size = New System.Drawing.Size(64, 23)
        Me.numHeight.TabIndex = 6
        Me.numHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.numHeight.Value = New Decimal(New Integer() {400, 0, 0, 0})
        '
        'lblPx
        '
        Me.lblPx.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPx.AutoSize = True
        Me.lblPx.Location = New System.Drawing.Point(599, 8)
        Me.lblPx.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.lblPx.Name = "lblPx"
        Me.lblPx.Size = New System.Drawing.Size(24, 17)
        Me.lblPx.TabIndex = 7
        Me.lblPx.Text = "px"
        '
        'lblMargin
        '
        Me.lblMargin.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblMargin.AutoSize = True
        Me.lblMargin.Location = New System.Drawing.Point(633, 8)
        Me.lblMargin.Name = "lblMargin"
        Me.lblMargin.Size = New System.Drawing.Size(68, 17)
        Me.lblMargin.TabIndex = 8
        Me.lblMargin.Text = "静区边距："
        '
        'numMargin
        '
        Me.numMargin.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.numMargin.Location = New System.Drawing.Point(704, 5)
        Me.numMargin.Maximum = New Decimal(New Integer() {200, 0, 0, 0})
        Me.numMargin.Name = "numMargin"
        Me.numMargin.Size = New System.Drawing.Size(56, 23)
        Me.numMargin.TabIndex = 9
        Me.numMargin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.numMargin.Value = New Decimal(New Integer() {10, 0, 0, 0})
        '
        'lblMarginUnit
        '
        Me.lblMarginUnit.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblMarginUnit.AutoSize = True
        Me.lblMarginUnit.Location = New System.Drawing.Point(763, 8)
        Me.lblMarginUnit.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.lblMarginUnit.Name = "lblMarginUnit"
        Me.lblMarginUnit.Size = New System.Drawing.Size(24, 17)
        Me.lblMarginUnit.TabIndex = 10
        Me.lblMarginUnit.Text = "px"
        '
        'lblEC
        '
        Me.lblEC.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblEC.AutoSize = True
        Me.lblEC.Location = New System.Drawing.Point(797, 8)
        Me.lblEC.Name = "lblEC"
        Me.lblEC.Size = New System.Drawing.Size(68, 17)
        Me.lblEC.TabIndex = 11
        Me.lblEC.Text = "纠错级别："
        '
        'cmbEC
        '
        Me.cmbEC.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbEC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEC.Location = New System.Drawing.Point(868, 4)
        Me.cmbEC.Name = "cmbEC"
        Me.cmbEC.Size = New System.Drawing.Size(110, 25)
        Me.cmbEC.TabIndex = 12
        '
        'flpColors
        '
        Me.flpColors.AutoSize = True
        Me.flpColors.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpColors.Controls.Add(Me.lblFore)
        Me.flpColors.Controls.Add(Me.btnForeColor)
        Me.flpColors.Controls.Add(Me.lblBack)
        Me.flpColors.Controls.Add(Me.btnBackColor)
        Me.flpColors.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpColors.Location = New System.Drawing.Point(0, 103)
        Me.flpColors.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
        Me.flpColors.Name = "flpColors"
        Me.flpColors.Size = New System.Drawing.Size(986, 33)
        Me.flpColors.TabIndex = 2
        Me.flpColors.WrapContents = False
        '
        'lblFore
        '
        Me.lblFore.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblFore.AutoSize = True
        Me.lblFore.Location = New System.Drawing.Point(3, 8)
        Me.lblFore.Name = "lblFore"
        Me.lblFore.Size = New System.Drawing.Size(68, 17)
        Me.lblFore.TabIndex = 0
        Me.lblFore.Text = "前景色："
        '
        'btnForeColor
        '
        Me.btnForeColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnForeColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnForeColor.Location = New System.Drawing.Point(77, 4)
        Me.btnForeColor.Name = "btnForeColor"
        Me.btnForeColor.Size = New System.Drawing.Size(90, 25)
        Me.btnForeColor.TabIndex = 1
        Me.btnForeColor.Text = "黑色"
        Me.btnForeColor.UseVisualStyleBackColor = False
        '
        'lblBack
        '
        Me.lblBack.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBack.AutoSize = True
        Me.lblBack.Location = New System.Drawing.Point(180, 8)
        Me.lblBack.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblBack.Name = "lblBack"
        Me.lblBack.Size = New System.Drawing.Size(68, 17)
        Me.lblBack.TabIndex = 2
        Me.lblBack.Text = "背景色："
        '
        'btnBackColor
        '
        Me.btnBackColor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnBackColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBackColor.Location = New System.Drawing.Point(254, 4)
        Me.btnBackColor.Name = "btnBackColor"
        Me.btnBackColor.Size = New System.Drawing.Size(90, 25)
        Me.btnBackColor.TabIndex = 3
        Me.btnBackColor.Text = "白色"
        Me.btnBackColor.UseVisualStyleBackColor = False
        '
        'flpText
        '
        Me.flpText.AutoSize = True
        Me.flpText.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpText.Controls.Add(Me.chkShowText)
        Me.flpText.Controls.Add(Me.lblTextSize)
        Me.flpText.Controls.Add(Me.numTextSize)
        Me.flpText.Controls.Add(Me.lblTextFont)
        Me.flpText.Controls.Add(Me.cmbTextFont)
        Me.flpText.Controls.Add(Me.lblTextPad)
        Me.flpText.Controls.Add(Me.numTextPad)
        Me.flpText.Controls.Add(Me.lblTextPadUnit)
        Me.flpText.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpText.Location = New System.Drawing.Point(0, 140)
        Me.flpText.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
        Me.flpText.Name = "flpText"
        Me.flpText.Size = New System.Drawing.Size(986, 33)
        Me.flpText.TabIndex = 3
        Me.flpText.WrapContents = False
        '
        'chkShowText
        '
        Me.chkShowText.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkShowText.AutoSize = True
        Me.chkShowText.Location = New System.Drawing.Point(3, 7)
        Me.chkShowText.Name = "chkShowText"
        Me.chkShowText.Size = New System.Drawing.Size(120, 21)
        Me.chkShowText.TabIndex = 0
        Me.chkShowText.Text = "显示底部文字"
        Me.chkShowText.UseVisualStyleBackColor = True
        '
        'lblTextSize
        '
        Me.lblTextSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTextSize.AutoSize = True
        Me.lblTextSize.Location = New System.Drawing.Point(136, 8)
        Me.lblTextSize.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblTextSize.Name = "lblTextSize"
        Me.lblTextSize.Size = New System.Drawing.Size(56, 17)
        Me.lblTextSize.TabIndex = 1
        Me.lblTextSize.Text = "字号："
        '
        'numTextSize
        '
        Me.numTextSize.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.numTextSize.Location = New System.Drawing.Point(198, 5)
        Me.numTextSize.Maximum = New Decimal(New Integer() {72, 0, 0, 0})
        Me.numTextSize.Minimum = New Decimal(New Integer() {8, 0, 0, 0})
        Me.numTextSize.Name = "numTextSize"
        Me.numTextSize.Size = New System.Drawing.Size(56, 23)
        Me.numTextSize.TabIndex = 2
        Me.numTextSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.numTextSize.Value = New Decimal(New Integer() {20, 0, 0, 0})
        '
        'lblTextFont
        '
        Me.lblTextFont.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTextFont.AutoSize = True
        Me.lblTextFont.Location = New System.Drawing.Point(287, 8)
        Me.lblTextFont.Margin = New System.Windows.Forms.Padding(30, 0, 3, 0)
        Me.lblTextFont.Name = "lblTextFont"
        Me.lblTextFont.Size = New System.Drawing.Size(56, 17)
        Me.lblTextFont.TabIndex = 3
        Me.lblTextFont.Text = "字体："
        '
        'cmbTextFont
        '
        Me.cmbTextFont.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbTextFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTextFont.Location = New System.Drawing.Point(349, 4)
        Me.cmbTextFont.Name = "cmbTextFont"
        Me.cmbTextFont.Size = New System.Drawing.Size(130, 25)
        Me.cmbTextFont.TabIndex = 4
        '
        'lblTextPad
        '
        Me.lblTextPad.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTextPad.AutoSize = True
        Me.lblTextPad.Location = New System.Drawing.Point(512, 8)
        Me.lblTextPad.Margin = New System.Windows.Forms.Padding(30, 0, 3, 0)
        Me.lblTextPad.Name = "lblTextPad"
        Me.lblTextPad.Size = New System.Drawing.Size(80, 17)
        Me.lblTextPad.TabIndex = 5
        Me.lblTextPad.Text = "与码间距："
        '
        'numTextPad
        '
        Me.numTextPad.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.numTextPad.Location = New System.Drawing.Point(598, 5)
        Me.numTextPad.Maximum = New Decimal(New Integer() {60, 0, 0, 0})
        Me.numTextPad.Name = "numTextPad"
        Me.numTextPad.Size = New System.Drawing.Size(56, 23)
        Me.numTextPad.TabIndex = 6
        Me.numTextPad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.numTextPad.Value = New Decimal(New Integer() {6, 0, 0, 0})
        '
        'lblTextPadUnit
        '
        Me.lblTextPadUnit.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblTextPadUnit.AutoSize = True
        Me.lblTextPadUnit.Location = New System.Drawing.Point(657, 8)
        Me.lblTextPadUnit.Margin = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.lblTextPadUnit.Name = "lblTextPadUnit"
        Me.lblTextPadUnit.Size = New System.Drawing.Size(24, 17)
        Me.lblTextPadUnit.TabIndex = 7
        Me.lblTextPadUnit.Text = "px"
        '
        'flpGenActions
        '
        Me.flpGenActions.AutoSize = True
        Me.flpGenActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpGenActions.Controls.Add(Me.btnGenerate)
        Me.flpGenActions.Controls.Add(Me.btnCopyImage)
        Me.flpGenActions.Controls.Add(Me.btnSaveAs)
        Me.flpGenActions.Controls.Add(Me.lblGenStatus)
        Me.flpGenActions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpGenActions.Location = New System.Drawing.Point(0, 140)
        Me.flpGenActions.Margin = New System.Windows.Forms.Padding(0, 4, 0, 0)
        Me.flpGenActions.Name = "flpGenActions"
        Me.flpGenActions.Size = New System.Drawing.Size(986, 33)
        Me.flpGenActions.TabIndex = 3
        Me.flpGenActions.WrapContents = False
        '
        'btnGenerate
        '
        Me.btnGenerate.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnGenerate.Location = New System.Drawing.Point(3, 3)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(150, 27)
        Me.btnGenerate.TabIndex = 0
        Me.btnGenerate.Text = "生成 (Ctrl+Enter)"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'btnCopyImage
        '
        Me.btnCopyImage.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnCopyImage.Location = New System.Drawing.Point(119, 3)
        Me.btnCopyImage.Name = "btnCopyImage"
        Me.btnCopyImage.Size = New System.Drawing.Size(100, 27)
        Me.btnCopyImage.TabIndex = 1
        Me.btnCopyImage.Text = "复制图片"
        Me.btnCopyImage.UseVisualStyleBackColor = True
        '
        'btnSaveAs
        '
        Me.btnSaveAs.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnSaveAs.Location = New System.Drawing.Point(225, 3)
        Me.btnSaveAs.Name = "btnSaveAs"
        Me.btnSaveAs.Size = New System.Drawing.Size(120, 27)
        Me.btnSaveAs.TabIndex = 2
        Me.btnSaveAs.Text = "另存为图片..."
        Me.btnSaveAs.UseVisualStyleBackColor = True
        '
        'lblGenStatus
        '
        Me.lblGenStatus.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblGenStatus.AutoSize = True
        Me.lblGenStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblGenStatus.Location = New System.Drawing.Point(358, 9)
        Me.lblGenStatus.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblGenStatus.Name = "lblGenStatus"
        Me.lblGenStatus.Size = New System.Drawing.Size(0, 17)
        Me.lblGenStatus.TabIndex = 3
        '
        'grpPreview
        '
        Me.grpPreview.Controls.Add(Me.tlpPreview)
        Me.grpPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpPreview.Location = New System.Drawing.Point(0, 177)
        Me.grpPreview.Margin = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.grpPreview.Name = "grpPreview"
        Me.grpPreview.Size = New System.Drawing.Size(986, 356)
        Me.grpPreview.TabIndex = 4
        Me.grpPreview.TabStop = False
        Me.grpPreview.Text = "预览"
        '
        'tlpPreview
        '
        Me.tlpPreview.ColumnCount = 1
        Me.tlpPreview.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPreview.Controls.Add(Me.flpZoom, 0, 0)
        Me.tlpPreview.Controls.Add(Me.pnlPreviewHost, 0, 1)
        Me.tlpPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpPreview.Location = New System.Drawing.Point(3, 19)
        Me.tlpPreview.Name = "tlpPreview"
        Me.tlpPreview.RowCount = 2
        Me.tlpPreview.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpPreview.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPreview.Size = New System.Drawing.Size(980, 334)
        Me.tlpPreview.TabIndex = 0
        '
        'flpZoom
        '
        Me.flpZoom.AutoSize = True
        Me.flpZoom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpZoom.Controls.Add(Me.btnZoomOut)
        Me.flpZoom.Controls.Add(Me.btnZoomIn)
        Me.flpZoom.Controls.Add(Me.btnZoomFit)
        Me.flpZoom.Controls.Add(Me.btnZoom100)
        Me.flpZoom.Controls.Add(Me.lblZoom)
        Me.flpZoom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpZoom.Location = New System.Drawing.Point(0, 0)
        Me.flpZoom.Margin = New System.Windows.Forms.Padding(0)
        Me.flpZoom.Name = "flpZoom"
        Me.flpZoom.Size = New System.Drawing.Size(980, 31)
        Me.flpZoom.TabIndex = 0
        Me.flpZoom.WrapContents = False
        '
        'btnZoomOut
        '
        Me.btnZoomOut.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnZoomOut.Location = New System.Drawing.Point(3, 3)
        Me.btnZoomOut.Name = "btnZoomOut"
        Me.btnZoomOut.Size = New System.Drawing.Size(80, 25)
        Me.btnZoomOut.TabIndex = 0
        Me.btnZoomOut.Text = "缩小 −"
        Me.btnZoomOut.UseVisualStyleBackColor = True
        '
        'btnZoomIn
        '
        Me.btnZoomIn.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnZoomIn.Location = New System.Drawing.Point(89, 3)
        Me.btnZoomIn.Name = "btnZoomIn"
        Me.btnZoomIn.Size = New System.Drawing.Size(80, 25)
        Me.btnZoomIn.TabIndex = 1
        Me.btnZoomIn.Text = "放大 +"
        Me.btnZoomIn.UseVisualStyleBackColor = True
        '
        'btnZoomFit
        '
        Me.btnZoomFit.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnZoomFit.Location = New System.Drawing.Point(175, 3)
        Me.btnZoomFit.Name = "btnZoomFit"
        Me.btnZoomFit.Size = New System.Drawing.Size(90, 25)
        Me.btnZoomFit.TabIndex = 2
        Me.btnZoomFit.Text = "适应窗口"
        Me.btnZoomFit.UseVisualStyleBackColor = True
        '
        'btnZoom100
        '
        Me.btnZoom100.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnZoom100.Location = New System.Drawing.Point(271, 3)
        Me.btnZoom100.Name = "btnZoom100"
        Me.btnZoom100.Size = New System.Drawing.Size(100, 25)
        Me.btnZoom100.TabIndex = 3
        Me.btnZoom100.Text = "实际大小 100%"
        Me.btnZoom100.UseVisualStyleBackColor = True
        '
        'lblZoom
        '
        Me.lblZoom.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblZoom.AutoSize = True
        Me.lblZoom.ForeColor = System.Drawing.Color.DimGray
        Me.lblZoom.Location = New System.Drawing.Point(384, 7)
        Me.lblZoom.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblZoom.Name = "lblZoom"
        Me.lblZoom.Size = New System.Drawing.Size(68, 17)
        Me.lblZoom.TabIndex = 4
        Me.lblZoom.Text = "适应窗口"
        '
        'pnlPreviewHost
        '
        Me.pnlPreviewHost.AutoScroll = True
        Me.pnlPreviewHost.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.pnlPreviewHost.Controls.Add(Me.picPreview)
        Me.pnlPreviewHost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPreviewHost.Location = New System.Drawing.Point(0, 31)
        Me.pnlPreviewHost.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlPreviewHost.Name = "pnlPreviewHost"
        Me.pnlPreviewHost.Size = New System.Drawing.Size(980, 303)
        Me.pnlPreviewHost.TabIndex = 1
        '
        'picPreview
        '
        Me.picPreview.BackColor = System.Drawing.Color.White
        Me.picPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picPreview.Location = New System.Drawing.Point(0, 0)
        Me.picPreview.Name = "picPreview"
        Me.picPreview.Size = New System.Drawing.Size(980, 303)
        Me.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPreview.TabIndex = 0
        Me.picPreview.TabStop = False
        '
        'lblGenHint
        '
        Me.lblGenHint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblGenHint.AutoSize = True
        Me.lblGenHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblGenHint.Location = New System.Drawing.Point(0, 539)
        Me.lblGenHint.Margin = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.lblGenHint.MaximumSize = New System.Drawing.Size(980, 0)
        Me.lblGenHint.Name = "lblGenHint"
        Me.lblGenHint.Size = New System.Drawing.Size(200, 17)
        Me.lblGenHint.TabIndex = 5
        Me.lblGenHint.Text = "提示："
        '
        'tabDecode
        '
        Me.tabDecode.Controls.Add(Me.tlpDec)
        Me.tabDecode.Location = New System.Drawing.Point(4, 24)
        Me.tabDecode.Name = "tabDecode"
        Me.tabDecode.Padding = New System.Windows.Forms.Padding(3)
        Me.tabDecode.Size = New System.Drawing.Size(992, 622)
        Me.tabDecode.TabIndex = 1
        Me.tabDecode.Text = "识别 / 解码"
        Me.tabDecode.UseVisualStyleBackColor = True
        '
        'tlpDec
        '
        Me.tlpDec.ColumnCount = 1
        Me.tlpDec.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDec.Controls.Add(Me.flpDecActions, 0, 0)
        Me.tlpDec.Controls.Add(Me.dgvResults, 0, 1)
        Me.tlpDec.Controls.Add(Me.flpDecBottom, 0, 2)
        Me.tlpDec.Controls.Add(Me.lblDecHint, 0, 3)
        Me.tlpDec.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDec.Location = New System.Drawing.Point(3, 3)
        Me.tlpDec.Name = "tlpDec"
        Me.tlpDec.RowCount = 4
        Me.tlpDec.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDec.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDec.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDec.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDec.Size = New System.Drawing.Size(986, 616)
        Me.tlpDec.TabIndex = 0
        '
        'flpDecActions
        '
        Me.flpDecActions.AutoSize = True
        Me.flpDecActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpDecActions.Controls.Add(Me.btnAddImages)
        Me.flpDecActions.Controls.Add(Me.btnFromClipboard)
        Me.flpDecActions.Controls.Add(Me.btnClearResults)
        Me.flpDecActions.Controls.Add(Me.chkTryHarder)
        Me.flpDecActions.Controls.Add(Me.chkAutoRotate)
        Me.flpDecActions.Controls.Add(Me.chkTryInverted)
        Me.flpDecActions.Controls.Add(Me.chkMultiCode)
        Me.flpDecActions.Controls.Add(Me.lblCharset)
        Me.flpDecActions.Controls.Add(Me.cmbCharset)
        Me.flpDecActions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpDecActions.Location = New System.Drawing.Point(0, 0)
        Me.flpDecActions.Margin = New System.Windows.Forms.Padding(0)
        Me.flpDecActions.Name = "flpDecActions"
        Me.flpDecActions.Size = New System.Drawing.Size(986, 34)
        Me.flpDecActions.TabIndex = 0
        Me.flpDecActions.WrapContents = False
        '
        'btnAddImages
        '
        Me.btnAddImages.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnAddImages.Location = New System.Drawing.Point(3, 3)
        Me.btnAddImages.Name = "btnAddImages"
        Me.btnAddImages.Size = New System.Drawing.Size(120, 28)
        Me.btnAddImages.TabIndex = 0
        Me.btnAddImages.Text = "添加图片..."
        Me.btnAddImages.UseVisualStyleBackColor = True
        '
        'btnFromClipboard
        '
        Me.btnFromClipboard.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnFromClipboard.Location = New System.Drawing.Point(129, 3)
        Me.btnFromClipboard.Name = "btnFromClipboard"
        Me.btnFromClipboard.Size = New System.Drawing.Size(120, 28)
        Me.btnFromClipboard.TabIndex = 1
        Me.btnFromClipboard.Text = "识别剪贴板图片"
        Me.btnFromClipboard.UseVisualStyleBackColor = True
        '
        'btnClearResults
        '
        Me.btnClearResults.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnClearResults.Location = New System.Drawing.Point(255, 3)
        Me.btnClearResults.Name = "btnClearResults"
        Me.btnClearResults.Size = New System.Drawing.Size(90, 28)
        Me.btnClearResults.TabIndex = 2
        Me.btnClearResults.Text = "清空结果"
        Me.btnClearResults.UseVisualStyleBackColor = True
        '
        'chkTryHarder
        '
        Me.chkTryHarder.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkTryHarder.AutoSize = True
        Me.chkTryHarder.Checked = True
        Me.chkTryHarder.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTryHarder.Location = New System.Drawing.Point(358, 7)
        Me.chkTryHarder.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.chkTryHarder.Name = "chkTryHarder"
        Me.chkTryHarder.Size = New System.Drawing.Size(88, 21)
        Me.chkTryHarder.TabIndex = 3
        Me.chkTryHarder.Text = "深度识别"
        Me.chkTryHarder.UseVisualStyleBackColor = True
        '
        'chkAutoRotate
        '
        Me.chkAutoRotate.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkAutoRotate.AutoSize = True
        Me.chkAutoRotate.Checked = True
        Me.chkAutoRotate.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAutoRotate.Location = New System.Drawing.Point(452, 7)
        Me.chkAutoRotate.Name = "chkAutoRotate"
        Me.chkAutoRotate.Size = New System.Drawing.Size(88, 21)
        Me.chkAutoRotate.TabIndex = 4
        Me.chkAutoRotate.Text = "自动旋转"
        Me.chkAutoRotate.UseVisualStyleBackColor = True
        '
        'chkTryInverted
        '
        Me.chkTryInverted.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkTryInverted.AutoSize = True
        Me.chkTryInverted.Checked = True
        Me.chkTryInverted.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkTryInverted.Location = New System.Drawing.Point(546, 7)
        Me.chkTryInverted.Name = "chkTryInverted"
        Me.chkTryInverted.Size = New System.Drawing.Size(88, 21)
        Me.chkTryInverted.TabIndex = 5
        Me.chkTryInverted.Text = "反色识别"
        Me.chkTryInverted.UseVisualStyleBackColor = True
        '
        'chkMultiCode
        '
        Me.chkMultiCode.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.chkMultiCode.AutoSize = True
        Me.chkMultiCode.Location = New System.Drawing.Point(640, 7)
        Me.chkMultiCode.Name = "chkMultiCode"
        Me.chkMultiCode.Size = New System.Drawing.Size(88, 21)
        Me.chkMultiCode.TabIndex = 6
        Me.chkMultiCode.Text = "每图多码"
        Me.chkMultiCode.UseVisualStyleBackColor = True
        '
        'lblCharset
        '
        Me.lblCharset.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblCharset.AutoSize = True
        Me.lblCharset.Location = New System.Drawing.Point(741, 8)
        Me.lblCharset.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblCharset.Name = "lblCharset"
        Me.lblCharset.Size = New System.Drawing.Size(56, 17)
        Me.lblCharset.TabIndex = 7
        Me.lblCharset.Text = "字符集："
        '
        'cmbCharset
        '
        Me.cmbCharset.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbCharset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCharset.Location = New System.Drawing.Point(803, 4)
        Me.cmbCharset.Name = "cmbCharset"
        Me.cmbCharset.Size = New System.Drawing.Size(130, 25)
        Me.cmbCharset.TabIndex = 8
        '
        'dgvResults
        '
        Me.dgvResults.AllowUserToAddRows = False
        Me.dgvResults.AllowUserToDeleteRows = False
        Me.dgvResults.AllowUserToResizeRows = False
        Me.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvResults.BackgroundColor = System.Drawing.Color.White
        Me.dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResults.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colFile, Me.colFormat, Me.colContent, Me.colCost})
        Me.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvResults.Location = New System.Drawing.Point(0, 40)
        Me.dgvResults.Margin = New System.Windows.Forms.Padding(0, 6, 0, 6)
        Me.dgvResults.Name = "dgvResults"
        Me.dgvResults.ReadOnly = True
        Me.dgvResults.RowHeadersVisible = False
        Me.dgvResults.RowTemplate.Height = 24
        Me.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvResults.Size = New System.Drawing.Size(986, 536)
        Me.dgvResults.TabIndex = 1
        '
        'colFile
        '
        Me.colFile.FillWeight = 60.0!
        Me.colFile.HeaderText = "文件名"
        Me.colFile.Name = "colFile"
        Me.colFile.ReadOnly = True
        '
        'colFormat
        '
        Me.colFormat.FillWeight = 45.0!
        Me.colFormat.HeaderText = "码类型"
        Me.colFormat.Name = "colFormat"
        Me.colFormat.ReadOnly = True
        '
        'colContent
        '
        Me.colContent.FillWeight = 180.0!
        Me.colContent.HeaderText = "识别内容"
        Me.colContent.Name = "colContent"
        Me.colContent.ReadOnly = True
        '
        'colCost
        '
        Me.colCost.FillWeight = 30.0!
        Me.colCost.HeaderText = "耗时"
        Me.colCost.Name = "colCost"
        Me.colCost.ReadOnly = True
        '
        'flpDecBottom
        '
        Me.flpDecBottom.AutoSize = True
        Me.flpDecBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpDecBottom.Controls.Add(Me.btnExportCsv)
        Me.flpDecBottom.Controls.Add(Me.btnCopyAll)
        Me.flpDecBottom.Controls.Add(Me.lblDecStatus)
        Me.flpDecBottom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpDecBottom.Location = New System.Drawing.Point(0, 582)
        Me.flpDecBottom.Margin = New System.Windows.Forms.Padding(0)
        Me.flpDecBottom.Name = "flpDecBottom"
        Me.flpDecBottom.Size = New System.Drawing.Size(986, 34)
        Me.flpDecBottom.TabIndex = 2
        Me.flpDecBottom.WrapContents = False
        '
        'btnExportCsv
        '
        Me.btnExportCsv.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnExportCsv.Location = New System.Drawing.Point(3, 3)
        Me.btnExportCsv.Name = "btnExportCsv"
        Me.btnExportCsv.Size = New System.Drawing.Size(110, 28)
        Me.btnExportCsv.TabIndex = 0
        Me.btnExportCsv.Text = "导出 CSV"
        Me.btnExportCsv.UseVisualStyleBackColor = True
        '
        'btnCopyAll
        '
        Me.btnCopyAll.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnCopyAll.Location = New System.Drawing.Point(119, 3)
        Me.btnCopyAll.Name = "btnCopyAll"
        Me.btnCopyAll.Size = New System.Drawing.Size(110, 28)
        Me.btnCopyAll.TabIndex = 1
        Me.btnCopyAll.Text = "复制全部内容"
        Me.btnCopyAll.UseVisualStyleBackColor = True
        '
        'lblDecStatus
        '
        Me.lblDecStatus.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblDecStatus.AutoSize = True
        Me.lblDecStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblDecStatus.Location = New System.Drawing.Point(242, 8)
        Me.lblDecStatus.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblDecStatus.Name = "lblDecStatus"
        Me.lblDecStatus.Size = New System.Drawing.Size(0, 17)
        Me.lblDecStatus.TabIndex = 2
        '
        'lblDecHint
        '
        Me.lblDecHint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblDecHint.AutoSize = True
        Me.lblDecHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblDecHint.Location = New System.Drawing.Point(0, 622)
        Me.lblDecHint.Margin = New System.Windows.Forms.Padding(0, 6, 0, 0)
        Me.lblDecHint.MaximumSize = New System.Drawing.Size(980, 0)
        Me.lblDecHint.Name = "lblDecHint"
        Me.lblDecHint.Size = New System.Drawing.Size(200, 17)
        Me.lblDecHint.TabIndex = 3
        Me.lblDecHint.Text = "提示："
        '
        'tabBatch
        '
        Me.tabBatch.Controls.Add(Me.tlpBatch)
        Me.tabBatch.Location = New System.Drawing.Point(4, 24)
        Me.tabBatch.Name = "tabBatch"
        Me.tabBatch.Padding = New System.Windows.Forms.Padding(3)
        Me.tabBatch.Size = New System.Drawing.Size(992, 622)
        Me.tabBatch.TabIndex = 2
        Me.tabBatch.Text = "批量生成"
        Me.tabBatch.UseVisualStyleBackColor = True
        '
        'tlpBatch
        '
        Me.tlpBatch.ColumnCount = 1
        Me.tlpBatch.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBatch.Controls.Add(Me.lblBatchSource, 0, 0)
        Me.tlpBatch.Controls.Add(Me.txtBatchList, 0, 1)
        Me.tlpBatch.Controls.Add(Me.flpBatchSrc, 0, 2)
        Me.tlpBatch.Controls.Add(Me.tlpPath, 0, 3)
        Me.tlpBatch.Controls.Add(Me.flpNaming, 0, 4)
        Me.tlpBatch.Controls.Add(Me.flpBatchActions, 0, 5)
        Me.tlpBatch.Controls.Add(Me.flpBatchBottom, 0, 6)
        Me.tlpBatch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpBatch.Location = New System.Drawing.Point(3, 3)
        Me.tlpBatch.Name = "tlpBatch"
        Me.tlpBatch.RowCount = 7
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBatch.Size = New System.Drawing.Size(986, 616)
        Me.tlpBatch.TabIndex = 0
        '
        'lblBatchSource
        '
        Me.lblBatchSource.AutoSize = True
        Me.lblBatchSource.Location = New System.Drawing.Point(0, 0)
        Me.lblBatchSource.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.lblBatchSource.Name = "lblBatchSource"
        Me.lblBatchSource.Size = New System.Drawing.Size(500, 17)
        Me.lblBatchSource.TabIndex = 0
        Me.lblBatchSource.Text = "数据源（每行一条内容；空行与以 # 开头的行会被跳过）："
        '
        'txtBatchList
        '
        Me.txtBatchList.AcceptsReturn = True
        Me.txtBatchList.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtBatchList.Location = New System.Drawing.Point(0, 21)
        Me.txtBatchList.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.txtBatchList.Multiline = True
        Me.txtBatchList.Name = "txtBatchList"
        Me.txtBatchList.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtBatchList.Size = New System.Drawing.Size(986, 300)
        Me.txtBatchList.TabIndex = 1
        Me.txtBatchList.WordWrap = False
        '
        'flpBatchSrc
        '
        Me.flpBatchSrc.AutoSize = True
        Me.flpBatchSrc.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpBatchSrc.Controls.Add(Me.btnPickList)
        Me.flpBatchSrc.Controls.Add(Me.btnPasteList)
        Me.flpBatchSrc.Controls.Add(Me.btnClearList)
        Me.flpBatchSrc.Controls.Add(Me.lblListCount)
        Me.flpBatchSrc.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpBatchSrc.Location = New System.Drawing.Point(0, 325)
        Me.flpBatchSrc.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.flpBatchSrc.Name = "flpBatchSrc"
        Me.flpBatchSrc.Size = New System.Drawing.Size(986, 34)
        Me.flpBatchSrc.TabIndex = 2
        Me.flpBatchSrc.WrapContents = False
        '
        'btnPickList
        '
        Me.btnPickList.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnPickList.Location = New System.Drawing.Point(3, 3)
        Me.btnPickList.Name = "btnPickList"
        Me.btnPickList.Size = New System.Drawing.Size(130, 28)
        Me.btnPickList.TabIndex = 0
        Me.btnPickList.Text = "选择文本文件..."
        Me.btnPickList.UseVisualStyleBackColor = True
        '
        'btnPasteList
        '
        Me.btnPasteList.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnPasteList.Location = New System.Drawing.Point(139, 3)
        Me.btnPasteList.Name = "btnPasteList"
        Me.btnPasteList.Size = New System.Drawing.Size(130, 28)
        Me.btnPasteList.TabIndex = 1
        Me.btnPasteList.Text = "从剪贴板粘贴"
        Me.btnPasteList.UseVisualStyleBackColor = True
        '
        'btnClearList
        '
        Me.btnClearList.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnClearList.Location = New System.Drawing.Point(275, 3)
        Me.btnClearList.Name = "btnClearList"
        Me.btnClearList.Size = New System.Drawing.Size(80, 28)
        Me.btnClearList.TabIndex = 2
        Me.btnClearList.Text = "清空"
        Me.btnClearList.UseVisualStyleBackColor = True
        '
        'lblListCount
        '
        Me.lblListCount.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblListCount.AutoSize = True
        Me.lblListCount.ForeColor = System.Drawing.Color.DimGray
        Me.lblListCount.Location = New System.Drawing.Point(368, 8)
        Me.lblListCount.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblListCount.Name = "lblListCount"
        Me.lblListCount.Size = New System.Drawing.Size(80, 17)
        Me.lblListCount.TabIndex = 3
        Me.lblListCount.Text = "共 0 条"
        '
        'tlpPath
        '
        Me.tlpPath.ColumnCount = 4
        Me.tlpPath.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tlpPath.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPath.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tlpPath.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tlpPath.Controls.Add(Me.lblPath, 0, 0)
        Me.tlpPath.Controls.Add(Me.txtPath, 1, 0)
        Me.tlpPath.Controls.Add(Me.btnBrowse, 2, 0)
        Me.tlpPath.Controls.Add(Me.btnOpenFolder, 3, 0)
        Me.tlpPath.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpPath.Location = New System.Drawing.Point(0, 363)
        Me.tlpPath.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.tlpPath.Name = "tlpPath"
        Me.tlpPath.RowCount = 1
        Me.tlpPath.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpPath.Size = New System.Drawing.Size(986, 34)
        Me.tlpPath.TabIndex = 3
        '
        'lblPath
        '
        Me.lblPath.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPath.AutoSize = True
        Me.lblPath.Location = New System.Drawing.Point(3, 8)
        Me.lblPath.Name = "lblPath"
        Me.lblPath.Size = New System.Drawing.Size(80, 17)
        Me.lblPath.TabIndex = 0
        Me.lblPath.Text = "输出目录："
        '
        'txtPath
        '
        Me.txtPath.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPath.Location = New System.Drawing.Point(89, 5)
        Me.txtPath.Name = "txtPath"
        Me.txtPath.Size = New System.Drawing.Size(700, 23)
        Me.txtPath.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnBrowse.Location = New System.Drawing.Point(795, 3)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(100, 28)
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "选择文件夹..."
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'btnOpenFolder
        '
        Me.btnOpenFolder.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnOpenFolder.Location = New System.Drawing.Point(901, 3)
        Me.btnOpenFolder.Name = "btnOpenFolder"
        Me.btnOpenFolder.Size = New System.Drawing.Size(80, 28)
        Me.btnOpenFolder.TabIndex = 3
        Me.btnOpenFolder.Text = "打开目录"
        Me.btnOpenFolder.UseVisualStyleBackColor = True
        '
        'flpNaming
        '
        Me.flpNaming.AutoSize = True
        Me.flpNaming.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpNaming.Controls.Add(Me.lblNaming)
        Me.flpNaming.Controls.Add(Me.cmbNameTemplate)
        Me.flpNaming.Controls.Add(Me.lblNamingHint)
        Me.flpNaming.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpNaming.Location = New System.Drawing.Point(0, 401)
        Me.flpNaming.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.flpNaming.Name = "flpNaming"
        Me.flpNaming.Size = New System.Drawing.Size(986, 33)
        Me.flpNaming.TabIndex = 4
        Me.flpNaming.WrapContents = False
        '
        'lblNaming
        '
        Me.lblNaming.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblNaming.AutoSize = True
        Me.lblNaming.Location = New System.Drawing.Point(3, 8)
        Me.lblNaming.Name = "lblNaming"
        Me.lblNaming.Size = New System.Drawing.Size(80, 17)
        Me.lblNaming.TabIndex = 0
        Me.lblNaming.Text = "文件命名："
        '
        'cmbNameTemplate
        '
        Me.cmbNameTemplate.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cmbNameTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbNameTemplate.Location = New System.Drawing.Point(89, 4)
        Me.cmbNameTemplate.Name = "cmbNameTemplate"
        Me.cmbNameTemplate.Size = New System.Drawing.Size(220, 25)
        Me.cmbNameTemplate.TabIndex = 1
        '
        'lblNamingHint
        '
        Me.lblNamingHint.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblNamingHint.AutoSize = True
        Me.lblNamingHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblNamingHint.Location = New System.Drawing.Point(322, 8)
        Me.lblNamingHint.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblNamingHint.Name = "lblNamingHint"
        Me.lblNamingHint.Size = New System.Drawing.Size(400, 17)
        Me.lblNamingHint.TabIndex = 2
        Me.lblNamingHint.Text = "{序号}=行号，{内容}=内容前 20 个字符，{类型}=码类型；重名自动加序号"
        '
        'flpBatchActions
        '
        Me.flpBatchActions.AutoSize = True
        Me.flpBatchActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpBatchActions.Controls.Add(Me.btnBatchStart)
        Me.flpBatchActions.Controls.Add(Me.btnBatchCancel)
        Me.flpBatchActions.Controls.Add(Me.progressBar)
        Me.flpBatchActions.Controls.Add(Me.lblBatchStatus)
        Me.flpBatchActions.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpBatchActions.Location = New System.Drawing.Point(0, 438)
        Me.flpBatchActions.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.flpBatchActions.Name = "flpBatchActions"
        Me.flpBatchActions.Size = New System.Drawing.Size(986, 34)
        Me.flpBatchActions.TabIndex = 5
        Me.flpBatchActions.WrapContents = False
        '
        'btnBatchStart
        '
        Me.btnBatchStart.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnBatchStart.Location = New System.Drawing.Point(3, 3)
        Me.btnBatchStart.Name = "btnBatchStart"
        Me.btnBatchStart.Size = New System.Drawing.Size(140, 28)
        Me.btnBatchStart.TabIndex = 0
        Me.btnBatchStart.Text = "开始批量生成"
        Me.btnBatchStart.UseVisualStyleBackColor = True
        '
        'btnBatchCancel
        '
        Me.btnBatchCancel.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnBatchCancel.Enabled = False
        Me.btnBatchCancel.Location = New System.Drawing.Point(149, 3)
        Me.btnBatchCancel.Name = "btnBatchCancel"
        Me.btnBatchCancel.Size = New System.Drawing.Size(80, 28)
        Me.btnBatchCancel.TabIndex = 1
        Me.btnBatchCancel.Text = "取消"
        Me.btnBatchCancel.UseVisualStyleBackColor = True
        '
        'progressBar
        '
        Me.progressBar.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.progressBar.Location = New System.Drawing.Point(242, 6)
        Me.progressBar.Name = "progressBar"
        Me.progressBar.Size = New System.Drawing.Size(280, 22)
        Me.progressBar.TabIndex = 2
        '
        'lblBatchStatus
        '
        Me.lblBatchStatus.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBatchStatus.AutoSize = True
        Me.lblBatchStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.lblBatchStatus.Location = New System.Drawing.Point(535, 8)
        Me.lblBatchStatus.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblBatchStatus.Name = "lblBatchStatus"
        Me.lblBatchStatus.Size = New System.Drawing.Size(200, 17)
        Me.lblBatchStatus.TabIndex = 3
        '
        'flpBatchBottom
        '
        Me.flpBatchBottom.AutoSize = True
        Me.flpBatchBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpBatchBottom.Controls.Add(Me.btnExportFailed)
        Me.flpBatchBottom.Controls.Add(Me.lblBatchHint)
        Me.flpBatchBottom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpBatchBottom.Location = New System.Drawing.Point(0, 476)
        Me.flpBatchBottom.Margin = New System.Windows.Forms.Padding(0)
        Me.flpBatchBottom.Name = "flpBatchBottom"
        Me.flpBatchBottom.Size = New System.Drawing.Size(986, 34)
        Me.flpBatchBottom.TabIndex = 6
        Me.flpBatchBottom.WrapContents = False
        '
        'btnExportFailed
        '
        Me.btnExportFailed.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.btnExportFailed.Enabled = False
        Me.btnExportFailed.Location = New System.Drawing.Point(3, 3)
        Me.btnExportFailed.Name = "btnExportFailed"
        Me.btnExportFailed.Size = New System.Drawing.Size(140, 28)
        Me.btnExportFailed.TabIndex = 0
        Me.btnExportFailed.Text = "导出失败清单"
        Me.btnExportFailed.UseVisualStyleBackColor = True
        '
        'lblBatchHint
        '
        Me.lblBatchHint.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblBatchHint.AutoSize = True
        Me.lblBatchHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblBatchHint.Location = New System.Drawing.Point(156, 8)
        Me.lblBatchHint.Margin = New System.Windows.Forms.Padding(10, 0, 3, 0)
        Me.lblBatchHint.Name = "lblBatchHint"
        Me.lblBatchHint.Size = New System.Drawing.Size(500, 17)
        Me.lblBatchHint.TabIndex = 1
        Me.lblBatchHint.Text = "批量生成沿用「生成条码 / 二维码」页的码类型、尺寸、边距与配色，输出 PNG 图片。"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 700)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!)
        Me.KeyPreview = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "条码二维码工具"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.tabGenerate.ResumeLayout(False)
        Me.tlpGen.ResumeLayout(False)
        Me.tlpGen.PerformLayout()
        Me.tlpContent.ResumeLayout(False)
        Me.tlpContent.PerformLayout()
        Me.flpGenOptions.ResumeLayout(False)
        Me.flpGenOptions.PerformLayout()
        CType(Me.numWidth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numMargin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpColors.ResumeLayout(False)
        Me.flpColors.PerformLayout()
        Me.flpText.ResumeLayout(False)
        Me.flpText.PerformLayout()
        CType(Me.numTextSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numTextPad, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpGenActions.ResumeLayout(False)
        Me.flpGenActions.PerformLayout()
        Me.grpPreview.ResumeLayout(False)
        Me.tlpPreview.ResumeLayout(False)
        Me.tlpPreview.PerformLayout()
        Me.flpZoom.ResumeLayout(False)
        Me.flpZoom.PerformLayout()
        Me.pnlPreviewHost.ResumeLayout(False)
        CType(Me.picPreview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabDecode.ResumeLayout(False)
        Me.tlpDec.ResumeLayout(False)
        Me.tlpDec.PerformLayout()
        Me.flpDecActions.ResumeLayout(False)
        Me.flpDecActions.PerformLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpDecBottom.ResumeLayout(False)
        Me.flpDecBottom.PerformLayout()
        Me.tabBatch.ResumeLayout(False)
        Me.tlpBatch.ResumeLayout(False)
        Me.tlpBatch.PerformLayout()
        Me.flpBatchSrc.ResumeLayout(False)
        Me.flpBatchSrc.PerformLayout()
        Me.tlpPath.ResumeLayout(False)
        Me.tlpPath.PerformLayout()
        Me.flpNaming.ResumeLayout(False)
        Me.flpNaming.PerformLayout()
        Me.flpBatchActions.ResumeLayout(False)
        Me.flpBatchActions.PerformLayout()
        Me.flpBatchBottom.ResumeLayout(False)
        Me.flpBatchBottom.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuFileSaveAs As ToolStripMenuItem
    Friend WithEvents mnuFileDecode As ToolStripMenuItem
    Friend WithEvents mnuFileSep1 As ToolStripSeparator
    Friend WithEvents mnuFileExit As ToolStripMenuItem
    Friend WithEvents mnuHelp As ToolStripMenuItem
    Friend WithEvents mnuUsage As ToolStripMenuItem
    Friend WithEvents mnuDisclaimer As ToolStripMenuItem
    Friend WithEvents mnuAbout As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents lblStatus As ToolStripStatusLabel
    Friend WithEvents lblVersion As ToolStripStatusLabel
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tabGenerate As TabPage
    Friend WithEvents tlpGen As TableLayoutPanel
    Friend WithEvents tlpContent As TableLayoutPanel
    Friend WithEvents lblContent As Label
    Friend WithEvents txtContent As TextBox
    Friend WithEvents flpGenOptions As FlowLayoutPanel
    Friend WithEvents lblType As Label
    Friend WithEvents cmbType As ComboBox
    Friend WithEvents lblSize As Label
    Friend WithEvents cmbSize As ComboBox
    Friend WithEvents numWidth As NumericUpDown
    Friend WithEvents lblTimes As Label
    Friend WithEvents numHeight As NumericUpDown
    Friend WithEvents lblPx As Label
    Friend WithEvents lblMargin As Label
    Friend WithEvents numMargin As NumericUpDown
    Friend WithEvents lblMarginUnit As Label
    Friend WithEvents lblEC As Label
    Friend WithEvents cmbEC As ComboBox
    Friend WithEvents flpColors As FlowLayoutPanel
    Friend WithEvents lblFore As Label
    Friend WithEvents btnForeColor As Button
    Friend WithEvents lblBack As Label
    Friend WithEvents btnBackColor As Button
    Friend WithEvents flpText As FlowLayoutPanel
    Friend WithEvents chkShowText As CheckBox
    Friend WithEvents lblTextSize As Label
    Friend WithEvents numTextSize As NumericUpDown
    Friend WithEvents lblTextFont As Label
    Friend WithEvents cmbTextFont As ComboBox
    Friend WithEvents lblTextPad As Label
    Friend WithEvents numTextPad As NumericUpDown
    Friend WithEvents lblTextPadUnit As Label
    Friend WithEvents flpGenActions As FlowLayoutPanel
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnCopyImage As Button
    Friend WithEvents btnSaveAs As Button
    Friend WithEvents lblGenStatus As Label
    Friend WithEvents grpPreview As GroupBox
    Friend WithEvents tlpPreview As TableLayoutPanel
    Friend WithEvents flpZoom As FlowLayoutPanel
    Friend WithEvents btnZoomOut As Button
    Friend WithEvents btnZoomIn As Button
    Friend WithEvents btnZoomFit As Button
    Friend WithEvents btnZoom100 As Button
    Friend WithEvents lblZoom As Label
    Friend WithEvents pnlPreviewHost As Panel
    Friend WithEvents picPreview As PictureBox
    Friend WithEvents lblGenHint As Label
    Friend WithEvents tabDecode As TabPage
    Friend WithEvents tlpDec As TableLayoutPanel
    Friend WithEvents flpDecActions As FlowLayoutPanel
    Friend WithEvents btnAddImages As Button
    Friend WithEvents btnFromClipboard As Button
    Friend WithEvents btnClearResults As Button
    Friend WithEvents chkTryHarder As CheckBox
    Friend WithEvents chkAutoRotate As CheckBox
    Friend WithEvents chkTryInverted As CheckBox
    Friend WithEvents chkMultiCode As CheckBox
    Friend WithEvents lblCharset As Label
    Friend WithEvents cmbCharset As ComboBox
    Friend WithEvents dgvResults As DataGridView
    Friend WithEvents colFile As DataGridViewTextBoxColumn
    Friend WithEvents colFormat As DataGridViewTextBoxColumn
    Friend WithEvents colContent As DataGridViewTextBoxColumn
    Friend WithEvents colCost As DataGridViewTextBoxColumn
    Friend WithEvents flpDecBottom As FlowLayoutPanel
    Friend WithEvents btnExportCsv As Button
    Friend WithEvents btnCopyAll As Button
    Friend WithEvents lblDecStatus As Label
    Friend WithEvents lblDecHint As Label
    Friend WithEvents tabBatch As TabPage
    Friend WithEvents tlpBatch As TableLayoutPanel
    Friend WithEvents lblBatchSource As Label
    Friend WithEvents txtBatchList As TextBox
    Friend WithEvents flpBatchSrc As FlowLayoutPanel
    Friend WithEvents btnPickList As Button
    Friend WithEvents btnPasteList As Button
    Friend WithEvents btnClearList As Button
    Friend WithEvents lblListCount As Label
    Friend WithEvents tlpPath As TableLayoutPanel
    Friend WithEvents lblPath As Label
    Friend WithEvents txtPath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnOpenFolder As Button
    Friend WithEvents flpNaming As FlowLayoutPanel
    Friend WithEvents lblNaming As Label
    Friend WithEvents cmbNameTemplate As ComboBox
    Friend WithEvents lblNamingHint As Label
    Friend WithEvents flpBatchActions As FlowLayoutPanel
    Friend WithEvents btnBatchStart As Button
    Friend WithEvents btnBatchCancel As Button
    Friend WithEvents progressBar As ProgressBar
    Friend WithEvents lblBatchStatus As Label
    Friend WithEvents flpBatchBottom As FlowLayoutPanel
    Friend WithEvents btnExportFailed As Button
    Friend WithEvents lblBatchHint As Label
    Friend WithEvents ToolTip1 As ToolTip
End Class
