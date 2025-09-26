Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports Microsoft.Data.SqlClient
Imports Microsoft.Identity.Client.Cache
Imports Microsoft.VisualBasic.Devices
Imports System.Drawing.Drawing2D
Imports System.Reflection

Public Class Borrow
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")

    Private runningId As Integer = 0
    Dim key = 0, Stock = 0, i = 0, GrdTotal = 0
    Public Property UserName As String

    Private Overloads Sub Update()
        Dim borrowQty As Integer
        If Not Integer.TryParse(QtyTb.Text, borrowQty) OrElse borrowQty <= 0 Then
            MessageBox.Show("Số lượng không hợp lệ.") : Return
        End If
        Dim newQty As Integer = Stock - borrowQty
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
    Private Sub PictureBox8_Click(sender As Object, e As EventArgs) Handles PictureBox8.Click
        If String.IsNullOrWhiteSpace(BNameTb.Text) Then
            MessageBox.Show("Nhập Tên sách.") : Return
        End If
        Dim qty As Integer
        If Not Integer.TryParse(QtyTb.Text, qty) OrElse qty <= 0 Then
            MessageBox.Show("Số lượng không hợp lệ.") : Return
        End If
        If String.IsNullOrWhiteSpace(ClientNameTb.Text) Then
            MessageBox.Show("Nhập Tên khách hàng.") : Return
        End If

        Dim idx = BorrowDGV.Rows.Add()
        BorrowDGV.Rows(idx).Cells("ColID").Value = runningId + 1
        BorrowDGV.Rows(idx).Cells("Column1").Value = ClientNameTb.Text.Trim()
        BorrowDGV.Rows(idx).Cells("colBook").Value = BNameTb.Text.Trim()
        BorrowDGV.Rows(idx).Cells("colQty").Value = qty
        Update()
    End Sub

    Private Sub PictureBox9_Click(sender As Object, e As EventArgs) Handles PictureBox9.Click
        BNameTb.Clear()
        QtyTb.Clear()
        ClientNameTb.Clear()
        BNameTb.Focus()
    End Sub
    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click
        Application.Exit()
    End Sub

    Private Sub BooksDGV_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles BooksDGV.CellContentClick
        Dim row As DataGridViewRow = BooksDGV.Rows(e.RowIndex)
        BNameTb.Text = row.Cells(1).Value.ToString
        Stock = Convert.ToInt32(row.Cells(4).Value.ToString)
        If BNameTb.Text = "" Then
            key = 0
        Else
            key = Convert.ToInt32(row.Cells(0).Value.ToString)
        End If
    End Sub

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

    Private Sub Borrow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Populate()
        UnameLbl.Text = UserName
        SetupGrids()
    End Sub
    Private Sub SetupGrids()
        BeautifyGrid(BooksDGV, centerHeader:=True)
        BeautifyGrid(BorrowDGV, centerHeader:=True)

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
        Dim g = BorrowDGV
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

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        Dim Obj = New Login()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox11_Click(sender As Object, e As EventArgs) Handles PictureBox11.Click
        Dim Obj = New Bills
        Obj.Show()
        Hide()
    End Sub
End Class
