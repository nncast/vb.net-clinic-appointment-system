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
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.ShapeContainer8 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape8 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.ShapeContainer7 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape7 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.btnactivitylog = New System.Windows.Forms.Button()
        Me.ShapeContainer9 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape9 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnnew = New System.Windows.Forms.Button()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblheader = New System.Windows.Forms.Label()
        Me.piclogout = New System.Windows.Forms.PictureBox()
        Me.Panel7.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel1.SuspendLayout()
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
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.btnupdate)
        Me.Panel7.Controls.Add(Me.ShapeContainer8)
        Me.Panel7.Location = New System.Drawing.Point(166, 74)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(141, 63)
        Me.Panel7.TabIndex = 27
        '
        'btnupdate
        '
        Me.btnupdate.BackColor = System.Drawing.Color.Black
        Me.btnupdate.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdate.ForeColor = System.Drawing.Color.White
        Me.btnupdate.Location = New System.Drawing.Point(10, 10)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(118, 37)
        Me.btnupdate.TabIndex = 8
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'ShapeContainer8
        '
        Me.ShapeContainer8.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer8.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer8.Name = "ShapeContainer8"
        Me.ShapeContainer8.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape8})
        Me.ShapeContainer8.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer8.TabIndex = 1
        Me.ShapeContainer8.TabStop = False
        '
        'RectangleShape8
        '
        Me.RectangleShape8.BackColor = System.Drawing.Color.Black
        Me.RectangleShape8.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape8.CornerRadius = 10
        Me.RectangleShape8.FillColor = System.Drawing.Color.Black
        Me.RectangleShape8.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape8.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape8.Name = "RectangleShape3"
        Me.RectangleShape8.Size = New System.Drawing.Size(130, 46)
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.btndelete)
        Me.Panel6.Controls.Add(Me.ShapeContainer7)
        Me.Panel6.Location = New System.Drawing.Point(311, 74)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(141, 63)
        Me.Panel6.TabIndex = 28
        '
        'btndelete
        '
        Me.btndelete.BackColor = System.Drawing.Color.Black
        Me.btndelete.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndelete.ForeColor = System.Drawing.Color.White
        Me.btndelete.Location = New System.Drawing.Point(10, 10)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(118, 37)
        Me.btndelete.TabIndex = 9
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'ShapeContainer7
        '
        Me.ShapeContainer7.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer7.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer7.Name = "ShapeContainer7"
        Me.ShapeContainer7.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape7})
        Me.ShapeContainer7.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer7.TabIndex = 1
        Me.ShapeContainer7.TabStop = False
        '
        'RectangleShape7
        '
        Me.RectangleShape7.BackColor = System.Drawing.Color.Black
        Me.RectangleShape7.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape7.CornerRadius = 10
        Me.RectangleShape7.FillColor = System.Drawing.Color.Black
        Me.RectangleShape7.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape7.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape7.Name = "RectangleShape3"
        Me.RectangleShape7.Size = New System.Drawing.Size(130, 46)
        '
        'Panel1
        '
        Me.Panel8.Controls.Add(Me.btnactivitylog)
        Me.Panel8.Controls.Add(Me.ShapeContainer9)
        Me.Panel8.Location = New System.Drawing.Point(456, 74)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(141, 63)
        Me.Panel8.TabIndex = 33
        '
        'btnactivitylog
        '
        Me.btnactivitylog.BackColor = System.Drawing.Color.Black
        Me.btnactivitylog.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnactivitylog.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnactivitylog.ForeColor = System.Drawing.Color.White
        Me.btnactivitylog.Location = New System.Drawing.Point(10, 10)
        Me.btnactivitylog.Name = "btnactivitylog"
        Me.btnactivitylog.Size = New System.Drawing.Size(118, 37)
        Me.btnactivitylog.TabIndex = 11
        Me.btnactivitylog.Text = "Activity log"
        Me.btnactivitylog.UseVisualStyleBackColor = False
        '
        'ShapeContainer9
        '
        Me.ShapeContainer9.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer9.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer9.Name = "ShapeContainer9"
        Me.ShapeContainer9.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape9})
        Me.ShapeContainer9.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer9.TabIndex = 1
        Me.ShapeContainer9.TabStop = False
        '
        'RectangleShape9
        '
        Me.RectangleShape9.BackColor = System.Drawing.Color.Black
        Me.RectangleShape9.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape9.CornerRadius = 10
        Me.RectangleShape9.FillColor = System.Drawing.Color.Black
        Me.RectangleShape9.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape9.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape9.Name = "RectangleShape9"
        Me.RectangleShape9.Size = New System.Drawing.Size(130, 46)
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnnew)
        Me.Panel1.Controls.Add(Me.ShapeContainer1)
        Me.Panel1.Location = New System.Drawing.Point(21, 74)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(141, 63)
        Me.Panel1.TabIndex = 26
        '
        'btnnew
        '
        Me.btnnew.BackColor = System.Drawing.Color.Black
        Me.btnnew.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnnew.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnnew.ForeColor = System.Drawing.Color.White
        Me.btnnew.Location = New System.Drawing.Point(10, 10)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(118, 37)
        Me.btnnew.TabIndex = 7
        Me.btnnew.Text = "Add"
        Me.btnnew.UseVisualStyleBackColor = False
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer1.TabIndex = 1
        Me.ShapeContainer1.TabStop = False
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BackColor = System.Drawing.Color.Black
        Me.RectangleShape1.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape1.CornerRadius = 10
        Me.RectangleShape1.FillColor = System.Drawing.Color.Black
        Me.RectangleShape1.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape1.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape1.Name = "RectangleShape3"
        Me.RectangleShape1.Size = New System.Drawing.Size(130, 46)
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
        Me.lblheader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(176, Byte), Integer))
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
        Me.Controls.Add(Me.piclogout)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.patientview)
        Me.Controls.Add(Me.Panel2)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "PatientForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/PatientForm"
        Me.Panel7.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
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
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer8 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape8 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents btndelete As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer7 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape7 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel8 As System.Windows.Forms.Panel
    Friend WithEvents btnactivitylog As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer9 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape9 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnnew As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape1 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblheader As System.Windows.Forms.Label
    Friend WithEvents piclogout As System.Windows.Forms.PictureBox
End Class
