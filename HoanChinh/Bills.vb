Imports System.Data.SqlClient
Imports System.Reflection
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient
Imports Microsoft.Identity.Client.Cache
Imports Microsoft.VisualBasic.ApplicationServices

Public Class Bills
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")
    Public Property UserName As String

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

    Private Sub Bills_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Populate()
        UnameLbl.Text = UserName
        SetupGrids()
    End Sub

    Private Sub SetupGrids()
        BeautifyGrid(BooksDGV, centerHeader:=True)
        BeautifyGrid(BillDGV, centerHeader:=True)

        ' --- Tinh chỉnh cột cho từng grid (an toàn theo tên/header) ---
        TweakBooksGrid()
        TweakBorrowGrid()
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

    '----- Tinh chỉnh cột theo dữ liệu thực tế -----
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

    Private Sub TweakBorrowGrid()
        Dim g = BillDGV
        If g Is Nothing OrElse g.Columns.Count = 0 Then Return

        For Each c As DataGridViewColumn In g.Columns
            c.MinimumWidth = 60
        Next

        ' Căn giữa ID & Số lượng, ưu tiên rộng cho tên khách & sách
        Try
            If g.Columns.Contains("ColID") Then
                g.Columns("ColID").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                g.Columns("ColID").FillWeight = 70
            End If
            If g.Columns.Contains("colQty") Then
                g.Columns("colQty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                g.Columns("colQty").FillWeight = 80
            End If
            If g.Columns.Contains("Column1") Then
                g.Columns("Column1").FillWeight = 140 ' Khách hàng
            End If
            If g.Columns.Contains("colBook") Then
                g.Columns("colBook").FillWeight = 160 ' Sách
            End If
        Catch
        End Try
    End Sub
    Dim key = 0, Stock = 0, i = 0, GrdTotal = 0

    Private Overloads Sub Update()
        Dim buyQty As Integer
        If Not Integer.TryParse(QtyTb.Text, buyQty) OrElse buyQty <= 0 Then
            MessageBox.Show("Số lượng không hợp lệ.") : Return
        End If

        Dim newQty As Integer = Stock - buyQty
        If newQty < 0 Then
            MessageBox.Show("Không đủ hàng trong kho.") : Return
        End If

        Try
            Con.Open()
            Dim sql As String = "UPDATE [BookTbl] SET [Số lượng]=@NewQty WHERE [BId]=@Id;"
            Using cmd As New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
                cmd.Parameters.Add("@NewQty", SqlDbType.Int).Value = newQty
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = key
                cmd.ExecuteNonQuery()
            End Using
            MessageBox.Show("Cập nhật tồn kho thành công")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            Con.Close()
            Populate()
        End Try
    End Sub

    Private Sub BooksDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles BooksDGV.CellContentClick
        Dim row As DataGridViewRow = BooksDGV.Rows(e.RowIndex)
        BNameTb.Text = row.Cells(1).Value.ToString
        PriceTb.Text = row.Cells(5).Value.ToString
        Stock = Convert.ToInt32(row.Cells(4).Value.ToString)
        If BNameTb.Text = "" Then
            key = 0
        Else
            key = Convert.ToInt32(row.Cells(0).Value.ToString)
        End If
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click
        Application.Exit()
    End Sub

    Private Sub Reset()
        key = 0
        QtyTb.Text = ""
        PriceTb.Text = ""
        ClientNameTb.Text = ""
        BNameTb.Text = ""
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        e.Graphics.DrawString("BookShop", New Font("Century Gothic", 25), Brushes.MidnightBlue, 350, 40)
        e.Graphics.DrawString("=====Your Bill=====", New Font("Century Gothic", 16), Brushes.MidnightBlue, 300, 70)
        Dim bm As New Bitmap(Me.BillDGV.Width, Me.BillDGV.Height)
        BillDGV.DrawToBitmap(bm, New Rectangle(0, 0, Me.BillDGV.Width, Me.BillDGV.Height))
        e.Graphics.DrawImage(bm, 60, 120)
        e.Graphics.DrawString("Total Amount Rs " + GrdTotal.ToString, New Font("Century Gothic", 15), Brushes.MidnightBlue, 280, 500)
        e.Graphics.DrawString("==========Thanks For Buying In Our Shop==========", New Font("Century Gothic", 15), Brushes.Crimson, 150, 580)
    End Sub
    Private Sub addbill()
        Try
            Con.Open()
            Dim query As String
            query = "insert into BillTbl values('" & UnameLbl.Text & "','" & ClientNameTb.Text & " '," & GrdTotal & ") "
            Dim cmd As Microsoft.Data.SqlClient.SqlCommand
            cmd = New Microsoft.Data.SqlClient.SqlCommand(query, Con)
            cmd.ExecuteNonQuery()
            Con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        PrintPreviewDialog1.Show()
        addbill()
    End Sub

    Private Sub PictureBox8_Click(sender As Object, e As EventArgs)
        Reset()
    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs)
        If PriceTb.Text = "" Or QtyTb.Text = "" Then
            MsgBox("Enter The Quantity")
        ElseIf BNameTb.Text = "" Then
            MsgBox("Select The Book")
        ElseIf Convert.ToInt32(QtyTb.Text) > Stock Then
            MsgBox("Not Enough Stock")
        Else
            Dim rnum = BillDGV.Rows.Add
            i = i + 1
            Dim total = Convert.ToInt32(QtyTb.Text) * Convert.ToInt32(PriceTb.Text)
            BillDGV.Rows.Item(rnum).Cells("Column1").Value = i
            BillDGV.Rows.Item(rnum).Cells("Column2").Value = BNameTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column3").Value = PriceTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column4").Value = QtyTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column5").Value = total
            GrdTotal = GrdTotal + total
            Dim tot As String
            tot = "HD" + Convert.ToString(GrdTotal)
            TotalLbl.Text = tot
            Update()
        End If
    End Sub

    Private Sub PictureBox10_Click(sender As Object, e As EventArgs) Handles PictureBox10.Click
        Dim Obj = New Borrow
        Obj.Show()
        Hide()
    End Sub

    Private Sub PictureBox13_Click(sender As Object, e As EventArgs) Handles PictureBox13.Click
        Dim Obj = New Login()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox8_Click_1(sender As Object, e As EventArgs) Handles PictureBox8.Click
        If PriceTb.Text = "" Or QtyTb.Text = "" Then
            MsgBox("Enter The Quantity")
        ElseIf BNameTb.Text = "" Then
            MsgBox("Select The Book")
        ElseIf Convert.ToInt32(QtyTb.Text) > Stock Then
            MsgBox("Not Enough Stock")
        Else
            Dim rnum As Integer = BillDGV.Rows.Add()
            i = i + 1
            Dim total = Convert.ToInt32(QtyTb.Text) * Convert.ToInt32(PriceTb.Text)
            BillDGV.Rows.Item(rnum).Cells("Column1").Value = i
            BillDGV.Rows.Item(rnum).Cells("Column2").Value = BNameTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column3").Value = PriceTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column4").Value = QtyTb.Text
            BillDGV.Rows.Item(rnum).Cells("Column5").Value = total
            GrdTotal = GrdTotal + total
            Dim tot As String
            tot = "Rs" + Convert.ToString(GrdTotal)
            TotalLbl.Text = tot
            Update()
        End If
    End Sub

    Private Sub PictureBox9_Click_1(sender As Object, e As EventArgs) Handles PictureBox9.Click
        Reset()
    End Sub
End Class
