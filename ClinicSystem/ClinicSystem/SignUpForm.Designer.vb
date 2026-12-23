<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SignUpForm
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
        Me.lblheader = New System.Windows.Forms.Label()
        Me.lbllogin = New System.Windows.Forms.Label()
        Me.lblquestion = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtphonenum = New Sash.UI.Controls.SashTextBox()
        Me.cmbsex = New Sash.UI.Controls.SashComboBox()
        Me.txtdob = New Sash.UI.Controls.SashDateBox()
        Me.txtlname = New Sash.UI.Controls.SashTextBox()
        Me.txtfname = New Sash.UI.Controls.SashTextBox()
        Me.lblpnlheader1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblpanelheader2 = New System.Windows.Forms.Label()
        Me.txtprovince = New Sash.UI.Controls.SashTextBox()
        Me.txtcity = New Sash.UI.Controls.SashTextBox()
        Me.txtbarangay = New Sash.UI.Controls.SashTextBox()
        Me.txtstreet = New Sash.UI.Controls.SashTextBox()
        Me.txtpassword = New Sash.UI.Controls.SashTextBox()
        Me.txtemail = New Sash.UI.Controls.SashTextBox()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.ShapeContainer3 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.btnregister = New Sash.UI.Controls.SashButton()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblheader
        '
        Me.lblheader.AutoSize = True
        Me.lblheader.Font = New System.Drawing.Font("Candara", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblheader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.lblheader.Location = New System.Drawing.Point(8, 5)
        Me.lblheader.Name = "lblheader"
        Me.lblheader.Size = New System.Drawing.Size(154, 49)
        Me.lblheader.TabIndex = 6
        Me.lblheader.Text = "Sign Up"
        '
        'lbllogin
        '
        Me.lbllogin.AutoSize = True
        Me.lbllogin.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.lbllogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lbllogin.Font = New System.Drawing.Font("Candara", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllogin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.lbllogin.Location = New System.Drawing.Point(192, 4)
        Me.lbllogin.Name = "lbllogin"
        Me.lbllogin.Size = New System.Drawing.Size(65, 24)
        Me.lbllogin.TabIndex = 8
        Me.lbllogin.Text = "LOGIN"
        '
        'lblquestion
        '
        Me.lblquestion.AutoSize = True
        Me.lblquestion.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.lblquestion.Location = New System.Drawing.Point(3, 4)
        Me.lblquestion.Name = "lblquestion"
        Me.lblquestion.Size = New System.Drawing.Size(223, 24)
        Me.lblquestion.TabIndex = 7
        Me.lblquestion.Text = "Already have an account?"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.txtphonenum)
        Me.Panel1.Controls.Add(Me.cmbsex)
        Me.Panel1.Controls.Add(Me.txtdob)
        Me.Panel1.Controls.Add(Me.txtlname)
        Me.Panel1.Controls.Add(Me.txtfname)
        Me.Panel1.Controls.Add(Me.lblpnlheader1)
        Me.Panel1.Location = New System.Drawing.Point(30, 100)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(412, 350)
        Me.Panel1.TabIndex = 10
        '
        'txtphonenum
        '
        Me.txtphonenum.HintText = "11 digits"
        Me.txtphonenum.LabelText = "Phone number"
        Me.txtphonenum.Location = New System.Drawing.Point(22, 252)
        Me.txtphonenum.Name = "txtphonenum"
        Me.txtphonenum.Size = New System.Drawing.Size(180, 84)
        Me.txtphonenum.TabIndex = 4
        '
        'cmbsex
        '
        Me.cmbsex.Items.AddRange(New Object() {"Male", "Female"})
        Me.cmbsex.LabelText = "Sex"
        Me.cmbsex.Location = New System.Drawing.Point(22, 154)
        Me.cmbsex.Name = "cmbsex"
        Me.cmbsex.Size = New System.Drawing.Size(120, 84)
        Me.cmbsex.TabIndex = 2
        '
        'txtdob
        '
        Me.txtdob.Format = "yyyy-MM-dd"
        Me.txtdob.LabelText = "Date of birth"
        Me.txtdob.Location = New System.Drawing.Point(152, 154)
        Me.txtdob.Name = "txtdob"
        Me.txtdob.Size = New System.Drawing.Size(240, 84)
        Me.txtdob.TabIndex = 3
        '
        'txtlname
        '
        Me.txtlname.LabelText = "Last name"
        Me.txtlname.Location = New System.Drawing.Point(212, 56)
        Me.txtlname.Name = "txtlname"
        Me.txtlname.Size = New System.Drawing.Size(180, 84)
        Me.txtlname.TabIndex = 1
        '
        'txtfname
        '
        Me.txtfname.LabelText = "First name"
        Me.txtfname.Location = New System.Drawing.Point(22, 56)
        Me.txtfname.Name = "txtfname"
        Me.txtfname.Size = New System.Drawing.Size(180, 84)
        Me.txtfname.TabIndex = 0
        '
        'lblpnlheader1
        '
        Me.lblpnlheader1.BackColor = System.Drawing.Color.Transparent
        Me.lblpnlheader1.Font = New System.Drawing.Font("Candara", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpnlheader1.ForeColor = System.Drawing.Color.Black
        Me.lblpnlheader1.Location = New System.Drawing.Point(-2, 1)
        Me.lblpnlheader1.Name = "lblpnlheader1"
        Me.lblpnlheader1.Size = New System.Drawing.Size(206, 44)
        Me.lblpnlheader1.TabIndex = 0
        Me.lblpnlheader1.Text = "PATIENT DETAILS"
        Me.lblpnlheader1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.txtpassword)
        Me.Panel2.Controls.Add(Me.txtemail)
        Me.Panel2.Controls.Add(Me.txtprovince)
        Me.Panel2.Controls.Add(Me.txtcity)
        Me.Panel2.Controls.Add(Me.txtbarangay)
        Me.Panel2.Controls.Add(Me.txtstreet)
        Me.Panel2.Controls.Add(Me.lblpanelheader2)
        Me.Panel2.Location = New System.Drawing.Point(470, 101)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(407, 350)
        Me.Panel2.TabIndex = 11
        '
        'lblpanelheader2
        '
        Me.lblpanelheader2.BackColor = System.Drawing.Color.Transparent
        Me.lblpanelheader2.Font = New System.Drawing.Font("Candara", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpanelheader2.ForeColor = System.Drawing.Color.Black
        Me.lblpanelheader2.Location = New System.Drawing.Point(-14, -4)
        Me.lblpanelheader2.Name = "lblpanelheader2"
        Me.lblpanelheader2.Size = New System.Drawing.Size(300, 44)
        Me.lblpanelheader2.TabIndex = 1
        Me.lblpanelheader2.Text = "ADDRESS AND ACCOUNT"
        Me.lblpanelheader2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtprovince
        '
        Me.txtprovince.LabelText = "Province"
        Me.txtprovince.Location = New System.Drawing.Point(212, 153)
        Me.txtprovince.Name = "txtprovince"
        Me.txtprovince.Size = New System.Drawing.Size(180, 84)
        Me.txtprovince.TabIndex = 3
        '
        'txtcity
        '
        Me.txtcity.LabelText = "City"
        Me.txtcity.Location = New System.Drawing.Point(22, 153)
        Me.txtcity.Name = "txtcity"
        Me.txtcity.Size = New System.Drawing.Size(180, 84)
        Me.txtcity.TabIndex = 2
        '
        'txtbarangay
        '
        Me.txtbarangay.LabelText = "Barangay"
        Me.txtbarangay.Location = New System.Drawing.Point(212, 55)
        Me.txtbarangay.Name = "txtbarangay"
        Me.txtbarangay.Size = New System.Drawing.Size(180, 84)
        Me.txtbarangay.TabIndex = 1
        '
        'txtstreet
        '
        Me.txtstreet.LabelText = "Street"
        Me.txtstreet.Location = New System.Drawing.Point(22, 55)
        Me.txtstreet.Name = "txtstreet"
        Me.txtstreet.Size = New System.Drawing.Size(180, 84)
        Me.txtstreet.TabIndex = 0
        '
        'txtpassword
        '
        Me.txtpassword.HintText = "At least 8 characters"
        Me.txtpassword.LabelText = "Password"
        Me.txtpassword.Location = New System.Drawing.Point(242, 251)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(150, 84)
        Me.txtpassword.TabIndex = 5
        Me.txtpassword.UseSystemPasswordChar = True
        '
        'txtemail
        '
        Me.txtemail.LabelText = "Email"
        Me.txtemail.Location = New System.Drawing.Point(22, 251)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(210, 84)
        Me.txtemail.TabIndex = 4
        '
        'RectangleShape2
        '
        Me.RectangleShape2.CornerRadius = 25
        Me.RectangleShape2.FillColor = System.Drawing.Color.White
        Me.RectangleShape2.FillGradientColor = System.Drawing.Color.White
        Me.RectangleShape2.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape2.Location = New System.Drawing.Point(24, 88)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(425, 373)
        '
        'ShapeContainer3
        '
        Me.ShapeContainer3.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer3.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer3.Name = "ShapeContainer3"
        Me.ShapeContainer3.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1, Me.RectangleShape2})
        Me.ShapeContainer3.Size = New System.Drawing.Size(922, 548)
        Me.ShapeContainer3.TabIndex = 17
        Me.ShapeContainer3.TabStop = False
        '
        'RectangleShape1
        '
        Me.RectangleShape1.CornerRadius = 25
        Me.RectangleShape1.FillColor = System.Drawing.Color.White
        Me.RectangleShape1.FillGradientColor = System.Drawing.Color.White
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(461, 88)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(425, 373)
        '
        'btnregister
        '
        Me.btnregister.Location = New System.Drawing.Point(592, 481)
        Me.btnregister.Name = "btnregister"
        Me.btnregister.Size = New System.Drawing.Size(157, 40)
        Me.btnregister.TabIndex = 18
        Me.btnregister.Text = "Register"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.lblheader)
        Me.Panel6.Location = New System.Drawing.Point(388, 12)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(170, 61)
        Me.Panel6.TabIndex = 19
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.lblquestion)
        Me.Panel7.Controls.Add(Me.lbllogin)
        Me.Panel7.Location = New System.Drawing.Point(30, 484)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(370, 38)
        Me.Panel7.TabIndex = 20
        '
        'SignUpForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ClientSize = New System.Drawing.Size(922, 548)
        Me.Controls.Add(Me.btnregister)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.ShapeContainer3)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "SignUpForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/SignUpForm"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lblheader As System.Windows.Forms.Label
    Friend WithEvents lbllogin As System.Windows.Forms.Label
    Friend WithEvents lblquestion As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cmbsex As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtdob As Sash.UI.Controls.SashDateBox
    Friend WithEvents txtlname As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtfname As Sash.UI.Controls.SashTextBox
    Friend WithEvents lblpnlheader1 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents txtphonenum As Sash.UI.Controls.SashTextBox
    Friend WithEvents lblpanelheader2 As System.Windows.Forms.Label
    Friend WithEvents RectangleShape2 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents ShapeContainer3 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents txtprovince As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtcity As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtbarangay As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtstreet As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtpassword As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtemail As Sash.UI.Controls.SashTextBox
    Friend WithEvents btnregister As Sash.UI.Controls.SashButton
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
End Class
