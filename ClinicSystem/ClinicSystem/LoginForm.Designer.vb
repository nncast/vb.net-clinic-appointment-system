<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm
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
        Me.lblgreet = New System.Windows.Forms.Label()
        Me.txtemail = New Sash.UI.Controls.SashTextBox()
        Me.txtpassword = New Sash.UI.Controls.SashTextBox()
        Me.btnlogin = New Sash.UI.Controls.SashButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblgreet2 = New System.Windows.Forms.Label()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.lblsignup = New System.Windows.Forms.Label()
        Me.lblquestion = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblgreet
        '
        Me.lblgreet.AutoSize = True
        Me.lblgreet.Font = New System.Drawing.Font("Candara", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblgreet.Location = New System.Drawing.Point(482, 109)
        Me.lblgreet.Name = "lblgreet"
        Me.lblgreet.Size = New System.Drawing.Size(280, 49)
        Me.lblgreet.TabIndex = 0
        Me.lblgreet.Text = "Welcome back!"
        '
        'txtemail
        '
        Me.txtemail.LabelText = "Email"
        Me.txtemail.Location = New System.Drawing.Point(23, 4)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(341, 84)
        Me.txtemail.TabIndex = 0
        '
        'txtpassword
        '
        Me.txtpassword.LabelText = "Password"
        Me.txtpassword.Location = New System.Drawing.Point(23, 94)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(341, 84)
        Me.txtpassword.TabIndex = 1
        Me.txtpassword.UseSystemPasswordChar = True
        '
        'btnlogin
        '
        Me.btnlogin.Location = New System.Drawing.Point(23, 190)
        Me.btnlogin.Name = "btnlogin"
        Me.btnlogin.Size = New System.Drawing.Size(341, 47)
        Me.btnlogin.TabIndex = 2
        Me.btnlogin.Text = "Login"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.btnlogin)
        Me.Panel1.Controls.Add(Me.txtpassword)
        Me.Panel1.Controls.Add(Me.txtemail)
        Me.Panel1.Location = New System.Drawing.Point(471, 184)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(375, 246)
        Me.Panel1.TabIndex = 11
        '
        'lblgreet2
        '
        Me.lblgreet2.AutoSize = True
        Me.lblgreet2.ForeColor = System.Drawing.Color.DimGray
        Me.lblgreet2.Location = New System.Drawing.Point(487, 153)
        Me.lblgreet2.Name = "lblgreet2"
        Me.lblgreet2.Size = New System.Drawing.Size(171, 24)
        Me.lblgreet2.TabIndex = 14
        Me.lblgreet2.Text = "Login your account"
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.RectangleShape1.FillColor = System.Drawing.SystemColors.Control
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(-10, -6)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(940, 574)
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape2, Me.RectangleShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(912, 548)
        Me.ShapeContainer1.TabIndex = 15
        Me.ShapeContainer1.TabStop = False
        '
        'RectangleShape2
        '
        Me.RectangleShape2.CornerRadius = 25
        Me.RectangleShape2.FillColor = System.Drawing.Color.White
        Me.RectangleShape2.FillGradientColor = System.Drawing.Color.White
        Me.RectangleShape2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape2.Location = New System.Drawing.Point(456, 57)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(403, 394)
        '
        'lblsignup
        '
        Me.lblsignup.AutoSize = True
        Me.lblsignup.BackColor = System.Drawing.SystemColors.Control
        Me.lblsignup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lblsignup.Font = New System.Drawing.Font("Candara", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsignup.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.lblsignup.Location = New System.Drawing.Point(705, 473)
        Me.lblsignup.Name = "lblsignup"
        Me.lblsignup.Size = New System.Drawing.Size(79, 24)
        Me.lblsignup.TabIndex = 6
        Me.lblsignup.Text = "SIGN UP"
        '
        'lblquestion
        '
        Me.lblquestion.AutoSize = True
        Me.lblquestion.BackColor = System.Drawing.SystemColors.Control
        Me.lblquestion.Location = New System.Drawing.Point(519, 473)
        Me.lblquestion.Name = "lblquestion"
        Me.lblquestion.Size = New System.Drawing.Size(206, 24)
        Me.lblquestion.TabIndex = 5
        Me.lblquestion.Text = "Don't have an account?"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.SystemColors.Control
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.PictureBox1.ErrorImage = Global.ClinicSystem.My.Resources.Resources.logo_green
        Me.PictureBox1.Image = Global.ClinicSystem.My.Resources.Resources.logo_green
        Me.PictureBox1.Location = New System.Drawing.Point(12, 72)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(376, 347)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 17
        Me.PictureBox1.TabStop = False
        '
        'LoginForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(912, 548)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblquestion)
        Me.Controls.Add(Me.lblsignup)
        Me.Controls.Add(Me.lblgreet2)
        Me.Controls.Add(Me.lblgreet)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "LoginForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/LoginForm"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblgreet As System.Windows.Forms.Label
    Friend WithEvents txtemail As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtpassword As Sash.UI.Controls.SashTextBox
    Friend WithEvents btnlogin As Sash.UI.Controls.SashButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblgreet2 As System.Windows.Forms.Label
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape2 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents lblsignup As System.Windows.Forms.Label
    Friend WithEvents lblquestion As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox

End Class
