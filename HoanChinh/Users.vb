Imports System.Data.SqlClient
Imports System.Reflection
Imports Microsoft.Data.SqlClient

Public Class Users
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")

    Private Sub Populate()
        Con.Open()
        Dim query As String = "SELECT * FROM UserTbl"
        Dim adapter As New Microsoft.Data.SqlClient.SqlDataAdapter(query, Con)
        Dim builder As New Microsoft.Data.SqlClient.SqlCommandBuilder(adapter)
        Dim ds As New DataSet()
        adapter.Fill(ds)
        UserDGV.DataSource = ds.Tables(0)
        Con.Close()
    End Sub
    Private Sub Reset()
        UnameTb.Text = ""
        PhoneTb.Text = ""
        AddressTb.Text = ""
        PasswordTb.Text = ""
        Key = 0
    End Sub

    Private Sub Users_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UserDGV = Me.UserDGV
        Populate()
        TweakBooksGrid()
        SetupGrids()
    End Sub
    Private Sub SetupGrids()
        BeautifyGrid(UserDGV, centerHeader:=True)
    End Sub
    Private Sub TweakBooksGrid()
        Dim g = UserDGV
        If g Is Nothing OrElse g.Columns.Count = 0 Then Return

        For Each c As DataGridViewColumn In g.Columns
            c.MinimumWidth = 60
            ' canh giữa các cột số lượng / id
            If c.HeaderText.ToLower().Contains("lượng") OrElse
               c.HeaderText.ToLower().Contains("qty") OrElse
               c.HeaderText.ToLower().Contains("bId".ToLower()) OrElse
               c.HeaderText.ToLower().Contains("id") Then
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                c.FillWeight = 70
            End If
            ' định dạng tiền
            If c.HeaderText.ToLower().Contains("giá") OrElse
               c.HeaderText.ToLower().Contains("price") Then
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                c.DefaultCellStyle.Format = "#,0 đ"
                c.FillWeight = 90
            End If
            ' cột tiêu đề sách rộng hơn
            If c.HeaderText.ToLower().Contains("tiêu đề") OrElse
               c.HeaderText.ToLower().Contains("title") OrElse
               c.HeaderText.ToLower().Contains("sách") Then
                c.FillWeight = 160
            End If
        Next
    End Sub
    Private Sub BeautifyGrid(dgv As DataGridView, Optional centerHeader As Boolean = False)
        If dgv Is Nothing Then Return

        ' Double buffer cho mượt
        Try
            dgv.GetType().InvokeMember("DoubleBuffered",
            BindingFlags.NonPublic Or BindingFlags.Instance Or BindingFlags.SetProperty,
            Nothing, dgv, New Object() {True})
        Catch
        End Try

        ' ----- Bảng màu tối -----
        Dim accent As Color = Color.FromArgb(19, 102, 102)
        Dim bg As Color = Color.FromArgb(23, 30, 34)
        Dim cellBg As Color = Color.FromArgb(25, 32, 37)
        Dim altRow As Color = Color.FromArgb(28, 36, 42)
        Dim headerBg As Color = Color.FromArgb(33, 41, 48)
        Dim headerText As Color = Color.FromArgb(230, 236, 244)
        Dim fore As Color = Color.FromArgb(215, 221, 228)
        Dim gridCol As Color = Color.FromArgb(55, 63, 70)

        ' ----- Khung & hành vi -----
        dgv.BackgroundColor = bg
        dgv.BorderStyle = BorderStyle.None
        dgv.GridColor = gridCol
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.RowHeadersVisible = False
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToResizeRows = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.MultiSelect = False
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' ----- Ô dữ liệu -----
        dgv.DefaultCellStyle.BackColor = cellBg
        dgv.DefaultCellStyle.ForeColor = fore
        dgv.DefaultCellStyle.SelectionBackColor = accent
        dgv.DefaultCellStyle.SelectionForeColor = Color.White
        dgv.DefaultCellStyle.Padding = New Padding(6, 6, 6, 6)
        dgv.DefaultCellStyle.Font = New Font("Tahoma", 10.0!, FontStyle.Regular)
        dgv.AlternatingRowsDefaultCellStyle.BackColor = altRow
        dgv.RowTemplate.Height = 34

        ' ----- Header -----
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgv.ColumnHeadersDefaultCellStyle.BackColor = headerBg
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = headerText
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Tahoma", 11.0!, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(0, 6, 0, 6)
        dgv.ColumnHeadersDefaultCellStyle.Alignment =
        If(centerHeader, DataGridViewContentAlignment.MiddleCenter, DataGridViewContentAlignment.MiddleLeft)
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        dgv.ColumnHeadersHeight = 40

        ' Viền dưới header màu accent cho rõ ranh giới
        RemoveHandler dgv.CellPainting, Nothing
        AddHandler dgv.CellPainting,
        Sub(s, e)
            If e.RowIndex = -1 AndAlso e.ColumnIndex >= 0 Then
                e.PaintBackground(e.ClipBounds, False)
                e.PaintContent(e.ClipBounds)
                Using p As New Pen(accent, 2)
                    e.Graphics.DrawLine(p, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                                           e.CellBounds.Right, e.CellBounds.Bottom - 1)
                End Using
                e.Handled = True
            End If
        End Sub
    End Sub
    Dim Key = 0
    Private Sub UserDGV_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles UserDGV.CellMouseClick
        Dim row As DataGridViewRow = UserDGV.Rows(e.RowIndex)
        UnameTb.Text = row.Cells(1).Value.ToString
        PhoneTb.Text = row.Cells(2).Value.ToString
        AddressTb.Text = row.Cells(3).Value.ToString
        PasswordTb.Text = row.Cells(4).Value.ToString
        If UnameTb.Text = "" Then
            Key = 0
        Else
            Key = Convert.ToInt32(row.Cells(0).Value.ToString)
        End If
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Dim Obj = New Dashboard()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox10_Click(sender As Object, e As EventArgs) Handles PictureBox10.Click
        If UnameTb.Text = "" Or PhoneTb.Text = "" Or AddressTb.Text = "" Or PasswordTb.Text = "" Then
            MsgBox("thieu thong tin")
        Else
            Con.Open()
            Dim query As String
            query = "insert into UserTbl values ('" & UnameTb.Text & "' ,'" & PhoneTb.Text & "' ,'" & AddressTb.Text & "' ,'" & PasswordTb.Text & "')"
            Dim cmd As New Microsoft.Data.SqlClient.SqlCommand(query, Con)
            cmd.ExecuteNonQuery()
            MsgBox("luu thanh cong")
            Con.Close()
            Populate()
            Reset()
        End If
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If Key = 0 Then MessageBox.Show("Hãy chọn dòng cần sửa.") : Return
        If UnameTb.Text = "" Or PhoneTb.Text = "" Or AddressTb.Text = "" Or PasswordTb.Text = "" Then
            MessageBox.Show("Thiếu thông tin") : Return
        End If

        Try
            Con.Open()
            Dim sql As String =
                "UPDATE [UserTbl] " &
                "SET [Họ và tên]=@Name, [Số điện thoại]=@Phone, [Địa chỉ]=@Addr, [Mật khẩu]=@Pwd " &
                "WHERE [Id]=@Id;"
            Using cmd As New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
                cmd.Parameters.AddWithValue("@Name", UnameTb.Text)
                cmd.Parameters.AddWithValue("@Phone", PhoneTb.Text)
                cmd.Parameters.AddWithValue("@Addr", AddressTb.Text)
                cmd.Parameters.AddWithValue("@Pwd", PasswordTb.Text)
                cmd.Parameters.AddWithValue("@Id", Key)
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Sửa thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            Con.Close()
            Populate()
            Reset()
        End Try
    End Sub

    Private Sub PictureBox8_Click(sender As Object, e As EventArgs) Handles PictureBox8.Click
        If Key = 0 Then
            MsgBox("chon tt nguoi can xoa")
        Else
            Con.Open()
            Dim query As String
            query = "Delete from UserTbl where Id=" & Key & ""
            Dim cmd As New Microsoft.Data.SqlClient.SqlCommand(query, Con)
            cmd.ExecuteNonQuery()
            MsgBox("xoa thanh cong")
            Con.Close()
            Populate()
            Reset()
        End If
    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click
        Reset()
    End Sub

    Private Sub PictureBox11_Click(sender As Object, e As EventArgs) Handles PictureBox11.Click
        Dim Obj = New Books()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox13_Click(sender As Object, e As EventArgs) Handles PictureBox13.Click
        Dim Obj = New Login()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click
        Application.Exit()
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub
End Class