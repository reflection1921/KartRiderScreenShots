Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Public Class Form1
    Private Declare Function GetAsyncKeyState Lib "User32" (ByVal vkey As Integer) As Integer

    Public Function GetActiveProcess() As Process
        Dim hWnd As IntPtr = NativeMethods.GetForegroundWindow()
        Dim ProcessID As UInteger = 0

        NativeMethods.GetWindowThreadProcessId(hWnd, ProcessID)

        Return If(ProcessID <> 0, Process.GetProcessById(ProcessID), Nothing)
    End Function

    Public Sub CaptureApplication(ByVal procName As String, path As String)
        Dim proc = Process.GetProcessesByName(procName)(0)
        Dim rect = New User32.Rect()
        User32.GetWindowRect(proc.MainWindowHandle, rect)
        Dim width As Integer = (rect.right - rect.left - 4)
        Dim height As Integer = (rect.bottom - rect.top - 2)
        Dim bmp = New Bitmap(width, height, PixelFormat.Format32bppArgb)

        '//MsgBox("W: " & width & vbCrLf & "H: " & height & vbCrLf & "L: " & rect.left & vbCrLf & "T: " & rect.top)

        Using graphics As Graphics = Graphics.FromImage(bmp)
            graphics.CopyFromScreen(rect.left + 2, rect.top, 0, 0, New Size(width, height), CopyPixelOperation.SourceCopy)
        End Using

        Try
            Clipboard.SetImage(bmp)
        Catch ex As exception
        End Try

        bmp.Save(path, ImageFormat.Png)
    End Sub

    Private Class User32
        <StructLayout(LayoutKind.Sequential)>
        Public Structure Rect
            Public left As Integer
            Public top As Integer
            Public right As Integer
            Public bottom As Integer
        End Structure

        <DllImport("user32.dll")>
        Public Shared Function GetWindowRect(ByVal hWnd As IntPtr, ByRef rect As Rect) As IntPtr

        End Function
    End Class

    Dim dateMin As String = ""
    Dim num As Integer = 1


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            Dim ActiveProcess As Process = GetActiveProcess()

            If ActiveProcess IsNot Nothing AndAlso ActiveProcess.ProcessName = "KartRider" Then
                '//TextBox1.Text = "활성화"
            Else
                Exit Sub
            End If

            If GetAsyncKeyState(Keys.F4) Then

                Timer1.Enabled = False

                If dateMin = Now.Minute.ToString Then
                Else
                    dateMin = Now.Minute.ToString
                    num = 1
                End If
                '//MsgBox(System.Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷\shot_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & "_" & num.ToString("D3") & ".png")
                '//CaptureApplication("KartRider", "C:\Users\dlwhd\Documents\카트라이더\스샷2\test.png")
                createDirectory()
                CaptureApplication("KartRider", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷2\shot_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & "_" & num.ToString("D3") & ".png")
                'If IO.File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\跑跑卡丁车\图片\shot_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & "_" & num.ToString("D3") & ".jpg") Then
                '    '//IO.File.Delete(IO.File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\跑跑卡丁车\图片\shot_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & "_" & num.ToString("D3") & ".jpg"))
                'End If
                '//bmp.Save(Environment.SpecialFolder.MyDocuments & "\카트라이더\스샷2\shot_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & "_" & num.ToString("D3") & ".png", Imaging.ImageFormat.Png)
                num = num + 1
                Timer1.Enabled = True
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub createDirectory()
        If IO.Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷2") = False Then
            IO.Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷2")
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        createDirectory()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        createDirectory()
        Process.Start("explorer.exe", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷2")
    End Sub

    Private Sub 열기ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 열기ToolStripMenuItem.Click
        Me.Show()
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            Me.Hide()
        End If
    End Sub

    Private Sub 저장폴더열기ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 저장폴더열기ToolStripMenuItem.Click
        createDirectory()
        Process.Start("explorer.exe", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\카트라이더\스크린샷2")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MsgBox("ⓒ R : >" & vbCrLf & "http://chihaya.kr" & vbCrLf & "이 프로그램은 넥슨 측의 요청에 따라 제공이 중단될 수 있습니다.", vbInformation, "정보")
    End Sub

    Private Sub 정보ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 정보ToolStripMenuItem.Click
        MsgBox("ⓒ R : >" & vbCrLf & "http://chihaya.kr" & vbCrLf & "이 프로그램은 넥슨 측의 요청에 따라 제공이 중단될 수 있습니다.", vbInformation, "정보")
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
    End Sub

    Private Sub 종료ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles 종료ToolStripMenuItem.Click
        End
    End Sub
End Class
