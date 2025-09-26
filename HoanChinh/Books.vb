Imports System.Data.SqlClient
Imports System.Reflection
Imports Microsoft.Data.SqlClient
Imports Microsoft.Identity.Client.Cache
Imports Windows.Win32.System
Public Class Books
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")
    Private Sub Populate()
        Con.Open()
        Dim query As String = "SELECT * FROM BookTbl"
        Dim adapter As New Microsoft.Data.SqlClient.SqlDataAdapter(query, Con)
        Dim builder As New Microsoft.Data.SqlClient.SqlCommandBuilder(adapter)
        Dim ds As New DataSet()
        adapter.Fill(ds)
        BooksDGV.DataSource = ds.Tables(0)
        Con.Close()
    End Sub
    Private Sub Filter()
        Con.Open()
        Dim query As String = "SELECT * FROM BookTbl where [Thể loại] = '" & FilterCb.SelectedItem.ToString() & " '"
        Dim adapter As New Microsoft.Data.SqlClient.SqlDataAdapter(query, Con)
        Dim builder As New Microsoft.Data.SqlClient.SqlCommandBuilder(adapter)
        Dim ds As New DataSet()
        adapter.Fill(ds)
        BooksDGV.DataSource = ds.Tables(0)
        Con.Close()
    End Sub
    Private Sub Reset()
        BookNameTb.Text = ""
        QtyTb.Text = ""
        PriceTb.Text = ""
        AuthorTb.Text = ""
        CatCb.SelectedIndex = -1
        Key = 0
    End Sub
    Dim key = 0
    Private Sub BooksDGV_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles BooksDGV.CellMouseClick
        Dim row As DataGridViewRow = BooksDGV.Rows(e.RowIndex)
        BookNameTb.Text = row.Cells(1).Value.ToString
        AuthorTb.Text = row.Cells(2).Value.ToString
        CatCb.Text = row.Cells(3).Value.ToString
        QtyTb.Text = row.Cells(4).Value.ToString
        PriceTb.Text = row.Cells(5).Value.ToString
        If BookNameTb.Text = "" Then
            key = 0
        Else
            key = Convert.ToInt32(row.Cells(0).Value.ToString)
        End If
    End Sub

    Private Sub Books_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Populate()
        TweakBooksGrid()
        SetupGrids()
    End Sub

    Private Sub SetupGrids()
        BeautifyGrid(BooksDGV, centerHeader:=True)
    End Sub
    Private Sub TweakBooksGrid()
        Dim g = BooksDGV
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
        Dim accent As Color = Color.FromArgb(19, 102, 102)      ' xanh điểm nhấn
        Dim bg As Color = Color.FromArgb(23, 30, 34)            ' nền ngoài
        Dim cellBg As Color = Color.FromArgb(25, 32, 37)        ' nền ô
        Dim altRow As Color = Color.FromArgb(28, 36, 42)        ' hàng so le
        Dim headerBg As Color = Color.FromArgb(33, 41, 48)      ' header
        Dim headerText As Color = Color.FromArgb(230, 236, 244) ' chữ header
        Dim fore As Color = Color.FromArgb(215, 221, 228)       ' chữ ô
        Dim gridCol As Color = Color.FromArgb(55, 63, 70)       ' đường kẻ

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
    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click
        Application.Exit()
    End Sub

    Private Sub EditBtn_Click(sender As Object, e As EventArgs)
        If key = 0 Then
            MessageBox.Show("Hãy chọn sách cần sửa trong bảng.")
            Return
        End If
        If BookNameTb.Text = "" Or AuthorTb.Text = "" Or CatCb.Text = "" Or QtyTb.Text = "" Or PriceTb.Text = "" Then
            MessageBox.Show("Thiếu thông tin")
            Return
        End If

        ' validate số
        Dim qty As Integer, price As Integer
        If Not Integer.TryParse(QtyTb.Text, qty) OrElse qty < 0 Then
            MessageBox.Show("Số lượng không hợp lệ.") : Return
        End If
        If Not Integer.TryParse(PriceTb.Text, price) OrElse price < 0 Then
            MessageBox.Show("Giá không hợp lệ.") : Return
        End If

        Try
            Con.Open()

            Dim sql =
            "UPDATE [BookTbl] " &
            "SET [Tiêu đề]=@Title, [Tác giả]=@Author, [Thể loại]=@Cate, [Số lượng]=@Qty, [Giá]=@Price " &
            "WHERE [BId]=@Id;"

            Using cmd As New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
                cmd.CommandType = CommandType.Text
                cmd.Parameters.Add("@Title", SqlDbType.VarChar, 50).Value = BookNameTb.Text
                cmd.Parameters.Add("@Author", SqlDbType.VarChar, 50).Value = AuthorTb.Text
                cmd.Parameters.Add("@Cate", SqlDbType.VarChar, 50).Value = CatCb.Text
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = qty
                cmd.Parameters.Add("@Price", SqlDbType.Int).Value = price
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = key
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

    Private Sub ComboBox2_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles FilterCb.SelectionChangeCommitted
        Filter()
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs)
        Dim Obj = New Login
        Obj.Show
        Hide
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim Obj = New Users()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Dim Obj = New Dashboard()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If BookNameTb.Text = "" Or AuthorTb.Text = "" Or QtyTb.Text = "" Or PriceTb.Text = "" Or CatCb.SelectedIndex = -1 Then
            MsgBox("thieu thong tin")
        Else
            Con.Open()
            Dim query As String
            query = "insert into BookTbl values ('" & BookNameTb.Text & "' ,'" & AuthorTb.Text & "' ,'" & CatCb.SelectedItem.ToString & "' ," & QtyTb.Text & "," & PriceTb.Text & ")"
            Dim cmd As New Microsoft.Data.SqlClient.SqlCommand(query, Con)
            cmd.ExecuteNonQuery()
            MsgBox("luu thanh cong")
            Con.Close()
            Populate()
            Reset()
        End If
    End Sub

    Private Sub PictureBox7_Click(sender As Object, e As EventArgs) Handles PictureBox7.Click
        If key = 0 Then
            MessageBox.Show("Hãy chọn sách cần sửa trong bảng.")
            Return
        End If
        If BookNameTb.Text = "" Or AuthorTb.Text = "" Or CatCb.Text = "" Or QtyTb.Text = "" Or PriceTb.Text = "" Then
            MessageBox.Show("Thiếu thông tin")
            Return
        End If

        ' validate số
        Dim qty As Integer, price As Integer
        If Not Integer.TryParse(QtyTb.Text, qty) OrElse qty < 0 Then
            MessageBox.Show("Số lượng không hợp lệ.") : Return
        End If
        If Not Integer.TryParse(PriceTb.Text, price) OrElse price < 0 Then
            MessageBox.Show("Giá không hợp lệ.") : Return
        End If

        Try
            Con.Open()

            Dim sql As String =
            "UPDATE [BookTbl] " &
            "SET [Tiêu đề]=@Title, [Tác giả]=@Author, [Thể loại]=@Cate, [Số lượng]=@Qty, [Giá]=@Price " &
            "WHERE [BId]=@Id;"

            Using cmd As New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
                cmd.CommandType = CommandType.Text
                cmd.Parameters.Add("@Title", SqlDbType.VarChar, 50).Value = BookNameTb.Text
                cmd.Parameters.Add("@Author", SqlDbType.VarChar, 50).Value = AuthorTb.Text
                cmd.Parameters.Add("@Cate", SqlDbType.VarChar, 50).Value = CatCb.Text
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = qty
                cmd.Parameters.Add("@Price", SqlDbType.Int).Value = price
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = key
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
        If key = 0 Then
            MsgBox("chon tt sach can xoa")
        Else
            Con.Open()
            Dim query As String
            query = "Delete from BookTbl where BId=" & key & ""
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

    Private Sub PictureBox10_Click(sender As Object, e As EventArgs) Handles PictureBox10.Click
        Populate()
    End Sub
End Class