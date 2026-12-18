<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AppointmentForm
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
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnnew = New System.Windows.Forms.Button()
        Me.ShapeContainer3 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape4 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.ShapeContainer7 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape7 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.ShapeContainer8 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape8 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.appointmentlist = New System.Windows.Forms.ListView()
        Me.number = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.apttype = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.doc = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.proreq = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.adate = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.atime = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.notes = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.id = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.lblgreet = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.piclogout = New System.Windows.Forms.PictureBox()
        Me.Panel2.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.btnnew)
        Me.Panel2.Controls.Add(Me.ShapeContainer3)
        Me.Panel2.Location = New System.Drawing.Point(30, 86)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(141, 63)
        Me.Panel2.TabIndex = 20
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
        'ShapeContainer3
        '
        Me.ShapeContainer3.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer3.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer3.Name = "ShapeContainer3"
        Me.ShapeContainer3.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape4})
        Me.ShapeContainer3.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer3.TabIndex = 1
        Me.ShapeContainer3.TabStop = False
        '
        'RectangleShape4
        '
        Me.RectangleShape4.BackColor = System.Drawing.Color.Black
        Me.RectangleShape4.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape4.CornerRadius = 10
        Me.RectangleShape4.FillColor = System.Drawing.Color.Black
        Me.RectangleShape4.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape4.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape4.Name = "RectangleShape3"
        Me.RectangleShape4.Size = New System.Drawing.Size(130, 46)
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.btndelete)
        Me.Panel6.Controls.Add(Me.ShapeContainer7)
        Me.Panel6.Location = New System.Drawing.Point(320, 86)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(141, 63)
        Me.Panel6.TabIndex = 21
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
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.btnupdate)
        Me.Panel7.Controls.Add(Me.ShapeContainer8)
        Me.Panel7.Location = New System.Drawing.Point(175, 86)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(141, 63)
        Me.Panel7.TabIndex = 21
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
        'appointmentlist
        '
        Me.appointmentlist.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.appointmentlist.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.number, Me.apttype, Me.doc, Me.proreq, Me.adate, Me.atime, Me.notes, Me.id})
        Me.appointmentlist.FullRowSelect = True
        Me.appointmentlist.GridLines = True
        Me.appointmentlist.Location = New System.Drawing.Point(30, 160)
        Me.appointmentlist.Name = "appointmentlist"
        Me.appointmentlist.Size = New System.Drawing.Size(866, 373)
        Me.appointmentlist.TabIndex = 0
        Me.appointmentlist.UseCompatibleStateImageBehavior = False
        Me.appointmentlist.View = System.Windows.Forms.View.Details
        '
        'number
        '
        Me.number.Text = "#"
        Me.number.Width = 40
        '
        'apttype
        '
        Me.apttype.Text = "Appointment Type"
        Me.apttype.Width = 170
        '
        'doc
        '
        Me.doc.Text = "Doctor"
        Me.doc.Width = 136
        '
        'proreq
        '
        Me.proreq.Text = "Procedure Request"
        Me.proreq.Width = 200
        '
        'adate
        '
        Me.adate.Text = "Date"
        Me.adate.Width = 116
        '
        'atime
        '
        Me.atime.Text = "Time"
        Me.atime.Width = 123
        '
        'notes
        '
        Me.notes.Text = "Reason for visit"
        Me.notes.Width = 200
        '
        'id
        '
        Me.id.Width = 0
        '
        'lblgreet
        '
        Me.lblgreet.AutoSize = True
        Me.lblgreet.Font = New System.Drawing.Font("Candara", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblgreet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.lblgreet.Location = New System.Drawing.Point(8, -4)
        Me.lblgreet.Name = "lblgreet"
        Me.lblgreet.Size = New System.Drawing.Size(347, 49)
        Me.lblgreet.TabIndex = 0
        Me.lblgreet.Text = "Book Appointment"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.lblgreet)
        Me.Panel1.Location = New System.Drawing.Point(31, 24)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(366, 45)
        Me.Panel1.TabIndex = 26
        '
        'piclogout
        '
        Me.piclogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.piclogout.BackColor = System.Drawing.SystemColors.Control
        Me.piclogout.ErrorImage = Global.ClinicSystem.My.Resources.Resources.logout
        Me.piclogout.Image = Global.ClinicSystem.My.Resources.Resources.logout
        Me.piclogout.Location = New System.Drawing.Point(859, 24)
        Me.piclogout.Name = "piclogout"
        Me.piclogout.Size = New System.Drawing.Size(37, 33)
        Me.piclogout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.piclogout.TabIndex = 23
        Me.piclogout.TabStop = False
        '
        'AppointmentForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(922, 548)
        Me.Controls.Add(Me.piclogout)
        Me.Controls.Add(Me.appointmentlist)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "AppointmentForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/AppointmentForm"
        Me.Panel2.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents btnnew As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer3 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape4 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel6 As System.Windows.Forms.Panel
    Friend WithEvents btndelete As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer7 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape7 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel7 As System.Windows.Forms.Panel
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer8 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape8 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents appointmentlist As System.Windows.Forms.ListView
    Friend WithEvents number As System.Windows.Forms.ColumnHeader
    Friend WithEvents apttype As System.Windows.Forms.ColumnHeader
    Friend WithEvents doc As System.Windows.Forms.ColumnHeader
    Friend WithEvents proreq As System.Windows.Forms.ColumnHeader
    Friend WithEvents adate As System.Windows.Forms.ColumnHeader
    Friend WithEvents atime As System.Windows.Forms.ColumnHeader
    Friend WithEvents piclogout As System.Windows.Forms.PictureBox
    Friend WithEvents lblgreet As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents notes As System.Windows.Forms.ColumnHeader
    Friend WithEvents id As System.Windows.Forms.ColumnHeader
End Class
