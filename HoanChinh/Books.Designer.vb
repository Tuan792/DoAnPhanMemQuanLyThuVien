<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Books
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Books))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label13 = New Label()
        FilterCb = New ComboBox()
        Label7 = New Label()
        PriceTb = New TextBox()
        Label6 = New Label()
        QtyTb = New TextBox()
        Label5 = New Label()
        CatCb = New ComboBox()
        Label4 = New Label()
        AuthorTb = New TextBox()
        Label3 = New Label()
        BookNameTb = New TextBox()
        Label2 = New Label()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label8 = New Label()
        PictureBox2 = New PictureBox()
        Panel2 = New Panel()
        PictureBox10 = New PictureBox()
        PictureBox9 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox7 = New PictureBox()
        PictureBox4 = New PictureBox()
        BooksDGV = New DataGridView()
        PictureBox11 = New PictureBox()
        PictureBox12 = New PictureBox()
        PictureBox15 = New PictureBox()
        PictureBox16 = New PictureBox()
        Panel1 = New Panel()
        PictureBox6 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox13 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        ' FilterCb
        ' 
        FilterCb.BackColor = SystemColors.WindowFrame
        FilterCb.Font = New Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        FilterCb.ForeColor = Color.White
        FilterCb.FormattingEnabled = True
        FilterCb.Items.AddRange(New Object() {"Toán học", "Lập trình", "Tiểu thuyết", "Vật lý", "Thơ", "Ngôn ngữ"})
        FilterCb.Location = New Point(473, 376)
        FilterCb.Name = "FilterCb"
        FilterCb.Size = New Size(210, 32)
        FilterCb.TabIndex = 27
        FilterCb.Text = "Lọc theo thể loại"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(496, 323)
        Label7.Name = "Label7"
        Label7.Size = New Size(161, 34)
        Label7.TabIndex = 25
        Label7.Text = "Danh sách"
        ' 
        ' PriceTb
        ' 
        PriceTb.BackColor = SystemColors.WindowFrame
        PriceTb.BorderStyle = BorderStyle.None
        PriceTb.Font = New Font("Tahoma", 13.8F)
        PriceTb.ForeColor = Color.White
        PriceTb.Location = New Point(1020, 184)
        PriceTb.Name = "PriceTb"
        PriceTb.Size = New Size(117, 28)
        PriceTb.TabIndex = 20
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Tahoma", 16.2F)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(1020, 140)
        Label6.Name = "Label6"
        Label6.Size = New Size(55, 34)
        Label6.TabIndex = 19
        Label6.Text = "Giá"
        ' 
        ' QtyTb
        ' 
        QtyTb.BackColor = SystemColors.WindowFrame
        QtyTb.BorderStyle = BorderStyle.None
        QtyTb.Font = New Font("Tahoma", 13.8F)
        QtyTb.ForeColor = Color.White
        QtyTb.Location = New Point(853, 184)
        QtyTb.Name = "QtyTb"
        QtyTb.Size = New Size(133, 28)
        QtyTb.TabIndex = 18
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Tahoma", 16.2F)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(853, 140)
        Label5.Name = "Label5"
        Label5.Size = New Size(125, 34)
        Label5.TabIndex = 17
        Label5.Text = "Số lượng"
        ' 
        ' CatCb
        ' 
        CatCb.BackColor = SystemColors.WindowFrame
        CatCb.Font = New Font("Tahoma", 13.8F)
        CatCb.ForeColor = Color.White
        CatCb.FormattingEnabled = True
        CatCb.Items.AddRange(New Object() {"Toán học", "Lập trình", "Tiểu thuyết", "Vật lý", "Thơ", "Ngôn ngữ"})
        CatCb.Location = New Point(612, 178)
        CatCb.Name = "CatCb"
        CatCb.Size = New Size(210, 36)
        CatCb.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Tahoma", 16.2F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(612, 137)
        Label4.Name = "Label4"
        Label4.Size = New Size(113, 34)
        Label4.TabIndex = 15
        Label4.Text = "Thể loại"
        ' 
        ' AuthorTb
        ' 
        AuthorTb.BackColor = SystemColors.WindowFrame
        AuthorTb.BorderStyle = BorderStyle.None
        AuthorTb.Font = New Font("Tahoma", 13.8F)
        AuthorTb.ForeColor = Color.White
        AuthorTb.Location = New Point(362, 179)
        AuthorTb.Name = "AuthorTb"
        AuthorTb.Size = New Size(216, 28)
        AuthorTb.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 16.2F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(361, 140)
        Label3.Name = "Label3"
        Label3.Size = New Size(104, 34)
        Label3.TabIndex = 13
        Label3.Text = "Tác giả"
        ' 
        ' BookNameTb
        ' 
        BookNameTb.BackColor = SystemColors.WindowFrame
        BookNameTb.BorderStyle = BorderStyle.None
        BookNameTb.Font = New Font("Tahoma", 13.8F)
        BookNameTb.ForeColor = Color.White
        BookNameTb.Location = New Point(63, 180)
        BookNameTb.Name = "BookNameTb"
        BookNameTb.Size = New Size(251, 28)
        BookNameTb.TabIndex = 12
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 16.2F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(63, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(128, 34)
        Label2.TabIndex = 11
        Label2.Text = "Tên sách"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(531, 52)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(96, 52)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(450, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(263, 34)
        Label1.TabIndex = 2
        Label1.Text = "Quản Lý Thư Viện"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(89, 25)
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(29), CByte(37), CByte(40))
        Panel2.Controls.Add(PictureBox10)
        Panel2.Controls.Add(PictureBox9)
        Panel2.Controls.Add(PictureBox8)
        Panel2.Controls.Add(PictureBox7)
        Panel2.Controls.Add(PictureBox4)
        Panel2.Controls.Add(BooksDGV)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(FilterCb)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(PriceTb)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(QtyTb)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(CatCb)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(AuthorTb)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(BookNameTb)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(PictureBox11)
        Panel2.Controls.Add(PictureBox12)
        Panel2.Controls.Add(PictureBox15)
        Panel2.Controls.Add(PictureBox16)
        Panel2.Location = New Point(319, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1200, 809)
        Panel2.TabIndex = 3
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = My.Resources.Resources.Picture42
        PictureBox10.Location = New Point(687, 372)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(135, 40)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 36
        PictureBox10.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(720, 249)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(121, 58)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 35
        PictureBox9.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = CType(resources.GetObject("PictureBox8.Image"), Image)
        PictureBox8.Location = New Point(593, 249)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(121, 58)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 34
        PictureBox8.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(459, 249)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(121, 58)
        PictureBox7.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox7.TabIndex = 33
        PictureBox7.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(329, 249)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(121, 58)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 32
        PictureBox4.TabStop = False
        ' 
        ' BooksDGV
        ' 
        BooksDGV.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BooksDGV.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        BooksDGV.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BooksDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        BooksDGV.BackgroundColor = Color.White
        BooksDGV.BorderStyle = BorderStyle.None
        BooksDGV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        BooksDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Microsoft Sans Serif", 11F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        BooksDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        BooksDGV.ColumnHeadersHeight = 38
        BooksDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle3.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.Black
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        BooksDGV.DefaultCellStyle = DataGridViewCellStyle3
        BooksDGV.GridColor = Color.MediumPurple
        BooksDGV.Location = New Point(35, 424)
        BooksDGV.MultiSelect = False
        BooksDGV.Name = "BooksDGV"
        BooksDGV.ReadOnly = True
        BooksDGV.RowHeadersVisible = False
        BooksDGV.RowHeadersWidth = 51
        BooksDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        BooksDGV.Size = New Size(1144, 372)
        BooksDGV.TabIndex = 31
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = CType(resources.GetObject("PictureBox11.Image"), Image)
        PictureBox11.Location = New Point(60, 180)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(260, 35)
        PictureBox11.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox11.TabIndex = 63
        PictureBox11.TabStop = False
        ' 
        ' PictureBox12
        ' 
        PictureBox12.Image = CType(resources.GetObject("PictureBox12.Image"), Image)
        PictureBox12.Location = New Point(357, 178)
        PictureBox12.Name = "PictureBox12"
        PictureBox12.Size = New Size(227, 35)
        PictureBox12.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox12.TabIndex = 64
        PictureBox12.TabStop = False
        ' 
        ' PictureBox15
        ' 
        PictureBox15.Image = CType(resources.GetObject("PictureBox15.Image"), Image)
        PictureBox15.Location = New Point(850, 181)
        PictureBox15.Name = "PictureBox15"
        PictureBox15.Size = New Size(143, 35)
        PictureBox15.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox15.TabIndex = 66
        PictureBox15.TabStop = False
        ' 
        ' PictureBox16
        ' 
        PictureBox16.Image = CType(resources.GetObject("PictureBox16.Image"), Image)
        PictureBox16.Location = New Point(1018, 180)
        PictureBox16.Name = "PictureBox16"
        PictureBox16.Size = New Size(124, 35)
        PictureBox16.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox16.TabIndex = 67
        PictureBox16.TabStop = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(33), CByte(33), CByte(33))
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Controls.Add(PictureBox5)
        Panel1.Controls.Add(PictureBox13)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Location = New Point(13, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(310, 809)
        Panel1.TabIndex = 2
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(16, 349)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(273, 58)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 72
        PictureBox6.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(16, 263)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(273, 58)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 71
        PictureBox3.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(16, 176)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(273, 58)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 32
        PictureBox5.TabStop = False
        ' 
        ' PictureBox13
        ' 
        PictureBox13.Image = CType(resources.GetObject("PictureBox13.Image"), Image)
        PictureBox13.Location = New Point(19, 720)
        PictureBox13.Name = "PictureBox13"
        PictureBox13.Size = New Size(270, 76)
        PictureBox13.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox13.TabIndex = 70
        PictureBox13.TabStop = False
        ' 
        ' Books
        ' 
        AutoScaleDimensions = New SizeF(9F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(1532, 833)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "Books"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Books"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox12, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label13 As Label
    Friend WithEvents FilterCb As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents PriceTb As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents QtyTb As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents CatCb As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents AuthorTb As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents BookNameTb As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BooksDGV As DataGridView
    Friend WithEvents PictureBox13 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox12 As PictureBox
    Friend WithEvents PictureBox15 As PictureBox
    Friend WithEvents PictureBox16 As PictureBox
End Class
