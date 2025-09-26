<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Splash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Label3 = New Label()
        PercentageLbl = New Label()
        Myprogress = New ProgressBar()
        Label1 = New Label()
        Timer1 = New Timer(components)
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.White
        Label3.Location = New Point(302, 293)
        Label3.Name = "Label3"
        Label3.Size = New Size(263, 34)
        Label3.TabIndex = 7
        Label3.Text = "Quản Lý Thư Viện"
        ' 
        ' PercentageLbl
        ' 
        PercentageLbl.AutoSize = True
        PercentageLbl.Font = New Font("Tahoma", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        PercentageLbl.ForeColor = Color.White
        PercentageLbl.Location = New Point(405, 105)
        PercentageLbl.Name = "PercentageLbl"
        PercentageLbl.Size = New Size(42, 34)
        PercentageLbl.TabIndex = 6
        PercentageLbl.Text = "%"
        ' 
        ' Myprogress
        ' 
        Myprogress.Location = New Point(177, 151)
        Myprogress.Name = "Myprogress"
        Myprogress.Size = New Size(499, 29)
        Myprogress.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(302, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(263, 34)
        Label1.TabIndex = 4
        Label1.Text = "Quản Lý Thư Viện"
        ' 
        ' Timer1
        ' 
        ' 
        ' Splash
        ' 
        AutoScaleDimensions = New SizeF(12F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkSlateGray
        ClientSize = New Size(875, 353)
        Controls.Add(Label3)
        Controls.Add(PercentageLbl)
        Controls.Add(Myprogress)
        Controls.Add(Label1)
        Font = New Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 3, 4, 3)
        Name = "Splash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents PercentageLbl As Label
    Friend WithEvents Myprogress As ProgressBar
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer

End Class
