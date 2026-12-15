Imports System.Collections.ObjectModel
Imports System.Windows.Forms

' 应用程序级事件。首次启动时先弹出免责声明，必须勾选「我已阅读并同意」才能进入主界面。
Namespace My

    Partial Friend Class MyApplication

        Protected Overrides Function OnInitialize(commandLineArgs As ReadOnlyCollection(Of String)) As Boolean
            Dim ok As Boolean = MyBase.OnInitialize(commandLineArgs)
            If Not ok Then Return False
            If Not ConfirmDisclaimer() Then Return False
            Return True
        End Function

        ''' <summary>首次运行需确认免责声明；返回 False 表示用户不同意，程序直接退出。</summary>
        Private Shared Function ConfirmDisclaimer() As Boolean
            Try
                Dim settings As AppSettings = AppSettings.Current
                If settings.GetBool("DisclaimerAccepted", False) Then Return True

                Using dlg As New Form4()
                    If dlg.ShowDialog() <> DialogResult.OK Then
                        AppLog.Write("用户未同意免责声明，程序退出。")
                        Return False
                    End If
                End Using

                settings.SetValue("DisclaimerAccepted", True)
                settings.Save()
                Return True
            Catch ex As Exception
                ' 确认流程本身出错时不阻断用户使用
                AppLog.Write("首次启动免责声明确认", ex)
                Return True
            End Try
        End Function
    End Class

End Namespace
