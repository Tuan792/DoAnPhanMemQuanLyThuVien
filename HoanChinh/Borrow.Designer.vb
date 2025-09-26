<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Borrow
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Borrow))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        UnameLbl = New Label()
        PictureBox3 = New PictureBox()
        BooksDGV = New DataGridView()
        Label4 = New Label()
        Label7 = New Label()
        QtyTb = New TextBox()
        Label5 = New Label()
        ClientNameTb = New TextBox()
        Label3 = New Label()
        PrintPreviewDialog1 = New PrintPreviewDialog()
        PrintDocument1 = New Printing.PrintDocument()
        BNameTb = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        Label13 = New Label()
        Label8 = New Label()
        PictureBox2 = New PictureBox()
        Panel1 = New Panel()
        PictureBox6 = New PictureBox()
        PictureBox10 = New PictureBox()
        PictureBox11 = New PictureBox()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        PictureBox7 = New PictureBox()
        PictureBox9 = New PictureBox()
        PictureBox8 = New PictureBox()
        BorrowDGV = New DataGridView()
        ColID = New DataGridViewTextBoxColumn()
        Column1 = New DataGridViewTextBoxColumn()
        colBook = New DataGridViewTextBoxColumn()
        colQty = New DataGridViewTextBoxColumn()
        PictureBox5 = New PictureBox()
        PictureBox4 = New PictureBox()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(BorrowDGV, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' UnameLbl
        ' 
        UnameLbl.AutoSize = True
        UnameLbl.Font = New Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        UnameLbl.ForeColor = Color.White
        UnameLbl.Location = New Point(69, 15)
        UnameLbl.Name = "UnameLbl"
        UnameLbl.Size = New Size(147, 28)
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
        DataGridViewCellStyle2.Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        BooksDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        BooksDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle3.Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle3.ForeColor = Color.Black
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.Black
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        BooksDGV.DefaultCellStyle = DataGridViewCellStyle3
        BooksDGV.GridColor = Color.MediumPurple
        BooksDGV.Location = New Point(29, 499)
        BooksDGV.MultiSelect = False
        BooksDGV.Name = "BooksDGV"
        BooksDGV.ReadOnly = True
        BooksDGV.RowHeadersVisible = False
        BooksDGV.RowHeadersWidth = 51
        BooksDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        BooksDGV.Size = New Size(614, 289)
        BooksDGV.TabIndex = 54
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(192, 452)
        Label4.Name = "Label4"
        Label4.Size = New Size(161, 34)
        Label4.TabIndex = 53
        Label4.Text = "Danh sách"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.White
        Label7.Location = New Point(760, 85)
        Label7.Name = "Label7"
        Label7.Size = New Size(252, 34)
        Label7.TabIndex = 47
        Label7.Text = "Danh sách mượn"
        ' 
        ' QtyTb
        ' 
        QtyTb.BackColor = SystemColors.WindowFrame
        QtyTb.BorderStyle = BorderStyle.None
        QtyTb.Font = New Font("Tahoma", 12F)
        QtyTb.ForeColor = Color.White
        QtyTb.Location = New Point(281, 181)
        QtyTb.Name = "QtyTb"
        QtyTb.Size = New Size(121, 25)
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
        ClientNameTb.Location = New Point(22, 271)
        ClientNameTb.Name = "ClientNameTb"
        ClientNameTb.Size = New Size(241, 25)
        ClientNameTb.TabIndex = 36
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
        ' BNameTb
        ' 
        BNameTb.BackColor = SystemColors.WindowFrame
        BNameTb.BorderStyle = BorderStyle.None
        BNameTb.Font = New Font("Tahoma", 12F)
        BNameTb.ForeColor = Color.White
        BNameTb.Location = New Point(22, 177)
        BNameTb.Name = "BNameTb"
        BNameTb.ReadOnly = True
        BNameTb.Size = New Size(242, 25)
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
        Label1.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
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
        Label13.Location = New Point(1172, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(34, 34)
        Label13.TabIndex = 30
        Label13.Text = "X"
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
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(33), CByte(33), CByte(33))
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(PictureBox10)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(PictureBox11)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Location = New Point(12, 11)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(303, 809)
        Panel1.TabIndex = 8
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = CType(resources.GetObject("PictureBox6.Image"), Image)
        PictureBox6.Location = New Point(22, 695)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(270, 76)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 67
        PictureBox6.TabStop = False
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = CType(resources.GetObject("PictureBox10.Image"), Image)
        PictureBox10.Location = New Point(22, 300)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(270, 76)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 63
        PictureBox10.TabStop = False
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = CType(resources.GetObject("PictureBox11.Image"), Image)
        PictureBox11.Location = New Point(22, 440)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(270, 76)
        PictureBox11.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox11.TabIndex = 64
        PictureBox11.TabStop = False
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
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(29), CByte(37), CByte(40))
        Panel2.Controls.Add(QtyTb)
        Panel2.Controls.Add(UnameLbl)
        Panel2.Controls.Add(PictureBox7)
        Panel2.Controls.Add(PictureBox9)
        Panel2.Controls.Add(PictureBox8)
        Panel2.Controls.Add(BorrowDGV)
        Panel2.Controls.Add(PictureBox3)
        Panel2.Controls.Add(BooksDGV)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Label7)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(ClientNameTb)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox1)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(Label13)
        Panel2.Controls.Add(BNameTb)
        Panel2.Controls.Add(PictureBox5)
        Panel2.Controls.Add(PictureBox4)
        Panel2.Location = New Point(307, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1206, 809)
        Panel2.TabIndex = 9
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = CType(resources.GetObject("PictureBox7.Image"), Image)
        PictureBox7.Location = New Point(277, 176)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(133, 35)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 64
        PictureBox7.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = CType(resources.GetObject("PictureBox9.Image"), Image)
        PictureBox9.Location = New Point(277, 331)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(139, 46)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 60
        PictureBox9.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = My.Resources.Resources.Picture17
        PictureBox8.Location = New Point(14, 322)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(254, 62)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 59
        PictureBox8.TabStop = False
        ' 
        ' BorrowDGV
        ' 
        BorrowDGV.AllowUserToAddRows = False
        DataGridViewCellStyle4.BackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        BorrowDGV.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        BorrowDGV.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        BorrowDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        BorrowDGV.BackgroundColor = Color.White
        BorrowDGV.BorderStyle = BorderStyle.None
        BorrowDGV.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        BorrowDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = SystemColors.Control
        DataGridViewCellStyle5.Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle5.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.True
        BorrowDGV.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        BorrowDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        BorrowDGV.Columns.AddRange(New DataGridViewColumn() {ColID, Column1, colBook, colQty})
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = Color.FromArgb(CByte(128), CByte(128), CByte(255))
        DataGridViewCellStyle6.Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle6.ForeColor = Color.Black
        DataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle6.SelectionForeColor = Color.Black
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.False
        BorrowDGV.DefaultCellStyle = DataGridViewCellStyle6
        BorrowDGV.GridColor = Color.MediumPurple
        BorrowDGV.Location = New Point(621, 122)
        BorrowDGV.MultiSelect = False
        BorrowDGV.Name = "BorrowDGV"
        BorrowDGV.ReadOnly = True
        BorrowDGV.RowHeadersVisible = False
        BorrowDGV.RowHeadersWidth = 51
        BorrowDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        BorrowDGV.Size = New Size(566, 371)
        BorrowDGV.TabIndex = 58
        ' 
        ' ColID
        ' 
        ColID.FillWeight = 42.78075F
        ColID.HeaderText = "ID"
        ColID.MinimumWidth = 6
        ColID.Name = "ColID"
        ColID.ReadOnly = True
        ' 
        ' Column1
        ' 
        Column1.FillWeight = 119.073074F
        Column1.HeaderText = "Khách hàng"
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.ReadOnly = True
        ' 
        ' colBook
        ' 
        colBook.FillWeight = 119.073074F
        colBook.HeaderText = "Sách"
        colBook.MinimumWidth = 6
        colBook.Name = "colBook"
        colBook.ReadOnly = True
        ' 
        ' colQty
        ' 
        colQty.FillWeight = 119.073074F
        colQty.HeaderText = "Số lượng"
        colQty.MinimumWidth = 6
        colQty.Name = "colQty"
        colQty.ReadOnly = True
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = CType(resources.GetObject("PictureBox5.Image"), Image)
        PictureBox5.Location = New Point(17, 175)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(251, 35)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 62
        PictureBox5.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = SystemColors.WindowText
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(17, 266)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(251, 35)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 63
        PictureBox4.TabStop = False
        ' 
        ' Borrow
        ' 
        AutoScaleDimensions = New SizeF(12F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(1525, 833)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 3, 4, 3)
        Name = "Borrow"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Borrow"
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(BooksDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(BorrowDGV, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents UnameLbl As Label
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents BooksDGV As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents QtyTb As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents ClientNameTb As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents BNameTb As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents BorrowDGV As DataGridView
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents ColID As DataGridViewTextBoxColumn
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents colBook As DataGridViewTextBoxColumn
    Friend WithEvents colQty As DataGridViewTextBoxColumn
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
End Class
