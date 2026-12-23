<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PatientForm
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
        Me.patientview = New System.Windows.Forms.ListView()
        Me.ID = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.fname = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.lname = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.dob = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.sex = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.phonenum = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.street = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.barangay = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.city = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.province = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.email = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnupdate = New Sash.UI.Controls.SashButton()
        Me.btndelete = New Sash.UI.Controls.SashButton()
        Me.btnactivitylog = New Sash.UI.Controls.SashButton()
        Me.btnnew = New Sash.UI.Controls.SashButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblheader = New System.Windows.Forms.Label()
        Me.piclogout = New System.Windows.Forms.PictureBox()
        Me.Panel2.SuspendLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'patientview
        '
        Me.patientview.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.patientview.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ID, Me.fname, Me.lname, Me.dob, Me.sex, Me.phonenum, Me.street, Me.barangay, Me.city, Me.province, Me.email})
        Me.patientview.FullRowSelect = True
        Me.patientview.GridLines = True
        Me.patientview.Location = New System.Drawing.Point(21, 148)
        Me.patientview.Name = "patientview"
        Me.patientview.Size = New System.Drawing.Size(875, 385)
        Me.patientview.TabIndex = 1
        Me.patientview.UseCompatibleStateImageBehavior = False
        Me.patientview.View = System.Windows.Forms.View.Details
        '
        'ID
        '
        Me.ID.Text = "ID"
        Me.ID.Width = 40
        '
        'fname
        '
        Me.fname.Text = "First Name"
        Me.fname.Width = 113
        '
        'lname
        '
        Me.lname.Text = "Last Name"
        Me.lname.Width = 109
        '
        'dob
        '
        Me.dob.Text = "Date of Birth"
        Me.dob.Width = 134
        '
        'sex
        '
        Me.sex.Text = "Sex"
        Me.sex.Width = 100
        '
        'phonenum
        '
        Me.phonenum.Text = "Phone Number"
        Me.phonenum.Width = 157
        '
        'street
        '
        Me.street.Text = "Street"
        Me.street.Width = 127
        '
        'barangay
        '
        Me.barangay.Text = "Barangay"
        Me.barangay.Width = 100
        '
        'city
        '
        Me.city.Text = "City"
        Me.city.Width = 100
        '
        'province
        '
        Me.province.Text = "Province"
        Me.province.Width = 100
        '
        'email
        '
        Me.email.Text = "Email"
        Me.email.Width = 100
        '
        'btnupdate
        '
        Me.btnupdate.Location = New System.Drawing.Point(176, 84)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(118, 37)
        Me.btnupdate.TabIndex = 27
        Me.btnupdate.Text = "Update"
        Me.btnupdate.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btndelete
        '
        Me.btndelete.Location = New System.Drawing.Point(321, 84)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(118, 37)
        Me.btndelete.TabIndex = 28
        Me.btndelete.Text = "Delete"
        Me.btndelete.Variant = Sash.UI.Controls.SashButtonVariant.Destructive
        '
        'btnactivitylog
        '
        Me.btnactivitylog.Location = New System.Drawing.Point(466, 84)
        Me.btnactivitylog.Name = "btnactivitylog"
        Me.btnactivitylog.Size = New System.Drawing.Size(118, 37)
        Me.btnactivitylog.TabIndex = 33
        Me.btnactivitylog.Text = "Activity log"
        Me.btnactivitylog.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnnew
        '
        Me.btnnew.Location = New System.Drawing.Point(31, 84)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(118, 37)
        Me.btnnew.TabIndex = 26
        Me.btnnew.Text = "Add"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.lblheader)
        Me.Panel2.Location = New System.Drawing.Point(21, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(309, 61)
        Me.Panel2.TabIndex = 31
        '
        'lblheader
        '
        Me.lblheader.AutoSize = True
        Me.lblheader.Font = New System.Drawing.Font("Candara", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblheader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(88, Byte), Integer))
        Me.lblheader.Location = New System.Drawing.Point(3, 8)
        Me.lblheader.Name = "lblheader"
        Me.lblheader.Size = New System.Drawing.Size(293, 49)
        Me.lblheader.TabIndex = 6
        Me.lblheader.Text = "Patient Records"
        '
        'piclogout
        '
        Me.piclogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.piclogout.BackColor = System.Drawing.SystemColors.Control
        Me.piclogout.ErrorImage = Global.ClinicSystem.My.Resources.Resources.logout
        Me.piclogout.Image = Global.ClinicSystem.My.Resources.Resources.logout
        Me.piclogout.Location = New System.Drawing.Point(856, 12)
        Me.piclogout.Name = "piclogout"
        Me.piclogout.Size = New System.Drawing.Size(37, 33)
        Me.piclogout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.piclogout.TabIndex = 33
        Me.piclogout.TabStop = False
        '
        'PatientForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(912, 548)
        Me.Controls.Add(Me.btnactivitylog)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnnew)
        Me.Controls.Add(Me.piclogout)
        Me.Controls.Add(Me.patientview)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "PatientForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/PatientForm"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents patientview As System.Windows.Forms.ListView
    Friend WithEvents ID As System.Windows.Forms.ColumnHeader
    Friend WithEvents fname As System.Windows.Forms.ColumnHeader
    Friend WithEvents lname As System.Windows.Forms.ColumnHeader
    Friend WithEvents dob As System.Windows.Forms.ColumnHeader
    Friend WithEvents sex As System.Windows.Forms.ColumnHeader
    Friend WithEvents phonenum As System.Windows.Forms.ColumnHeader
    Friend WithEvents street As System.Windows.Forms.ColumnHeader
    Friend WithEvents barangay As System.Windows.Forms.ColumnHeader
    Friend WithEvents city As System.Windows.Forms.ColumnHeader
    Friend WithEvents province As System.Windows.Forms.ColumnHeader
    Friend WithEvents email As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnupdate As Sash.UI.Controls.SashButton
    Friend WithEvents btndelete As Sash.UI.Controls.SashButton
    Friend WithEvents btnactivitylog As Sash.UI.Controls.SashButton
    Friend WithEvents btnnew As Sash.UI.Controls.SashButton
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblheader As System.Windows.Forms.Label
    Friend WithEvents piclogout As System.Windows.Forms.PictureBox
End Class
