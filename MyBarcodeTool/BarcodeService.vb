Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Text
Imports ZXing
Imports ZXing.Aztec
Imports ZXing.Common
Imports ZXing.Datamatrix
Imports ZXing.PDF417
Imports ZXing.QrCode
Imports ZXing.QrCode.Internal
Imports BarcodeReader = ZXing.Windows.Compatibility.BarcodeReader
Imports BarcodeWriter = ZXing.Windows.Compatibility.BarcodeWriter
Imports QrCodeEncodingOptions = ZXing.QrCode.QrCodeEncodingOptions

''' <summary>一种可生成的码制。</summary>
Public Class BarcodeKind
    Public Property Key As String              ' 稳定标识，用于写入配置文件
    Public Property Name As String             ' 界面显示名
    Public Property Format As BarcodeFormat
    Public Property TwoDimensional As Boolean  ' 是否二维码族
    Public Property Sample As String           ' 示例内容
    Public Property Rule As String             ' 内容格式要求（界面提示）

    Public Overrides Function ToString() As String
        Return Name
    End Function
End Class

''' <summary>生成参数。</summary>
Public Class GenerateOptions
    Public Property Kind As BarcodeKind
    Public Property Width As Integer = 400
    Public Property Height As Integer = 400
    Public Property Margin As Integer = 10
    Public Property ForeColor As Color = Color.Black
    Public Property BackColor As Color = Color.White
    Public Property ErrorCorrection As String = "M"   ' L / M / Q / H，仅 QR 有效

    ' ---- 底部文字（由本程序统一绘制，取代 ZXing 内置文字）----
    Public Property ShowText As Boolean = False        ' 是否在码下方显示内容文字
    Public Property TextFontFamily As String = "微软雅黑"
    Public Property TextFontSize As Integer = 20       ' 字号，单位：像素
    Public Property TextPadding As Integer = 6         ' 文字与码之间的间距，单位：像素
End Class

''' <summary>一次成功的识别结果。</summary>
Public Class DecodeHit
    Public Property Text As String
    Public Property FormatName As String
    Public Property Points As ResultPoint()
End Class

''' <summary>解码参数。</summary>
Public Class DecodeOptions
    Public Property TryHarder As Boolean = True
    Public Property AutoRotate As Boolean = True
    Public Property TryInverted As Boolean = True
    Public Property MultiCode As Boolean = False
    Public Property CharacterSet As String = ""       ' 空字符串表示自动
End Class

''' <summary>内置码制清单。</summary>
Public NotInheritable Class BarcodeCatalog

    Private Sub New()
    End Sub

    Public Shared ReadOnly Kinds As New List(Of BarcodeKind) From {
        New BarcodeKind With {.Key = "qrcode", .Name = "QR Code（二维码）", .Format = BarcodeFormat.QR_CODE, .TwoDimensional = True,
            .Sample = "https://www.example.com/订单/20260926",
            .Rule = "支持任意字符（中文、网址、换行等）。纠错级别越高越抗污损，但码面更密。"},
        New BarcodeKind With {.Key = "datamatrix", .Name = "Data Matrix", .Format = BarcodeFormat.DATA_MATRIX, .TwoDimensional = True,
            .Sample = "DM-20260926-0001",
            .Rule = "支持任意字符，适合小尺寸、高密度标识（工业零件、医疗器械）。"},
        New BarcodeKind With {.Key = "pdf417", .Name = "PDF417", .Format = BarcodeFormat.PDF_417, .TwoDimensional = True,
            .Sample = "PDF417 示例内容 20260926",
            .Rule = "支持中文与较长文本，常用于证件、物流面单。"},
        New BarcodeKind With {.Key = "aztec", .Name = "Aztec", .Format = BarcodeFormat.AZTEC, .TwoDimensional = True,
            .Sample = "AZTEC-20260926",
            .Rule = "支持任意字符，常用于车票、登机牌。"},
        New BarcodeKind With {.Key = "code128", .Name = "Code 128", .Format = BarcodeFormat.CODE_128, .TwoDimensional = False,
            .Sample = "XSCK2026092600007778",
            .Rule = "仅支持 ASCII 字符（数字、字母、常用符号），不支持中文。密度高，最常用的一维码。"},
        New BarcodeKind With {.Key = "code39", .Name = "Code 39", .Format = BarcodeFormat.CODE_39, .TwoDimensional = False,
            .Sample = "CODE39-2026",
            .Rule = "仅支持 0-9、A-Z 及 - . 空格 $ / + %（会自动转大写）。"},
        New BarcodeKind With {.Key = "code93", .Name = "Code 93", .Format = BarcodeFormat.CODE_93, .TwoDimensional = False,
            .Sample = "CODE93-2026",
            .Rule = "字符集同 Code 39，但更紧凑。"},
        New BarcodeKind With {.Key = "codabar", .Name = "Codabar", .Format = BarcodeFormat.CODABAR, .TwoDimensional = False,
            .Sample = "1234567",
            .Rule = "仅支持 0-9 与 - $ : / . +；首尾的起始/终止符 A-D 会自动补齐。"},
        New BarcodeKind With {.Key = "itf", .Name = "ITF（交叉二五码）", .Format = BarcodeFormat.ITF, .TwoDimensional = False,
            .Sample = "12345678",
            .Rule = "仅支持数字，且位数必须为偶数（常用于物流箱码）。"},
        New BarcodeKind With {.Key = "ean13", .Name = "EAN-13", .Format = BarcodeFormat.EAN_13, .TwoDimensional = False,
            .Sample = "690123456789",
            .Rule = "12 位或 13 位数字（12 位时自动补校验位），商品条码。"},
        New BarcodeKind With {.Key = "ean8", .Name = "EAN-8", .Format = BarcodeFormat.EAN_8, .TwoDimensional = False,
            .Sample = "6901234",
            .Rule = "7 位或 8 位数字（7 位时自动补校验位）。"},
        New BarcodeKind With {.Key = "upca", .Name = "UPC-A", .Format = BarcodeFormat.UPC_A, .TwoDimensional = False,
            .Sample = "12345678901",
            .Rule = "11 位或 12 位数字（11 位时自动补校验位）。"},
        New BarcodeKind With {.Key = "upce", .Name = "UPC-E", .Format = BarcodeFormat.UPC_E, .TwoDimensional = False,
            .Sample = "1234567",
            .Rule = "7 位或 8 位数字（UPC-A 的压缩形式，8 位时含校验位）。"}
    }

    Public Shared Function Find(key As String) As BarcodeKind
        For Each k As BarcodeKind In Kinds
            If String.Equals(k.Key, key, StringComparison.OrdinalIgnoreCase) Then Return k
        Next
        Return Kinds(0)
    End Function

    Public Shared Function FindByName(name As String) As BarcodeKind
        For Each k As BarcodeKind In Kinds
            If String.Equals(k.Name, name, StringComparison.Ordinal) Then Return k
        Next
        Return Nothing
    End Function
End Class

''' <summary>内容校验与规范化。</summary>
Public NotInheritable Class BarcodeContent

    Private Sub New()
    End Sub

    Private Const Code39Alphabet As String = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%"
    Private Const CodabarAlphabet As String = "0123456789-$:/.+"

    ''' <summary>把用户输入整理成该码制可编码的形式（例如自动大写、补 Codabar 起止符）。</summary>
    Public Shared Function Normalize(kind As BarcodeKind, content As String) As String
        If kind Is Nothing OrElse content Is Nothing Then Return content
        Dim s As String = content.Trim()

        Select Case kind.Format
            Case BarcodeFormat.CODE_39, BarcodeFormat.CODE_93
                Return s.ToUpperInvariant()
            Case BarcodeFormat.CODABAR
                s = s.ToUpperInvariant().Replace(" ", "")
                If s.Length = 0 Then Return s
                If s.Length = 1 OrElse Not "ABCD".Contains(s.Substring(0, 1)) OrElse Not "ABCD".Contains(s.Substring(s.Length - 1, 1)) Then
                    Return "A" & s & "A"
                End If
                Return s
            Case Else
                Return s
        End Select
    End Function

    ''' <summary>校验内容是否符合码制要求；返回 Nothing 表示通过，否则返回面向用户的中文提示。</summary>
    Public Shared Function Validate(kind As BarcodeKind, content As String) As String
        If kind Is Nothing Then Return "未选择码类型。"
        Dim s As String = If(content, "").Trim()
        If s.Length = 0 Then Return "请输入要生成的内容。"

        Select Case kind.Format
            Case BarcodeFormat.QR_CODE, BarcodeFormat.DATA_MATRIX, BarcodeFormat.PDF_417, BarcodeFormat.AZTEC
                If s.Length > 2000 Then Return "内容过长（" & s.Length & " 字符），建议不超过 2000 字符，否则码面过密难以识读。"
                Return Nothing

            Case BarcodeFormat.CODE_128
                For Each ch As Char In s
                    If AscW(ch) > 127 Then Return "Code 128 只支持 ASCII 字符，不能包含中文「" & ch & "」。请改用 QR Code、Data Matrix、PDF417 或 Aztec。"
                Next
                If s.Length > 80 Then Return "Code 128 内容过长（" & s.Length & " 字符），建议不超过 80 字符。"
                Return Nothing

            Case BarcodeFormat.CODE_39, BarcodeFormat.CODE_93
                Dim up As String = s.ToUpperInvariant()
                For Each ch As Char In up
                    If Code39Alphabet.IndexOf(ch) < 0 Then
                        Return kind.Name & " 不支持字符「" & ch & "」。可用字符：0-9、A-Z 及 - . 空格 $ / + %。"
                    End If
                Next
                Return Nothing

            Case BarcodeFormat.CODABAR
                Dim core As String = s.ToUpperInvariant().Replace(" ", "")
                If core.Length > 0 AndAlso "ABCD".Contains(core.Substring(0, 1)) AndAlso core.Length > 1 AndAlso "ABCD".Contains(core.Substring(core.Length - 1, 1)) Then
                    core = core.Substring(1, core.Length - 2)
                End If
                For Each ch As Char In core
                    If CodabarAlphabet.IndexOf(ch) < 0 Then
                        Return "Codabar 不支持字符「" & ch & "」。可用字符：0-9 及 - $ : / . +"
                    End If
                Next
                Return Nothing

            Case BarcodeFormat.ITF
                For Each ch As Char In s
                    If ch < "0"c OrElse ch > "9"c Then Return "ITF（交叉二五码）只支持数字，不能包含「" & ch & "」。"
                Next
                If s.Length < 4 Then Return "ITF（交叉二五码）至少需要 4 位数字。"
                If s.Length Mod 2 <> 0 Then Return "ITF（交叉二五码）要求数字个数为偶数，当前为 " & s.Length & " 位（奇数）。请增删一位。"
                Return Nothing

            Case BarcodeFormat.EAN_13
                Return ValidateDigits(kind.Name, s, 12, 13)
            Case BarcodeFormat.EAN_8
                Return ValidateDigits(kind.Name, s, 7, 8)
            Case BarcodeFormat.UPC_A
                Return ValidateDigits(kind.Name, s, 11, 12)
            Case BarcodeFormat.UPC_E
                Return ValidateDigits(kind.Name, s, 7, 8)

            Case Else
                Return Nothing
        End Select
    End Function

    Private Shared Function ValidateDigits(name As String, s As String, minLen As Integer, maxLen As Integer) As String
        For Each ch As Char In s
            If ch < "0"c OrElse ch > "9"c Then Return name & " 只支持数字，不能包含「" & ch & "」。"
        Next
        If s.Length < minLen OrElse s.Length > maxLen Then
            If minLen = maxLen Then Return name & " 需要 " & minLen & " 位数字，当前为 " & s.Length & " 位。"
            Return name & " 需要 " & minLen & "-" & maxLen & " 位数字，当前为 " & s.Length & " 位。"
        End If
        Return Nothing
    End Function
End Class

''' <summary>条码/二维码生成与识别核心。</summary>
Public NotInheritable Class BarcodeService

    Private Sub New()
    End Sub

    ''' <summary>生成位图。调用方负责 Dispose 返回的对象。</summary>
    Public Shared Function Generate(content As String, opt As GenerateOptions) As Bitmap
        If opt Is Nothing Then Throw New ArgumentNullException("opt")
        If opt.Kind Is Nothing Then Throw New ArgumentException("未选择码类型。")
        If String.IsNullOrEmpty(content) Then Throw New ArgumentException("内容不能为空。")

        Dim w As Integer = Math.Max(32, opt.Width)
        Dim h As Integer = Math.Max(32, opt.Height)
        Dim margin As Integer = Math.Max(0, opt.Margin)

        ' 底部文字占用的高度（含上下间距）；文字画在配置的高度之内，因此输出图片尺寸仍等于所设尺寸
        Dim textArea As Integer = MeasureTextArea(content, opt, h)
        Dim barHeight As Integer = Math.Max(24, h - textArea)

        Dim options As EncodingOptions = BuildEncodingOptions(opt, w, barHeight, margin)

        Dim writer As New BarcodeWriter With {
            .Format = opt.Kind.Format,
            .Options = options
        }

        Dim raw As Bitmap = Nothing
        Try
            raw = writer.Write(content)
        Catch ex As Exception
            Throw New InvalidOperationException("生成失败：" & FriendlyWriterMessage(ex, opt.Kind), ex)
        End Try

        Try
            Dim colored As Bitmap = ApplyColors(raw, opt.ForeColor, opt.BackColor)
            If textArea <= 0 Then Return colored
            Try
                Dim composed As Bitmap = ComposeBottomText(colored, content, opt, textArea)
                colored.Dispose()
                Return composed
            Catch
                colored.Dispose()
                Throw
            End Try
        Finally
            raw.Dispose()
        End Try
    End Function

    Private Shared Function BuildEncodingOptions(opt As GenerateOptions, w As Integer, h As Integer, margin As Integer) As EncodingOptions
        Select Case opt.Kind.Format
            Case BarcodeFormat.QR_CODE
                Return New QrCodeEncodingOptions With {
                    .CharacterSet = "UTF-8",
                    .DisableECI = True,
                    .Width = w,
                    .Height = h,
                    .Margin = margin,
                    .ErrorCorrection = ErrorCorrectionFor(opt.ErrorCorrection)
                }
            Case BarcodeFormat.DATA_MATRIX
                Return New DatamatrixEncodingOptions With {
                    .CharacterSet = "UTF-8",
                    .Width = w,
                    .Height = h,
                    .Margin = margin
                }
            Case BarcodeFormat.PDF_417
                Return New PDF417EncodingOptions With {
                    .CharacterSet = "UTF-8",
                    .Width = w,
                    .Height = h,
                    .Margin = margin
                }
            Case BarcodeFormat.AZTEC
                Return New AztecEncodingOptions With {
                    .CharacterSet = "UTF-8",
                    .Width = w,
                    .Height = h,
                    .Margin = margin
                }
            Case Else
                ' 一维码：关掉 ZXing 内置的内容文字，改由本程序统一绘制（字号可调、不会重复）
                Return New EncodingOptions With {
                    .Width = w,
                    .Height = h,
                    .Margin = margin,
                    .PureBarcode = True
                }
        End Select
    End Function

    ''' <summary>底部文字默认字体。</summary>
    Public Const DefaultTextFont As String = "微软雅黑"

    ''' <summary>可选字体（界面下拉框用）。</summary>
    Public Shared ReadOnly TextFontChoices As String() = {"微软雅黑", "宋体", "黑体", "楷体", "Arial", "Consolas"}

    Private Shared Function CreateTextFont(opt As GenerateOptions, size As Integer) As Font
        Dim family As String = If(String.IsNullOrEmpty(opt.TextFontFamily), DefaultTextFont, opt.TextFontFamily)
        Dim px As Single = Math.Max(8, size)
        Try
            Return New Font(family, px, FontStyle.Regular, GraphicsUnit.Pixel)
        Catch
            Return New Font(FontFamily.GenericSansSerif, px, FontStyle.Regular, GraphicsUnit.Pixel)
        End Try
    End Function

    ''' <summary>计算底部文字需要的总高度；不需要文字时返回 0。不会超过图片高度的 2/3。</summary>
    Private Shared Function MeasureTextArea(text As String, opt As GenerateOptions, totalHeight As Integer) As Integer
        If opt Is Nothing OrElse Not opt.ShowText OrElse String.IsNullOrEmpty(text) Then Return 0
        Dim pad As Integer = Math.Max(0, opt.TextPadding)
        Using f As Font = CreateTextFont(opt, opt.TextFontSize)
            Using g As Graphics = Graphics.FromImage(New Bitmap(1, 1))
                Dim area As Integer = CInt(Math.Ceiling(f.GetHeight(g))) + pad * 2 + 2
                Return Math.Min(area, Math.Max(0, totalHeight - 24))
            End Using
        End Using
    End Function

    ''' <summary>
    ''' 把码与底部文字合成到一张固定尺寸的图片里：
    ''' 码占上方，文字居中画在下方，整图高度 = 码高 + 文字区高（等于用户设置的尺寸）。
    ''' 文字过宽时自动逐级缩小字号（最低 8 像素），仍放不下才用省略号截断。
    ''' </summary>
    Private Shared Function ComposeBottomText(src As Bitmap, text As String, opt As GenerateOptions, textArea As Integer) As Bitmap
        Dim width As Integer = src.Width
        Dim totalHeight As Integer = src.Height + textArea
        Dim pad As Integer = Math.Max(0, opt.TextPadding)
        Dim dst As New Bitmap(width, totalHeight, PixelFormat.Format32bppArgb)
        Try
            Using g As Graphics = Graphics.FromImage(dst)
                g.Clear(opt.BackColor)
                g.DrawImageUnscaled(src, 0, 0)
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                Dim maxWidth As Integer = Math.Max(8, width - 6)
                Dim size As Integer = Math.Max(8, opt.TextFontSize)
                Dim font As Font = CreateTextFont(opt, size)
                Try
                    Dim measured As SizeF = g.MeasureString(text, font)
                    While measured.Width > maxWidth AndAlso size > 8
                        size -= 1
                        font.Dispose()
                        font = CreateTextFont(opt, size)
                        measured = g.MeasureString(text, font)
                    End While

                    Dim textHeight As Integer = Math.Max(1, textArea - pad * 2)
                    Dim rect As New RectangleF(3, src.Height + pad, width - 6, textHeight)
                    Using sf As New StringFormat()
                        sf.Alignment = StringAlignment.Center
                        sf.LineAlignment = StringAlignment.Center
                        sf.Trimming = StringTrimming.EllipsisCharacter
                        sf.FormatFlags = StringFormatFlags.NoWrap
                        Using br As New SolidBrush(opt.ForeColor)
                            g.DrawString(text, font, br, rect, sf)
                        End Using
                    End Using
                Finally
                    font.Dispose()
                End Try
            End Using
            Return dst
        Catch
            dst.Dispose()
            Throw
        End Try
    End Function

    Private Shared Function ErrorCorrectionFor(level As String) As ErrorCorrectionLevel
        Select Case If(level, "M").Trim().ToUpperInvariant()
            Case "L" : Return ErrorCorrectionLevel.L
            Case "Q" : Return ErrorCorrectionLevel.Q
            Case "H" : Return ErrorCorrectionLevel.H
            Case Else : Return ErrorCorrectionLevel.M
        End Select
    End Function

    Private Shared Function FriendlyWriterMessage(ex As Exception, kind As BarcodeKind) As String
        Dim msg As String = ex.Message
        If msg.IndexOf("too big", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
           msg.IndexOf("large", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return "内容过长，当前尺寸放不下。" & kind.Name & " 请增大尺寸或缩短内容。"
        End If
        If msg.IndexOf("digits", StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return kind.Name & " 的内容位数不符合要求（" & msg & "）。"
        End If
        Return msg & "（码类型：" & kind.Name & "）"
    End Function

    ''' <summary>把 ZXing 生成的黑白位图重新着色（黑 → 前景色，白 → 背景色）。</summary>
    Private Shared Function ApplyColors(src As Bitmap, fore As Color, back As Color) As Bitmap
        Dim dst As New Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb)
        Try
            Using g As Graphics = Graphics.FromImage(dst)
                g.Clear(back)
                g.InterpolationMode = InterpolationMode.NearestNeighbor
                g.PixelOffsetMode = PixelOffsetMode.Half
                Using attr As New ImageAttributes()
                    attr.SetRemapTable(New ColorMap() {
                        New ColorMap With {.OldColor = Color.Black, .NewColor = fore},
                        New ColorMap With {.OldColor = Color.White, .NewColor = back}
                    })
                    g.DrawImage(src, New Rectangle(0, 0, src.Width, src.Height),
                                0, 0, src.Width, src.Height, GraphicsUnit.Pixel, attr)
                End Using
            End Using
            Return dst
        Catch
            dst.Dispose()
            Throw
        End Try
    End Function

    ' ==================== 识别 ====================

    ''' <summary>识别单张图片，返回所有命中的码。elapsedMs 为耗时（毫秒）。</summary>
    Public Shared Function Decode(image As Bitmap, opt As DecodeOptions, ByRef elapsedMs As Long) As List(Of DecodeHit)
        Dim hits As New List(Of DecodeHit)
        If image Is Nothing Then
            elapsedMs = 0
            Return hits
        End If
        If opt Is Nothing Then opt = New DecodeOptions()

        Dim sw As Stopwatch = Stopwatch.StartNew()
        Dim reader As New BarcodeReader()
        reader.AutoRotate = opt.AutoRotate
        reader.Options.TryHarder = opt.TryHarder
        reader.Options.TryInverted = opt.TryInverted
        If Not String.IsNullOrEmpty(opt.CharacterSet) Then
            reader.Options.CharacterSet = opt.CharacterSet
        End If

        Try
            If opt.MultiCode Then
                Dim results As Result() = reader.DecodeMultiple(image)
                If results IsNot Nothing Then
                    For Each r As Result In results
                        If r IsNot Nothing AndAlso r.Text IsNot Nothing Then hits.Add(ToHit(r))
                    Next
                End If
            Else
                Dim r As Result = reader.Decode(image)
                If r IsNot Nothing AndAlso r.Text IsNot Nothing Then hits.Add(ToHit(r))
            End If
        Catch ex As Exception
            AppLog.Write("识别", ex)
        Finally
            sw.Stop()
            elapsedMs = sw.ElapsedMilliseconds
        End Try

        Return hits
    End Function

    Private Shared Function ToHit(r As Result) As DecodeHit
        Return New DecodeHit With {
            .Text = r.Text,
            .FormatName = FormatDisplayName(r.BarcodeFormat),
            .Points = r.ResultPoints
        }
    End Function

    ''' <summary>把 ZXing 的格式枚举翻译成界面友好的名称。</summary>
    Public Shared Function FormatDisplayName(f As BarcodeFormat) As String
        For Each k As BarcodeKind In BarcodeCatalog.Kinds
            If k.Format = f Then Return k.Name
        Next
        Select Case f
            Case BarcodeFormat.RSS_14 : Return "RSS-14"
            Case BarcodeFormat.RSS_EXPANDED : Return "RSS Expanded"
            Case BarcodeFormat.MSI : Return "MSI"
            Case BarcodeFormat.PLESSEY : Return "Plessey"
            Case BarcodeFormat.MAXICODE : Return "MaxiCode"
            Case BarcodeFormat.UPC_EAN_EXTENSION : Return "UPC/EAN 扩展"
            Case Else : Return f.ToString()
        End Select
    End Function

    ''' <summary>可用于"另存为"的图片格式。</summary>
    Public Shared Function ImageFormatFromExtension(ext As String) As ImageFormat
        Select Case If(ext, "").TrimStart("."c).ToLowerInvariant()
            Case "jpg", "jpeg" : Return ImageFormat.Jpeg
            Case "bmp" : Return ImageFormat.Bmp
            Case "gif" : Return ImageFormat.Gif
            Case "tif", "tiff" : Return ImageFormat.Tiff
            Case Else : Return ImageFormat.Png
        End Select
    End Function
End Class
