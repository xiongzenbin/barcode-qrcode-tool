Imports System.IO
Imports System.Text
Imports System.Windows.Forms

''' <summary>「帮助 → 使用说明」窗口。</summary>
Public Class Form2

    Public Sub New()
        InitializeComponent()
        AppInfo.ApplyIcon(Me)
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "使用说明 - " & AppInfo.AppName & " v" & AppInfo.AppVersion
        txtBody.Text = AppTexts.Usage.Replace(vbLf, Environment.NewLine)
        txtBody.SelectionStart = 0
        txtBody.SelectionLength = 0
    End Sub

    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        Try
            Clipboard.SetText(txtBody.Text)
            lblTip.Text = "已复制全文到剪贴板。"
        Catch ex As Exception
            AppLog.Write("复制使用说明", ex)
            MessageBox.Show(Me, "复制失败：" & ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Using dlg As New SaveFileDialog()
            dlg.Title = "保存使用说明"
            dlg.Filter = "文本文件 (*.txt)|*.txt"
            dlg.DefaultExt = "txt"
            dlg.FileName = AppInfo.AppName & "_使用说明_v" & AppInfo.AppVersion & ".txt"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllText(dlg.FileName, txtBody.Text, New UTF8Encoding(True))
                lblTip.Text = "已保存：" & dlg.FileName
            Catch ex As Exception
                AppLog.Write("保存使用说明", ex)
                MessageBox.Show(Me, "保存失败：" & ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
