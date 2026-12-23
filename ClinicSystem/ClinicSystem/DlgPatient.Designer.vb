<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgPatient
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
        Me.pnlheader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.txtfname = New Sash.UI.Controls.SashTextBox()
        Me.txtlname = New Sash.UI.Controls.SashTextBox()
        Me.pnlinput = New System.Windows.Forms.Panel()
        Me.txtpassword = New Sash.UI.Controls.SashTextBox()
        Me.txtemail = New Sash.UI.Controls.SashTextBox()
        Me.txtprovince = New Sash.UI.Controls.SashTextBox()
        Me.txtcity = New Sash.UI.Controls.SashTextBox()
        Me.txtbarangay = New Sash.UI.Controls.SashTextBox()
        Me.txtstreet = New Sash.UI.Controls.SashTextBox()
        Me.txtphonenum = New Sash.UI.Controls.SashTextBox()
        Me.cmbsex = New Sash.UI.Controls.SashComboBox()
        Me.txtdob = New Sash.UI.Controls.SashDateBox()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.txtid = New System.Windows.Forms.TextBox()
        Me.pnlheader.SuspendLayout()
        Me.pnlinput.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.Black
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Controls.Add(Me.txtid)
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(872, 56)
        Me.pnlheader.TabIndex = 0
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.Black
        Me.lbltitle.Font = New System.Drawing.Font("Candara", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lbltitle.Location = New System.Drawing.Point(18, 11)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.Size = New System.Drawing.Size(141, 33)
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "New patient"
        '
        'txtid
        '
        Me.txtid.BackColor = System.Drawing.Color.Black
        Me.txtid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.txtid.Location = New System.Drawing.Point(752, 12)
        Me.txtid.Name = "txtid"
        Me.txtid.Size = New System.Drawing.Size(100, 32)
        Me.txtid.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtid.ReadOnly = True
        Me.txtid.TabIndex = 1
        Me.txtid.TabStop = False
        Me.txtid.Text = "ID"
        Me.txtid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pnlinput
        '
        Me.pnlinput.BackColor = System.Drawing.Color.White
        Me.pnlinput.Controls.Add(Me.txtpassword)
        Me.pnlinput.Controls.Add(Me.txtemail)
        Me.pnlinput.Controls.Add(Me.txtprovince)
        Me.pnlinput.Controls.Add(Me.txtcity)
        Me.pnlinput.Controls.Add(Me.txtbarangay)
        Me.pnlinput.Controls.Add(Me.txtstreet)
        Me.pnlinput.Controls.Add(Me.txtphonenum)
        Me.pnlinput.Controls.Add(Me.cmbsex)
        Me.pnlinput.Controls.Add(Me.txtdob)
        Me.pnlinput.Controls.Add(Me.txtfname)
        Me.pnlinput.Controls.Add(Me.txtlname)
        Me.pnlinput.Location = New System.Drawing.Point(0, 56)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(872, 297)
        Me.pnlinput.TabIndex = 6
        '
        'txtpassword
        '
        Me.txtpassword.LabelText = "Password"
        Me.txtpassword.Location = New System.Drawing.Point(543, 202)
        Me.txtpassword.Name = "txtpassword"
        Me.txtpassword.Size = New System.Drawing.Size(294, 84)
        Me.txtpassword.TabIndex = 10
        '
        'txtemail
        '
        Me.txtemail.LabelText = "Email"
        Me.txtemail.Location = New System.Drawing.Point(237, 202)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(294, 84)
        Me.txtemail.TabIndex = 9
        '
        'txtprovince
        '
        Me.txtprovince.LabelText = "Province"
        Me.txtprovince.Location = New System.Drawing.Point(645, 106)
        Me.txtprovince.Name = "txtprovince"
        Me.txtprovince.Size = New System.Drawing.Size(192, 84)
        Me.txtprovince.TabIndex = 7
        '
        'txtcity
        '
        Me.txtcity.LabelText = "City"
        Me.txtcity.Location = New System.Drawing.Point(441, 106)
        Me.txtcity.Name = "txtcity"
        Me.txtcity.Size = New System.Drawing.Size(192, 84)
        Me.txtcity.TabIndex = 6
        '
        'txtbarangay
        '
        Me.txtbarangay.LabelText = "Barangay"
        Me.txtbarangay.Location = New System.Drawing.Point(237, 106)
        Me.txtbarangay.Name = "txtbarangay"
        Me.txtbarangay.Size = New System.Drawing.Size(192, 84)
        Me.txtbarangay.TabIndex = 5
        '
        'txtstreet
        '
        Me.txtstreet.LabelText = "Street"
        Me.txtstreet.Location = New System.Drawing.Point(33, 106)
        Me.txtstreet.Name = "txtstreet"
        Me.txtstreet.Size = New System.Drawing.Size(192, 84)
        Me.txtstreet.TabIndex = 4
        '
        'txtphonenum
        '
        Me.txtphonenum.HintText = "11 digits"
        Me.txtphonenum.LabelText = "Phone number"
        Me.txtphonenum.Location = New System.Drawing.Point(33, 202)
        Me.txtphonenum.Name = "txtphonenum"
        Me.txtphonenum.Size = New System.Drawing.Size(192, 84)
        Me.txtphonenum.TabIndex = 8
        '
        'cmbsex
        '
        Me.cmbsex.Items.AddRange(New Object() {"Male", "Female"})
        Me.cmbsex.LabelText = "Sex"
        Me.cmbsex.Location = New System.Drawing.Point(413, 10)
        Me.cmbsex.Name = "cmbsex"
        Me.cmbsex.Size = New System.Drawing.Size(140, 84)
        Me.cmbsex.TabIndex = 2
        '
        'txtdob
        '
        Me.txtdob.Format = "yyyy-MM-dd"
        Me.txtdob.LabelText = "Date of birth"
        Me.txtdob.Location = New System.Drawing.Point(565, 10)
        Me.txtdob.Name = "txtdob"
        Me.txtdob.Size = New System.Drawing.Size(272, 84)
        Me.txtdob.TabIndex = 3
        '
        'txtfname
        '
        Me.txtfname.LabelText = "First name"
        Me.txtfname.Location = New System.Drawing.Point(33, 10)
        Me.txtfname.Name = "txtfname"
        Me.txtfname.Size = New System.Drawing.Size(178, 84)
        Me.txtfname.TabIndex = 0
        '
        'txtlname
        '
        Me.txtlname.LabelText = "Last name"
        Me.txtlname.Location = New System.Drawing.Point(223, 10)
        Me.txtlname.Name = "txtlname"
        Me.txtlname.Size = New System.Drawing.Size(178, 84)
        Me.txtlname.TabIndex = 1
        '
        'btncancel
        '
        Me.btncancel.Location = New System.Drawing.Point(609, 369)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(118, 37)
        Me.btncancel.TabIndex = 29
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(741, 369)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(118, 37)
        Me.btnsave.TabIndex = 30
        Me.btnsave.Text = "Save"
        '
        'DlgPatient
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(872, 430)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.pnlinput)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgPatient"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New patient"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents txtfname As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtlname As Sash.UI.Controls.SashTextBox
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents txtpassword As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtemail As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtprovince As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtcity As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtbarangay As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtstreet As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtphonenum As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbsex As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtdob As Sash.UI.Controls.SashDateBox
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents txtid As System.Windows.Forms.TextBox
End Class
