Imports System.Windows.Forms

''' <summary>
''' 免责声明窗口。
''' 首次启动时以"必须勾选同意才能继续"的模式显示；从菜单打开时只作阅读之用。
''' </summary>
Public Class Form4

    Private _requireAgreement As Boolean = True

    Public Sub New()
        InitializeComponent()
        AppInfo.ApplyIcon(Me)
    End Sub

    ''' <summary>以"仅查看"模式显示（不要求勾选同意，关闭按钮文案改为"关闭"）。</summary>
    Public Sub ShowDisclaimerOnly()
        _requireAgreement = False
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "免责声明 - " & AppInfo.AppName & " v" & AppInfo.AppVersion
        txtBody.Text = AppTexts.Disclaimer.Replace(vbLf, Environment.NewLine)
        txtBody.SelectionStart = 0
        txtBody.SelectionLength = 0

        If _requireAgreement Then
            chkAgree.Visible = True
            chkAgree.Checked = False
            btnAgree.Text = "同意并继续"
            btnAgree.Enabled = False
            btnCancel.Text = "不同意并退出"
            btnCancel.Visible = True
            Me.AcceptButton = Nothing
            Me.CancelButton = btnCancel
        Else
            chkAgree.Visible = False
            btnAgree.Text = "关闭"
            btnAgree.Enabled = True
            btnCancel.Visible = False
            Me.AcceptButton = btnAgree
            Me.CancelButton = btnAgree
        End If
    End Sub

    Private Sub chkAgree_CheckedChanged(sender As Object, e As EventArgs) Handles chkAgree.CheckedChanged
        If Not _requireAgreement Then Return
        btnAgree.Enabled = chkAgree.Checked
        If chkAgree.Checked Then
            Me.AcceptButton = btnAgree
        Else
            Me.AcceptButton = Nothing
        End If
    End Sub

    Private Sub btnAgree_Click(sender As Object, e As EventArgs) Handles btnAgree.Click
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        Try
            Clipboard.SetText(txtBody.Text)
        Catch ex As Exception
            AppLog.Write("复制免责声明", ex)
        End Try
    End Sub
End Class
