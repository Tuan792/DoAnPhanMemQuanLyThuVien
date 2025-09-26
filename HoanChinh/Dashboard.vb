Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient
Public Class Dashboard
    Dim Con As New Microsoft.Data.SqlClient.SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Lapto\Documents\QuanLyThuVien.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True")
    Private Sub CountBooks()
        Dim BookNum As Integer
        Con.Open()
        Dim sql = "select COUNT(*) from BookTbl"
        Dim cmd As Microsoft.Data.SqlClient.SqlCommand
        cmd = New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
        BookNum = cmd.ExecuteScalar
        BookLbl.Text = BookNum
        Con.Close()
    End Sub
    Private Sub CountUsers()
        Dim UsersNum As Integer
        Con.Open()
        Dim sql = "select COUNT(*) from UserTbl"
        Dim cmd As Microsoft.Data.SqlClient.SqlCommand
        cmd = New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
        UsersNum = cmd.ExecuteScalar
        UsersLbl.Text = UsersNum
        Con.Close()
    End Sub
    Private Sub SumAmount()
        Dim Amount As Integer
        Con.Open()
        Dim sql = "select Sum([Số lượng]) from BillTbl"
        Dim cmd As Microsoft.Data.SqlClient.SqlCommand
        cmd = New Microsoft.Data.SqlClient.SqlCommand(sql, Con)
        Amount = cmd.ExecuteScalar
        AmountLbl.Text = Convert.ToString(Amount)
        Con.Close()
    End Sub
    Private Sub Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CountBooks()
        CountUsers()
        SumAmount()
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click
        Application.Exit()
    End Sub

    Private Sub PictureBox13_Click(sender As Object, e As EventArgs) Handles PictureBox13.Click
        Dim Obj = New Login()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox11_Click(sender As Object, e As EventArgs) Handles PictureBox11.Click
        Dim Obj = New Books()
        Obj.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim Obj = New Users()
        Obj.Show()
        Me.Hide()
    End Sub
End Class