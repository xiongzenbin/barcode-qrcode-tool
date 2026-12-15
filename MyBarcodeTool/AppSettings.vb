Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>
''' 轻量级配置持久化：%APPDATA%\条码二维码工具\settings.ini
''' 存 key=value 文本，重启后自动恢复上次使用的码制、尺寸、配色、目录等。
''' </summary>
Public Class AppSettings

    Private Shared _current As AppSettings

    ''' <summary>全局唯一实例（首次访问时自动读取磁盘）。</summary>
    Public Shared ReadOnly Property Current As AppSettings
        Get
            If _current Is Nothing Then _current = LoadFromDisk()
            Return _current
        End Get
    End Property

    Private ReadOnly _items As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _filePath As String

    Private Sub New(filePath As String)
        _filePath = filePath
    End Sub

    ' ================= 读写 =================

    Private Shared Function LoadFromDisk() As AppSettings
        Dim filePath As String = Path.Combine(AppInfo.DataFolder, "settings.ini")
        Dim s As New AppSettings(filePath)
        Try
            If File.Exists(filePath) Then
                For Each line As String In File.ReadAllLines(filePath, Encoding.UTF8)
                    Dim t As String = line.Trim()
                    If t.Length = 0 OrElse t.StartsWith("#"c) Then Continue For
                    Dim i As Integer = t.IndexOf("="c)
                    If i <= 0 Then Continue For
                    s._items(t.Substring(0, i).Trim()) = t.Substring(i + 1).Trim()
                Next
            End If
        Catch ex As Exception
            AppLog.Write("读取配置失败：" & ex.Message)
        End Try
        Return s
    End Function

    ''' <summary>把配置写回磁盘。</summary>
    Public Sub Save()
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath))
            Dim sb As New StringBuilder()
            sb.AppendLine("# " & AppInfo.AppName & " v" & AppInfo.AppVersion & " 用户配置")
            For Each kv As KeyValuePair(Of String, String) In _items
                sb.AppendLine(kv.Key & "=" & kv.Value)
            Next
            File.WriteAllText(_filePath, sb.ToString(), New UTF8Encoding(False))
        Catch ex As Exception
            AppLog.Write("保存配置失败：" & ex.Message)
        End Try
    End Sub

    ' ================= 取值 =================

    Public Function GetString(key As String, defaultValue As String) As String
        Dim v As String = Nothing
        If _items.TryGetValue(key, v) AndAlso v IsNot Nothing Then Return v
        Return defaultValue
    End Function

    Public Function GetInt(key As String, defaultValue As Integer) As Integer
        Dim v As Integer
        If Integer.TryParse(GetString(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, v) Then Return v
        Return defaultValue
    End Function

    Public Function GetBool(key As String, defaultValue As Boolean) As Boolean
        Dim v As String = GetString(key, "").Trim()
        If v.Equals("True", StringComparison.OrdinalIgnoreCase) OrElse v = "1" Then Return True
        If v.Equals("False", StringComparison.OrdinalIgnoreCase) OrElse v = "0" Then Return False
        Return defaultValue
    End Function

    Public Function SetValue(key As String, value As String) As AppSettings
        _items(key) = If(value, "")
        Return Me
    End Function

    Public Function SetValue(key As String, value As Integer) As AppSettings
        Return SetValue(key, value.ToString(CultureInfo.InvariantCulture))
    End Function

    Public Function SetValue(key As String, value As Boolean) As AppSettings
        Return SetValue(key, If(value, "True", "False"))
    End Function

    Public Function SetColor(key As String, value As System.Drawing.Color) As AppSettings
        Return SetValue(key, value.ToArgb().ToString(CultureInfo.InvariantCulture))
    End Function

    Public Function GetColor(key As String, defaultValue As System.Drawing.Color) As System.Drawing.Color
        Dim raw As String = GetString(key, "")
        Dim argb As Integer
        If raw.Length > 0 AndAlso Integer.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, argb) Then
            Return System.Drawing.Color.FromArgb(argb)
        End If
        Return defaultValue
    End Function
End Class

''' <summary>简易日志：%APPDATA%\条码二维码工具\logs\yyyyMMdd.log，只保留最近 30 天。</summary>
Public NotInheritable Class AppLog

    Private Sub New()
    End Sub

    Public Shared Sub Write(message As String)
        Try
            Dim dir As String = Path.Combine(AppInfo.DataFolder, "logs")
            Directory.CreateDirectory(dir)
            Dim logFile As String = Path.Combine(dir, DateTime.Now.ToString("yyyyMMdd") & ".log")
            File.AppendAllText(logFile,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & "  " & message & Environment.NewLine,
                New UTF8Encoding(False))
            CleanupOldLogs(dir)
        Catch
            ' 记录日志失败时静默处理，绝不影响主流程
        End Try
    End Sub

    Public Shared Sub Write(context As String, ex As Exception)
        Write(context & "：" & ex.GetType().Name & " - " & ex.Message)
    End Sub

    Private Shared Sub CleanupOldLogs(dir As String)
        Dim limit As DateTime = DateTime.Now.AddDays(-30)
        For Each f As String In Directory.GetFiles(dir, "*.log")
            Try
                If File.GetLastWriteTime(f) < limit Then File.Delete(f)
            Catch
            End Try
        Next
    End Sub
End Class
