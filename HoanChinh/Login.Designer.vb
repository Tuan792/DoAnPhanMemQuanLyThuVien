<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Panel1 = New Panel()
        PictureBox6 = New PictureBox()
        PasswordTb = New TextBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        UnameTb = New TextBox()
        Label1 = New Label()
        PictureBox5 = New PictureBox()
        PictureBox4 = New PictureBox()
        Panel1.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(29), CByte(37), CByte(40))
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(PasswordTb)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(UnameTb)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(PictureBox5)
        Panel1.Controls.Add(PictureBox4)
        Panel1.ForeColor = Color.White
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(674, 386)
        Panel1.TabIndex = 1
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = My.Resources.Resources.Picture271
        PictureBox6.Location = New Point(267, 282)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(129, 56)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 65
        PictureBox6.TabStop = False
        ' 
        ' PasswordTb
        ' 
        PasswordTb.BackColor = SystemColors.WindowFrame
        PasswordTb.BorderStyle = BorderStyle.None
        PasswordTb.Font = New Font("Tahoma", 13.8F)
        PasswordTb.ForeColor = Color.White
        PasswordTb.Location = New Point(273, 219)
        PasswordTb.Name = "PasswordTb"
        PasswordTb.Size = New Size(251, 28)
        PasswordTb.TabIndex = 3
        PasswordTb.UseSystemPasswordChar = True
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(561, 230)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(43, 26)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 11
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(561, 166)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(43, 26)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 10
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(287, 81)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(86, 62)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 9
        PictureBox1.TabStop = False
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Gothic", 13.8F, FontStyle.Bold Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.White
        Label5.Location = New Point(287, 345)
        Label5.Name = "Label5"
        Label5.Size = New Size(86, 27)
        Label5.TabIndex = 8
        Label5.Text = "Admin"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(638, 2)
        Label4.Name = "Label4"
        Label4.Size = New Size(34, 34)
        Label4.TabIndex = 7
        Label4.Text = "X"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(94, 230)
        Label3.Name = "Label3"
        Label3.Size = New Size(94, 24)
        Label3.TabIndex = 5
        Label3.Text = "Mật Khẩu"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.White
        Label2.Location = New Point(94, 166)
        Label2.Name = "Label2"
        Label2.Size = New Size(144, 24)
        Label2.TabIndex = 4
        Label2.Text = "Tên đăng nhập"
        ' 
        ' UnameTb
        ' 
        UnameTb.BackColor = SystemColors.WindowFrame
        UnameTb.BorderStyle = BorderStyle.None
        UnameTb.Font = New Font("Tahoma", 13.8F)
        UnameTb.ForeColor = Color.White
        UnameTb.Location = New Point(273, 157)
        UnameTb.Name = "UnameTb"
        UnameTb.Size = New Size(252, 28)
        UnameTb.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(204, 17)
        Label1.Name = "Label1"
        Label1.Size = New Size(263, 34)
        Label1.TabIndex = 1
        Label1.Text = "Quản Lý Thư Viện"
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(266, 152)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(289, 41)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 63
        PictureBox5.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(267, 213)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(288, 41)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 64
        PictureBox4.TabStop = False
        ' 
        ' Login
        ' 
        AutoScaleDimensions = New SizeF(14F, 27F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(698, 410)
        Controls.Add(Panel1)
        Font = New Font("Century Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(5, 4, 5, 4)
        Name = "Login"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Login"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PasswordTb As TextBox
    Friend WithEvents UnameTb As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
End Class
