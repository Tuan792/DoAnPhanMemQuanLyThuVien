<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Bills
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Bills))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label4 = New Label()
        TotalLbl = New Label()
        Label7 = New Label()
        PriceTb = New TextBox()
        Label6 = New Label()
        Panel1 = New Panel()
        PictureBox10 = New PictureBox()
        PictureBox13 = New PictureBox()
        PictureBox11 = New PictureBox()
        Label8 = New Label()
        PictureBox2 = New PictureBox()
        QtyTb = New TextBox()
        Label5 = New Label()
        ClientNameTb = New TextBox()
        BNameTb = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        Label13 = New Label()
        Panel2 = New Panel()
        PictureBox9 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox16 = New PictureBox()
        PictureBox15 = New PictureBox()
        PictureBox14 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox6 = New PictureBox()
        UnameLbl = New Label()
        PictureBox3 = New PictureBox()
        BillDGV = New DataGridView()
        Column1 = New DataGridViewTextBoxColumn()
        Column2 = New DataGridViewTextBoxColumn()
        Column3 = New DataGridViewTextBoxColumn()
        Column4 = New DataGridViewTextBoxColumn()
        Column5 = New DataGridViewTextBoxColumn()
        BooksDGV = New DataGridView()
        Label3 = New Label()
        PictureBox1 = New PictureBox()
        PrintDocument1 = New Printing.PrintDocument()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        Panel1.SuspendLayout()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(BillDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(192, 452)
        Label4.Name = "Label4"
        Label4.Size = New Size(161, 34)
        Label4.TabIndex = 53
        Label4.Text = "Danh sách"
        ' 
        ' TotalLbl
        ' 
        TotalLbl.AutoSize = True
        TotalLbl.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        TotalLbl.ForeColor = Color.White
        TotalLbl.Location = New Point(845, 523)
        TotalLbl.Name = "TotalLbl"
        TotalLbl.Size = New Size(161, 34)
        TotalLbl.TabIndex = 51
        TotalLbl.Text = "Tổng cộng"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(802, 72)
        Label7.Name = "Label7"
        Label7.Size = New Size(204, 34)
        Label7.TabIndex = 47
        Label7.Text = "Hóa đơn sách"
        ' 
        ' PriceTb
        ' 
        PriceTb.BackColor = SystemColors.WindowFrame
        PriceTb.BorderStyle = BorderStyle.None
        PriceTb.Font = New Font("Tahoma", 12F)
        PriceTb.ForeColor = Color.White
        PriceTb.Location = New Point(285, 258)
        PriceTb.Multiline = True
        PriceTb.Name = "PriceTb"
        PriceTb.ReadOnly = True
        PriceTb.Size = New Size(108, 26)
        PriceTb.TabIndex = 42
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Tahoma", 13.8F)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(281, 223)
        Label6.Name = "Label6"
        Label6.Size = New Size(44, 28)
        Label6.TabIndex = 41
        Label6.Text = "Giá"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(33), CByte(33), CByte(33))
        Panel1.Controls.Add(PictureBox10)
        Panel1.Controls.Add(PictureBox13)
        Panel1.Controls.Add(PictureBox11)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(305, 809)
        Panel1.TabIndex = 6
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), Image)
        PictureBox10.Location = New Point(21, 301)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(270, 76)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 61
        PictureBox10.TabStop = False
        ' 
        ' PictureBox13
        ' 
        PictureBox13.Image = CType(resources.GetObject("PictureBox13.Image"), Image)
        PictureBox13.Location = New Point(21, 696)
        PictureBox13.Name = "PictureBox13"
        PictureBox13.Size = New Size(270, 76)
        PictureBox13.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox13.TabIndex = 69
        PictureBox13.TabStop = False
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = CType(resources.GetObject("PictureBox11.Image"), Image)
        PictureBox11.Location = New Point(21, 432)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(270, 76)
        PictureBox11.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox11.TabIndex = 62
        PictureBox11.TabStop = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.White
        Label8.Location = New Point(80, 25)
        Label8.Name = "Label8"
        Label8.Size = New Size(137, 34)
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
        ' QtyTb
        ' 
        QtyTb.BackColor = SystemColors.WindowFrame
        QtyTb.BorderStyle = BorderStyle.None
        QtyTb.Font = New Font("Tahoma", 12F)
        QtyTb.ForeColor = Color.White
        QtyTb.Location = New Point(283, 173)
        QtyTb.Multiline = True
        QtyTb.Name = "QtyTb"
        QtyTb.Size = New Size(110, 26)
        QtyTb.TabIndex = 40
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Tahoma", 13.8F)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(277, 138)
        Label5.Name = "Label5"
        Label5.Size = New Size(102, 28)
        Label5.TabIndex = 39
        Label5.Text = "Số lượng"
        ' 
        ' ClientNameTb
        ' 
        ClientNameTb.BackColor = SystemColors.WindowFrame
        ClientNameTb.BorderStyle = BorderStyle.None
        ClientNameTb.Font = New Font("Tahoma", 12F)
        ClientNameTb.ForeColor = Color.White
        ClientNameTb.Location = New Point(25, 258)
        ClientNameTb.Multiline = True
        ClientNameTb.Name = "ClientNameTb"
        ClientNameTb.Size = New Size(237, 26)
        ClientNameTb.TabIndex = 36
        ' 
        ' BNameTb
        ' 
        BNameTb.BackColor = SystemColors.WindowFrame
        BNameTb.BorderStyle = BorderStyle.None
        BNameTb.Font = New Font("Tahoma", 12F)
        BNameTb.ForeColor = Color.White
        BNameTb.Location = New Point(19, 173)
        BNameTb.Multiline = True
        BNameTb.Name = "BNameTb"
        BNameTb.ReadOnly = True
        BNameTb.Size = New Size(243, 26)
        BNameTb.TabIndex = 34
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 13.8F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(17, 138)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 28)
        Label2.TabIndex = 33
        Label2.Text = "Tên sách"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 16.2F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(411, 17)
        Label1.Name = "Label1"
        Label1.Size = New Size(263, 34)
        Label1.TabIndex = 31
        Label1.Text = "Quản Lý Thư Viện"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Century Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.White
        Label13.Location = New Point(1166, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(34, 34)
        Label13.TabIndex = 30
        Label13.Text = "X"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(29), CByte(37), CByte(40))
        Panel2.Controls.Add(PictureBox9)
        Panel2.Controls.Add(PriceTb)
        Panel2.Controls.Add(PictureBox8)
        Panel2.Controls.Add(ClientNameTb)
        Panel2.Controls.Add(QtyTb)
        Panel2.Controls.Add(PictureBox16)
        Panel2.Controls.Add(PictureBox15)
        Panel2.Controls.Add(PictureBox14)
        Panel2.Controls.Add(BNameTb)
        Panel2.Controls.Add(PictureBox5)
        Panel2.Controls.Add(PictureBox6)
        Panel2.Controls.Add(UnameLbl)
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(BillDGV)
        Panel2.Controls.Add(BooksDGV)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(TotalLbl)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(Label13)
        Panel2.Font = New Font("Tahoma", 12F)
        Panel2.Location = New Point(313, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1200, 809)
        Panel2.TabIndex = 7
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(280, 324)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(139, 46)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 62
        PictureBox9.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = My.Resources.Resources.Picture17
        PictureBox8.Location = New Point(17, 315)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(254, 62)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 61
        PictureBox8.TabStop = False
        ' 
        ' PictureBox16
        ' 
        PictureBox16.Image = CType(resources.GetObject("PictureBox16.Image"), Image)
        PictureBox16.Location = New Point(277, 169)
        PictureBox16.Name = "PictureBox16"
        PictureBox16.Size = New Size(121, 35)
        PictureBox16.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox16.TabIndex = 64
        PictureBox16.TabStop = False
        ' 
        ' PictureBox15
        ' 
        PictureBox15.Image = CType(resources.GetObject("PictureBox15.Image"), Image)
        PictureBox15.Location = New Point(281, 254)
        PictureBox15.Name = "PictureBox15"
        PictureBox15.Size = New Size(117, 35)
        PictureBox15.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox15.TabIndex = 63
        PictureBox15.TabStop = False
        ' 
        ' PictureBox14
        ' 
        PictureBox14.Image = CType(resources.GetObject("PictureBox14.Image"), Image)
        PictureBox14.Location = New Point(19, 254)
        PictureBox14.Name = "PictureBox14"
        PictureBox14.Size = New Size(251, 35)
        PictureBox14.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox14.TabIndex = 62
        PictureBox14.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(17, 169)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(251, 35)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 61
        PictureBox5.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(823, 574)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(159, 71)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 58
        PictureBox6.TabStop = False
        ' 
        ' UnameLbl
        ' 
        UnameLbl.AutoSize = True
        UnameLbl.Font = New Font("Tahoma", 13.8F)
        UnameLbl.ForeColor = Color.White
        UnameLbl.Location = New Point(69, 15)
        UnameLbl.Name = "UnameLbl"
        UnameLbl.Size = New Size(131, 28)
        UnameLbl.TabIndex = 57
        UnameLbl.Text = "Người dùng"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), Image)
        PictureBox3.Location = New Point(3, 0)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(64, 56)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 56
        PictureBox3.TabStop = False
        ' 
        ' BillDGV
        ' 
        BillDGV.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BillDGV.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        BillDGV.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BillDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        BillDGV.BackgroundColor = Color.White
        BillDGV.BorderStyle = BorderStyle.None
        BillDGV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        BillDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Microsoft Sans Serif", 11F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        BillDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        BillDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        BillDGV.Columns.AddRange(New DataGridViewColumn() {Column1, Column2, Column3, Column4, Column5})
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle3.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.Black
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        BillDGV.DefaultCellStyle = DataGridViewCellStyle3
        BillDGV.GridColor = Color.MediumPurple
        BillDGV.Location = New Point(621, 131)
        BillDGV.MultiSelect = False
        BillDGV.Name = "BillDGV"
        BillDGV.ReadOnly = True
        BillDGV.RowHeadersVisible = False
        BillDGV.RowHeadersWidth = 51
        BillDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        BillDGV.Size = New Size(550, 355)
        BillDGV.TabIndex = 55
        ' 
        ' Column1
        ' 
        Column1.FillWeight = 54.12023F
        Column1.HeaderText = "ID"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.ReadOnly = True
        ' 
        ' Column2
        ' 
        Column2.FillWeight = 112.97596F
        Column2.HeaderText = "Sách"
        Column2.MinimumWidth = 6
        Column2.Name = "Column2"
        Column2.ReadOnly = True
        ' 
        ' Column3
        ' 
        Column3.FillWeight = 106.951874F
        Column3.HeaderText = "Giá"
        Column3.MinimumWidth = 6
        Column3.Name = "Column3"
        Column3.ReadOnly = True
        ' 
        ' Column4
        ' 
        Column4.FillWeight = 112.97596F
        Column4.HeaderText = "Số lượng"
        Column4.MinimumWidth = 6
        Column4.Name = "Column4"
        Column4.ReadOnly = True
        ' 
        ' Column5
        ' 
        Column5.FillWeight = 112.97596F
        Column5.HeaderText = "Tổng cộng"
        Column5.MinimumWidth = 6
        Column5.Name = "Column5"
        Column5.ReadOnly = True
        ' 
        ' BooksDGV
        ' 
        BooksDGV.AllowUserToAddRows = False
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BooksDGV.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        BooksDGV.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BooksDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        BooksDGV.BackgroundColor = Color.White
        BooksDGV.BorderStyle = BorderStyle.None
        BooksDGV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        BooksDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = SystemColors.Control
        DataGridViewCellStyle5.Font = New Font("Microsoft Sans Serif", 11F)
        DataGridViewCellStyle5.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.True
        BooksDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        BooksDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle6.Font = New Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle6.ForeColor = Color.Black
        DataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle6.SelectionForeColor = Color.Black
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.False
        BooksDGV.DefaultCellStyle = DataGridViewCellStyle6
        BooksDGV.GridColor = Color.MediumPurple
        BooksDGV.Location = New Point(10, 500)
        BooksDGV.MultiSelect = False
        BooksDGV.Name = "BooksDGV"
        BooksDGV.ReadOnly = True
        BooksDGV.RowHeadersVisible = False
        BooksDGV.RowHeadersWidth = 51
        BooksDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        BooksDGV.Size = New Size(623, 297)
        BooksDGV.TabIndex = 54
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 13.8F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(17, 223)
        Label3.Name = "Label3"
        Label3.Size = New Size(175, 28)
        Label3.TabIndex = 35
        Label3.Text = "Tên khách hàng"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(492, 54)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(96, 52)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 32
        PictureBox1.TabStop = False
        ' 
        ' PrintDocument1
        ' 
        ' 
        ' PrintPreviewDialog1
        ' 
        PrintPreviewDialog1.AutoScrollMargin = New Size(0, 0)
        PrintPreviewDialog1.AutoScrollMinSize = New Size(0, 0)
        PrintPreviewDialog1.ClientSize = New Size(400, 300)
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.Enabled = True
        PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), Icon)
        PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        PrintPreviewDialog1.Visible = False
        ' 
        ' Bills
        ' 
        AutoScaleDimensions = New SizeF(9F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(1525, 833)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Font = New Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Name = "Bills"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Bills"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox13, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(BillDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label4 As Label
    Friend WithEvents TotalLbl As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PriceTb As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents QtyTb As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents ClientNameTb As TextBox
    Friend WithEvents BNameTb As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BillDGV As DataGridView
    Friend WithEvents BooksDGV As DataGridView
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents UnameLbl As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox13 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox16 As PictureBox
    Friend WithEvents PictureBox15 As PictureBox
    Friend WithEvents PictureBox14 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents Column4 As DataGridViewTextBoxColumn
    Friend WithEvents Column5 As DataGridViewTextBoxColumn
End Class
