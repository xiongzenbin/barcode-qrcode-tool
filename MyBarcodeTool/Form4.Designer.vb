<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.tlpMain = New System.Windows.Forms.TableLayoutPanel()
        Me.lblHead = New System.Windows.Forms.Label()
        Me.txtBody = New System.Windows.Forms.TextBox()
        Me.chkAgree = New System.Windows.Forms.CheckBox()
        Me.flpButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnAgree = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.btnCopy = New System.Windows.Forms.Button()
        Me.tlpMain.SuspendLayout()
        Me.flpButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpMain
        '
        Me.tlpMain.ColumnCount = 1
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.Controls.Add(Me.lblHead, 0, 0)
        Me.tlpMain.Controls.Add(Me.txtBody, 0, 1)
        Me.tlpMain.Controls.Add(Me.chkAgree, 0, 2)
        Me.tlpMain.Controls.Add(Me.flpButtons, 0, 3)
        Me.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpMain.Location = New System.Drawing.Point(12, 12)
        Me.tlpMain.Name = "tlpMain"
        Me.tlpMain.RowCount = 4
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpMain.Size = New System.Drawing.Size(736, 576)
        Me.tlpMain.TabIndex = 0
        '
        'lblHead
        '
        Me.lblHead.AutoSize = True
        Me.lblHead.Font = New System.Drawing.Font("Microsoft YaHei UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblHead.Location = New System.Drawing.Point(0, 0)
        Me.lblHead.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.lblHead.Name = "lblHead"
        Me.lblHead.Size = New System.Drawing.Size(300, 20)
        Me.lblHead.TabIndex = 0
        Me.lblHead.Text = "免责声明与使用条款"
        '
        'txtBody
        '
        Me.txtBody.BackColor = System.Drawing.Color.White
        Me.txtBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtBody.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!)
        Me.txtBody.Location = New System.Drawing.Point(0, 28)
        Me.txtBody.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.txtBody.Multiline = True
        Me.txtBody.Name = "txtBody"
        Me.txtBody.ReadOnly = True
        Me.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtBody.Size = New System.Drawing.Size(736, 480)
        Me.txtBody.TabIndex = 1
        '
        'chkAgree
        '
        Me.chkAgree.AutoSize = True
        Me.chkAgree.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkAgree.Location = New System.Drawing.Point(0, 516)
        Me.chkAgree.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.chkAgree.Name = "chkAgree"
        Me.chkAgree.Size = New System.Drawing.Size(300, 21)
        Me.chkAgree.TabIndex = 2
        Me.chkAgree.Text = "我已阅读、理解并同意上述全部条款"
        Me.chkAgree.UseVisualStyleBackColor = True
        '
        'flpButtons
        '
        Me.flpButtons.AutoSize = True
        Me.flpButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpButtons.Controls.Add(Me.btnAgree)
        Me.flpButtons.Controls.Add(Me.btnCancel)
        Me.flpButtons.Controls.Add(Me.btnCopy)
        Me.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.flpButtons.Location = New System.Drawing.Point(0, 545)
        Me.flpButtons.Margin = New System.Windows.Forms.Padding(0)
        Me.flpButtons.Name = "flpButtons"
        Me.flpButtons.Size = New System.Drawing.Size(736, 31)
        Me.flpButtons.TabIndex = 3
        Me.flpButtons.WrapContents = False
        '
        'btnAgree
        '
        Me.btnAgree.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnAgree.Location = New System.Drawing.Point(596, 0)
        Me.btnAgree.Margin = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btnAgree.Name = "btnAgree"
        Me.btnAgree.Size = New System.Drawing.Size(140, 31)
        Me.btnAgree.TabIndex = 0
        Me.btnAgree.Text = "同意并继续"
        Me.btnAgree.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnCancel.Location = New System.Drawing.Point(456, 0)
        Me.btnCancel.Margin = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(140, 31)
        Me.btnCancel.TabIndex = 1
        Me.btnCancel.Text = "不同意并退出"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'btnCopy
        '
        Me.btnCopy.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnCopy.Location = New System.Drawing.Point(356, 0)
        Me.btnCopy.Margin = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btnCopy.Name = "btnCopy"
        Me.btnCopy.Size = New System.Drawing.Size(100, 31)
        Me.btnCopy.TabIndex = 2
        Me.btnCopy.Text = "复制全文"
        Me.btnCopy.UseVisualStyleBackColor = True
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 600)
        Me.Controls.Add(Me.tlpMain)
        Me.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(680, 520)
        Me.Name = "Form4"
        Me.Padding = New System.Windows.Forms.Padding(12)
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "免责声明"
        Me.tlpMain.ResumeLayout(False)
        Me.tlpMain.PerformLayout()
        Me.flpButtons.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents lblHead As Label
    Friend WithEvents txtBody As TextBox
    Friend WithEvents chkAgree As CheckBox
    Friend WithEvents flpButtons As FlowLayoutPanel
    Friend WithEvents btnAgree As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnCopy As Button
End Class
