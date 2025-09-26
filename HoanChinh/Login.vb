Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports Microsoft.Data.SqlClient
Public Class Login
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")
    Dim cmd As Microsoft.Data.SqlClient.SqlCommand
    Private passwordEye As Button
    Private eyeOpenImg As Image
    Private eyeSlashImg As Image

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Dim Obj = New AdminLogin()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click
        Application.Exit()
    End Sub

    ' Placeholder (cue banner)
    <DllImport("user32.dll", CharSet:=CharSet.Unicode)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, lParam As String) As IntPtr
    End Function
    Private Const EM_SETCUEBANNER As Integer = &H1501
    Private eyeBtn As Button
    Private eyeOpen As Image
    Private eyeSlash As Image
    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim iconH As Integer = Math.Max(18, PasswordTb.Height - 4)
        eyeOpen = MakeEyeIcon(New Size(22, iconH), slash:=False)
        eyeSlash = MakeEyeIcon(New Size(22, iconH), slash:=True)
        AddEyeToggleFor(PasswordTb)
    End Sub
    Private Sub AddEyeToggleFor(tb As TextBox)
        eyeBtn = New Button With {
            .Size = New Size(tb.Height, tb.Height),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = tb.BackColor,
            .TabStop = False,
            .Cursor = Cursors.Hand,
            .ImageAlign = ContentAlignment.MiddleCenter
        }
        eyeBtn.FlatAppearance.BorderSize = 0
        eyeBtn.Image = eyeSlash ' đang ở trạng thái ẩn

        PositionEye(tb)
        AddHandler tb.LocationChanged, Sub() PositionEye(tb)
        AddHandler tb.SizeChanged,
            Sub()
                ' Khi TextBox thay đổi kích thước, vẽ lại icon cho sắc nét
                eyeOpen?.Dispose()
                eyeSlash?.Dispose()
                Dim iconH As Integer = Math.Max(18, tb.Height - 4)
                eyeOpen = MakeEyeIcon(New Size(22, iconH), False)
                eyeSlash = MakeEyeIcon(New Size(22, iconH), True)
                eyeBtn.Size = New Size(tb.Height, tb.Height)
                PositionEye(tb)
                eyeBtn.Image = If(tb.UseSystemPasswordChar, eyeSlash, eyeOpen)
            End Sub

        AddHandler eyeBtn.Click,
            Sub()
                tb.UseSystemPasswordChar = Not tb.UseSystemPasswordChar
                eyeBtn.Image = If(tb.UseSystemPasswordChar, eyeSlash, eyeOpen)
            End Sub

        tb.Parent.Controls.Add(eyeBtn)
        eyeBtn.BringToFront()
        Try
            Dim tt As New ToolTip()
            tt.SetToolTip(eyeBtn, "Hiện/Ẩn mật khẩu")
        Catch
        End Try
    End Sub

    Private Sub PositionEye(tb As TextBox)
        eyeBtn.Location = New Point(tb.Right - 5, tb.Top)
        eyeBtn.Height = tb.Height
        eyeBtn.Width = tb.Height
    End Sub

    '==== Vẽ icon mắt (trong suốt) bằng GDI+, có/không gạch chéo ====
    Private Function MakeEyeIcon(sz As Size, Optional slash As Boolean = False) As Bitmap
        Dim w As Integer = Math.Max(18, sz.Width)
        Dim h As Integer = Math.Max(18, sz.Height)
        Dim bmp As New Bitmap(w, h, Imaging.PixelFormat.Format32bppArgb)
        Using g = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.Clear(Color.Transparent)

            Dim margin As Integer = 2
            Dim eyeW As Integer = w - margin * 2
            Dim eyeH As Integer = CInt(h * 0.55)
            Dim eyeY As Integer = (h - eyeH) \ 2
            Dim rect As New Rectangle(margin, eyeY, eyeW, eyeH)

            ' viền mắt
            Using p As New Pen(Color.White, 2)
                g.DrawEllipse(p, rect)
            End Using

            ' con ngươi
            Dim pupilR As Integer = CInt(Math.Min(eyeW, eyeH) * 0.28)
            Dim pupilRect As New Rectangle((w - pupilR) \ 2, (h - pupilR) \ 2, pupilR, pupilR)
            Using b As New SolidBrush(Color.White)
                g.FillEllipse(b, pupilRect)
            End Using

            ' gạch chéo (trạng thái ẩn)
            If slash Then
                Using p2 As New Pen(Color.White, 2)
                    g.DrawLine(p2, margin, h - margin, w - margin, margin)
                End Using
            End If
        End Using
        Return bmp
    End Function

    Private Function Rounded(r As Rectangle, radius As Integer) As GraphicsPath
        Dim gp As New GraphicsPath()
        Dim d = radius * 2
        gp.AddArc(r.X, r.Y, d, d, 180, 90)
        gp.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        gp.CloseFigure()
        Return gp
    End Function

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        If UnameTb.Text = "" Or PasswordTb.Text = "" Then
            MsgBox("Nhập tên người dùng và mật khẩu")
        Else
            Con.Open()
            Dim query = "select * from UserTbl where [Họ và tên]='" & UnameTb.Text & "' and [Mật khẩu] ='" & PasswordTb.Text & "'"
            cmd = New Microsoft.Data.SqlClient.SqlCommand(query, Con)
            Dim sda As Microsoft.Data.SqlClient.SqlDataAdapter = New Microsoft.Data.SqlClient.SqlDataAdapter(cmd)
            Dim ds As DataSet = New DataSet()
            sda.Fill(ds)
            Dim a As Integer
            a = ds.Tables(0).Rows.Count
            If a = 0 Then
                MsgBox("Sai tên người dùng hoặc mật khẩu")
            Else
                Dim Bill = New Borrow
                Bill.Show()
                Me.Hide()
            End If
            Con.Close()
        End If
    End Sub
End Class