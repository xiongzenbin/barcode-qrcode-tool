Imports System.IO
Imports System.Reflection

''' <summary>
''' 全局应用信息（名称、版本、开发者、联系方式），供标题栏、状态栏、关于窗口与安装包共用。
''' </summary>
Public NotInheritable Class AppInfo

    Public Const AppName As String = "条码二维码工具"
    Public Const AppVersion As String = "2.0.2"
    Public Const AppVersionFull As String = "2.0.2.0"
    Public Const Developer As String = "熊正斌"
    Public Const DeveloperEmail As String = "18970091560@189.cn"
    Public Const CopyrightText As String = "© 2026 熊正斌　保留所有权利"
    Public Const TechInfo As String = "VB.NET / .NET Framework 4.7.2 / ZXing.Net 0.16.11"
    Public Const BannerText As String = AppName & " v" & AppVersion

    Private Sub New()
    End Sub

    ''' <summary>窗口标题：条码二维码工具 v2.0.0</summary>
    Public Shared ReadOnly Property Title As String
        Get
            Return AppName & " v" & AppVersion
        End Get
    End Property

    ''' <summary>可执行文件的生成日期，用于"关于"窗口显示。</summary>
    Public Shared ReadOnly Property BuildDate As String
        Get
            Try
                Return File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location).ToString("yyyy-MM-dd")
            Catch
                Return "未知"
            End Try
        End Get
    End Property

    ''' <summary>用户数据目录：%APPDATA%\条码二维码工具</summary>
    Public Shared ReadOnly Property DataFolder As String
        Get
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName)
        End Get
    End Property

    ''' <summary>把 exe 自带的图标应用到窗体（标题栏图标）。</summary>
    Public Shared Sub ApplyIcon(form As System.Windows.Forms.Form)
        If form Is Nothing Then Return
        Try
            Using ico As Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
                If ico IsNot Nothing Then form.Icon = CType(ico.Clone(), Icon)
            End Using
        Catch
            ' 图标缺失不影响功能，忽略
        End Try
    End Sub
End Class
