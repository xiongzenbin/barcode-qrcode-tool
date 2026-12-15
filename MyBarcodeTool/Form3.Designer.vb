<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Me.flpHeader = New System.Windows.Forms.FlowLayoutPanel()
        Me.picIcon = New System.Windows.Forms.PictureBox()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtInfo = New System.Windows.Forms.TextBox()
        Me.flpButtons = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnCopyInfo = New System.Windows.Forms.Button()
        Me.btnUsage = New System.Windows.Forms.Button()
        Me.btnDisclaimer = New System.Windows.Forms.Button()
        Me.tlpMain.SuspendLayout()
        Me.flpHeader.SuspendLayout()
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.flpButtons.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpMain
        '
        Me.tlpMain.ColumnCount = 1
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.Controls.Add(Me.flpHeader, 0, 0)
        Me.tlpMain.Controls.Add(Me.txtInfo, 0, 1)
        Me.tlpMain.Controls.Add(Me.flpButtons, 0, 2)
        Me.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpMain.Location = New System.Drawing.Point(12, 12)
        Me.tlpMain.Name = "tlpMain"
        Me.tlpMain.RowCount = 3
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpMain.Size = New System.Drawing.Size(656, 496)
        Me.tlpMain.TabIndex = 0
        '
        'flpHeader
        '
        Me.flpHeader.AutoSize = True
        Me.flpHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpHeader.Controls.Add(Me.picIcon)
        Me.flpHeader.Controls.Add(Me.lblTitle)
        Me.flpHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpHeader.Location = New System.Drawing.Point(0, 0)
        Me.flpHeader.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.flpHeader.Name = "flpHeader"
        Me.flpHeader.Size = New System.Drawing.Size(656, 76)
        Me.flpHeader.TabIndex = 0
        Me.flpHeader.WrapContents = False
        '
        'picIcon
        '
        Me.picIcon.Location = New System.Drawing.Point(0, 0)
        Me.picIcon.Margin = New System.Windows.Forms.Padding(0, 0, 12, 0)
        Me.picIcon.Name = "picIcon"
        Me.picIcon.Size = New System.Drawing.Size(72, 72)
        Me.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picIcon.TabIndex = 0
        Me.picIcon.TabStop = False
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft YaHei UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(84, 6)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(0, 6, 3, 0)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(200, 27)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "条码二维码工具"
        '
        'txtInfo
        '
        Me.txtInfo.BackColor = System.Drawing.Color.White
        Me.txtInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtInfo.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!)
        Me.txtInfo.Location = New System.Drawing.Point(0, 84)
        Me.txtInfo.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.txtInfo.Multiline = True
        Me.txtInfo.Name = "txtInfo"
        Me.txtInfo.ReadOnly = True
        Me.txtInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtInfo.Size = New System.Drawing.Size(656, 370)
        Me.txtInfo.TabIndex = 1
        '
        'flpButtons
        '
        Me.flpButtons.AutoSize = True
        Me.flpButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.flpButtons.Controls.Add(Me.btnClose)
        Me.flpButtons.Controls.Add(Me.btnCopyInfo)
        Me.flpButtons.Controls.Add(Me.btnUsage)
        Me.flpButtons.Controls.Add(Me.btnDisclaimer)
        Me.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill
        Me.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
        Me.flpButtons.Location = New System.Drawing.Point(0, 462)
        Me.flpButtons.Margin = New System.Windows.Forms.Padding(0)
        Me.flpButtons.Name = "flpButtons"
        Me.flpButtons.Size = New System.Drawing.Size(656, 34)
        Me.flpButtons.TabIndex = 2
        Me.flpButtons.WrapContents = False
        '
        'btnClose
        '
        Me.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnClose.Location = New System.Drawing.Point(566, 3)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(90, 28)
        Me.btnClose.TabIndex = 0
        Me.btnClose.Text = "确定"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnCopyInfo
        '
        Me.btnCopyInfo.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnCopyInfo.Location = New System.Drawing.Point(426, 3)
        Me.btnCopyInfo.Name = "btnCopyInfo"
        Me.btnCopyInfo.Size = New System.Drawing.Size(134, 28)
        Me.btnCopyInfo.TabIndex = 1
        Me.btnCopyInfo.Text = "复制版本信息"
        Me.btnCopyInfo.UseVisualStyleBackColor = True
        '
        'btnUsage
        '
        Me.btnUsage.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnUsage.Location = New System.Drawing.Point(330, 3)
        Me.btnUsage.Name = "btnUsage"
        Me.btnUsage.Size = New System.Drawing.Size(90, 28)
        Me.btnUsage.TabIndex = 2
        Me.btnUsage.Text = "使用说明"
        Me.btnUsage.UseVisualStyleBackColor = True
        '
        'btnDisclaimer
        '
        Me.btnDisclaimer.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.btnDisclaimer.Location = New System.Drawing.Point(234, 3)
        Me.btnDisclaimer.Name = "btnDisclaimer"
        Me.btnDisclaimer.Size = New System.Drawing.Size(90, 28)
        Me.btnDisclaimer.TabIndex = 3
        Me.btnDisclaimer.Text = "免责声明"
        Me.btnDisclaimer.UseVisualStyleBackColor = True
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(680, 520)
        Me.Controls.Add(Me.tlpMain)
        Me.Font = New System.Drawing.Font("Microsoft YaHei UI", 9.0!)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(620, 480)
        Me.Name = "Form3"
        Me.Padding = New System.Windows.Forms.Padding(12)
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "关于"
        Me.tlpMain.ResumeLayout(False)
        Me.tlpMain.PerformLayout()
        Me.flpHeader.ResumeLayout(False)
        Me.flpHeader.PerformLayout()
        CType(Me.picIcon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.flpButtons.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents flpHeader As FlowLayoutPanel
    Friend WithEvents picIcon As PictureBox
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtInfo As TextBox
    Friend WithEvents flpButtons As FlowLayoutPanel
    Friend WithEvents btnClose As Button
    Friend WithEvents btnCopyInfo As Button
    Friend WithEvents btnUsage As Button
    Friend WithEvents btnDisclaimer As Button
End Class
