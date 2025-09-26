<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Users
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Users))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        AddressTb = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        PhoneTb = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Panel2 = New Panel()
        PictureBox9 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox4 = New PictureBox()
        PictureBox10 = New PictureBox()
        Label13 = New Label()
        UserDGV = New DataGridView()
        Label7 = New Label()
        PasswordTb = New TextBox()
        UnameTb = New TextBox()
        PictureBox1 = New PictureBox()
        PictureBox12 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox7 = New PictureBox()
        PictureBox14 = New PictureBox()
        Panel1 = New Panel()
        PictureBox3 = New PictureBox()
        PictureBox13 = New PictureBox()
        PictureBox11 = New PictureBox()
        PictureBox6 = New PictureBox()
        Label8 = New Label()
        PictureBox2 = New PictureBox()
        Panel2.SuspendLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(UserDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' AddressTb
        ' 
        AddressTb.BackColor = SystemColors.WindowFrame
        AddressTb.BorderStyle = BorderStyle.None
        AddressTb.Font = New Font("Tahoma", 13.8F)
        AddressTb.ForeColor = Color.White
        AddressTb.Location = New Point(596, 183)
        AddressTb.Multiline = True
        AddressTb.Name = "AddressTb"
        AddressTb.Size = New Size(348, 98)
        AddressTb.TabIndex = 31
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Century Gothic", 13.8F)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(972, 140)
        Label5.Name = "Label5"
        Label5.Size = New Size(109, 27)
        Label5.TabIndex = 17
        Label5.Text = "Mật khẩu"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Century Gothic", 13.8F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(596, 140)
        Label4.Name = "Label4"
        Label4.Size = New Size(89, 27)
        Label4.TabIndex = 15
        Label4.Text = "Địa chỉ"
        ' 
        ' PhoneTb
        ' 
        PhoneTb.BackColor = SystemColors.WindowFrame
        PhoneTb.BorderStyle = BorderStyle.None
        PhoneTb.Font = New Font("Tahoma", 13.8F)
        PhoneTb.ForeColor = Color.White
        PhoneTb.Location = New Point(346, 183)
        PhoneTb.Name = "PhoneTb"
        PhoneTb.Size = New Size(216, 28)
        PhoneTb.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Century Gothic", 13.8F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(346, 140)
        Label3.Name = "Label3"
        Label3.Size = New Size(146, 27)
        Label3.TabIndex = 13
        Label3.Text = "Số điện thoại"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Century Gothic", 13.8F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(35, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 27)
        Label2.TabIndex = 11
        Label2.Text = "Họ và tên"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(466, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(249, 34)
        Label1.TabIndex = 2
        Label1.Text = "Quản Lý Thư Viện"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(29), CByte(37), CByte(40))
        Panel2.Controls.Add(PictureBox9)
        Panel2.Controls.Add(PictureBox8)
        Panel2.Controls.Add(PictureBox4)
        Panel2.Controls.Add(PictureBox10)
        Panel2.Controls.Add(AddressTb)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(UserDGV)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(PasswordTb)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(PhoneTb)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(UnameTb)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(PictureBox12)
        Panel2.Controls.Add(PictureBox5)
        Panel2.Controls.Add(PictureBox7)
        Panel2.Controls.Add(PictureBox14)
        Panel2.Location = New Point(313, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1200, 809)
        Panel2.TabIndex = 5
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(730, 300)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(121, 58)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 39
        PictureBox9.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(603, 300)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(121, 58)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 38
        PictureBox8.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(469, 300)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(121, 58)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 37
        PictureBox4.TabStop = False
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), Image)
        PictureBox10.Location = New Point(339, 300)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(121, 58)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 36
        PictureBox10.TabStop = False
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.White
        Label13.Location = New Point(1163, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(34, 34)
        Label13.TabIndex = 30
        Label13.Text = "X"
        ' 
        ' UserDGV
        ' 
        UserDGV.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        UserDGV.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        UserDGV.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        UserDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        UserDGV.BackgroundColor = Color.White
        UserDGV.BorderStyle = BorderStyle.None
        UserDGV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        UserDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Microsoft Sans Serif", 11F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        UserDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        UserDGV.ColumnHeadersHeight = 38
        UserDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle3.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.Black
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        UserDGV.DefaultCellStyle = DataGridViewCellStyle3
        UserDGV.GridColor = Color.MediumPurple
        UserDGV.Location = New Point(35, 422)
        UserDGV.MultiSelect = False
        UserDGV.Name = "UserDGV"
        UserDGV.ReadOnly = True
        UserDGV.RowHeadersVisible = False
        UserDGV.RowHeadersWidth = 51
        UserDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        UserDGV.Size = New Size(1136, 372)
        UserDGV.TabIndex = 29
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(428, 373)
        Label7.Name = "Label7"
        Label7.Size = New Size(322, 34)
        Label7.TabIndex = 25
        Label7.Text = "Danh sách người dùng"
        ' 
        ' PasswordTb
        ' 
        PasswordTb.BackColor = SystemColors.WindowFrame
        PasswordTb.BorderStyle = BorderStyle.None
        PasswordTb.Font = New Font("Tahoma", 13.8F)
        PasswordTb.ForeColor = Color.White
        PasswordTb.Location = New Point(976, 183)
        PasswordTb.Name = "PasswordTb"
        PasswordTb.Size = New Size(199, 28)
        PasswordTb.TabIndex = 18
        ' 
        ' UnameTb
        ' 
        UnameTb.BackColor = SystemColors.WindowFrame
        UnameTb.BorderStyle = BorderStyle.None
        UnameTb.Font = New Font("Tahoma", 13.8F)
        UnameTb.ForeColor = Color.White
        UnameTb.Location = New Point(35, 182)
        UnameTb.Name = "UnameTb"
        UnameTb.Size = New Size(280, 28)
        UnameTb.TabIndex = 12
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(547, 52)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(96, 52)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' PictureBox12
        ' 
        PictureBox12.Image = CType(resources.GetObject("PictureBox12.Image"), Image)
        PictureBox12.Location = New Point(29, 176)
        PictureBox12.Name = "PictureBox12"
        PictureBox12.Size = New Size(292, 42)
        PictureBox12.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox12.TabIndex = 66
        PictureBox12.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(339, 176)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(234, 42)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 67
        PictureBox5.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(591, 170)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(357, 124)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 68
        PictureBox7.TabStop = False
        ' 
        ' PictureBox14
        ' 
        PictureBox14.Image = CType(resources.GetObject("PictureBox14.Image"), Image)
        PictureBox14.Location = New Point(970, 176)
        PictureBox14.Name = "PictureBox14"
        PictureBox14.Size = New Size(211, 42)
        PictureBox14.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox14.TabIndex = 69
        PictureBox14.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(33), CByte(33), CByte(33))
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox13)
        Panel1.Controls.Add(PictureBox11)
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Location = New Point(11, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(310, 809)
        Panel1.TabIndex = 4
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.Picture34
        PictureBox3.Location = New Point(16, 265)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(273, 58)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 40
        PictureBox3.TabStop = False
        ' 
        ' PictureBox13
        ' 
        PictureBox13.Image = CType(resources.GetObject("PictureBox13.Image"), Image)
        PictureBox13.Location = New Point(21, 720)
        PictureBox13.Name = "PictureBox13"
        PictureBox13.Size = New Size(270, 74)
        PictureBox13.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox13.TabIndex = 74
        PictureBox13.TabStop = False
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = My.Resources.Resources.Picture1
        PictureBox11.Location = New Point(16, 180)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(273, 58)
        PictureBox11.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox11.TabIndex = 40
        PictureBox11.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(16, 349)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(273, 58)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 73
        PictureBox6.TabStop = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(80, 25)
        Label8.Name = "Label8"
        Label8.Size = New Size(126, 34)
        Label8.TabIndex = 12
        Label8.Text = "Thư viện"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.home
        PictureBox2.Location = New Point(3, 15)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(82, 53)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 11
        PictureBox2.TabStop = False
        ' 
        ' Users
        ' 
        AutoScaleDimensions = New SizeF(9F, 18F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(1532, 833)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "Users"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Users"
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(UserDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents AddressTb As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PhoneTb As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents UserDGV As DataGridView
    Friend WithEvents Label7 As Label
    Friend WithEvents PasswordTb As TextBox
    Friend WithEvents UnameTb As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox13 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox12 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox14 As PictureBox
End Class
