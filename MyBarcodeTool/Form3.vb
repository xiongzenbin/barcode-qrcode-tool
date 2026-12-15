Imports System.Text
Imports System.Windows.Forms

''' <summary>「帮助 → 关于」窗口：版本、开发者、联系方式与免责声明摘要。</summary>
Public Class Form3

    Public Sub New()
        InitializeComponent()
        AppInfo.ApplyIcon(Me)
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "关于 " & AppInfo.AppName
        lblTitle.Text = AppInfo.AppName & "  v" & AppInfo.AppVersion
        If Me.Icon IsNot Nothing Then
            Try
                picIcon.Image = Me.Icon.ToBitmap()
            Catch ex As Exception
                AppLog.Write("关于窗口图标", ex)
            End Try
        End If
        txtInfo.Text = BuildInfoText().Replace(vbLf, Environment.NewLine)
        txtInfo.SelectionStart = 0
        txtInfo.SelectionLength = 0
    End Sub

    Private Shared Function BuildInfoText() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("软件名称：" & AppInfo.AppName)
        sb.AppendLine("版本号　：" & AppInfo.AppVersion & "（程序集 " & AppInfo.AppVersionFull & "）")
        sb.AppendLine("构建日期：" & AppInfo.BuildDate)
        sb.AppendLine("开发者　：" & AppInfo.Developer)
        sb.AppendLine("邮箱　　：" & AppInfo.DeveloperEmail)
        sb.AppendLine("技术栈　：" & AppInfo.TechInfo)
        sb.AppendLine("版权　　：" & AppInfo.CopyrightText)
        sb.AppendLine()
        sb.AppendLine("主要功能")
        sb.AppendLine("· 生成 13 种条码 / 二维码：QR Code、Data Matrix、PDF417、Aztec、")
        sb.AppendLine("  Code 128 / 39 / 93、Codabar、ITF、EAN-13、EAN-8、UPC-A、UPC-E")
        sb.AppendLine("· 批量生成：文本文件或粘贴内容，自定义命名模板，可取消，失败清单可导出")
        sb.AppendLine("· 识别 / 解码：多选、拖放、剪贴板；深度识别、自动旋转、反色、每图多码")
        sb.AppendLine("· 结果导出 CSV / TXT（UTF-8，Excel 打开不乱码）")
        sb.AppendLine("· 生成参数、配色、字符集、窗口位置等设置自动记忆")
        sb.AppendLine()
        sb.AppendLine("免责声明（摘要）")
        sb.AppendLine("本软件为免费工具，按「现状」提供，不作任何形式的明示或默示担保。请自行验证")
        sb.AppendLine("生成结果，并在正式印刷或批量使用前进行实际扫码测试。因使用本软件造成的任何")
        sb.AppendLine("直接或间接损失，开发者不承担任何责任。请勿将本软件用于制作伪造、侵权、")
        sb.AppendLine("欺诈或违反法律法规的标识。本软件全程在本机离线运行，不联网、不上传、")
        sb.AppendLine("不收集任何用户数据。")
        sb.AppendLine()
        sb.AppendLine("完整条款请点击下方「免责声明」按钮查看。")
        Return sb.ToString().TrimEnd()
    End Function

    Private Sub btnDisclaimer_Click(sender As Object, e As EventArgs) Handles btnDisclaimer.Click
        Using frm As New Form4()
            frm.ShowDisclaimerOnly()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnUsage_Click(sender As Object, e As EventArgs) Handles btnUsage.Click
        Using frm As New Form2()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnCopyInfo_Click(sender As Object, e As EventArgs) Handles btnCopyInfo.Click
        Dim sb As New StringBuilder()
        sb.AppendLine(AppInfo.AppName & " v" & AppInfo.AppVersion & "（程序集 " & AppInfo.AppVersionFull & "）")
        sb.AppendLine("构建日期：" & AppInfo.BuildDate)
        sb.AppendLine("开发者：" & AppInfo.Developer & "　邮箱：" & AppInfo.DeveloperEmail)
        sb.AppendLine("操作系统：" & Environment.OSVersion.ToString() & "（" & If(Environment.Is64BitOperatingSystem, "64 位", "32 位") & "）")
        sb.AppendLine("运行时　：" & Environment.Version.ToString() & " / CLR " & GetClrVersion())
        sb.AppendLine("安装位置：" & Application.StartupPath)
        Try
            Clipboard.SetText(sb.ToString())
            MessageBox.Show(Me, "版本信息已复制到剪贴板，可直接粘贴给开发者。", "已复制",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            AppLog.Write("复制版本信息", ex)
            MessageBox.Show(Me, "复制失败：" & ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Shared Function GetClrVersion() As String
        Try
            Return System.Reflection.Assembly.GetExecutingAssembly().ImageRuntimeVersion
        Catch
            Return "未知"
        End Try
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
