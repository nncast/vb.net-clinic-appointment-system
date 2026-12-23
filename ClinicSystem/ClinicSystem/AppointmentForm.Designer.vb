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
        Me.btnnew = New Sash.UI.Controls.SashButton()
        Me.btndelete = New Sash.UI.Controls.SashButton()
        Me.btnupdate = New Sash.UI.Controls.SashButton()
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
        Me.Panel1.SuspendLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnnew
        '
        Me.btnnew.Location = New System.Drawing.Point(40, 96)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(118, 37)
        Me.btnnew.TabIndex = 20
        Me.btnnew.Text = "Add"
        '
        'btndelete
        '
        Me.btndelete.Location = New System.Drawing.Point(330, 96)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(118, 37)
        Me.btndelete.TabIndex = 21
        Me.btndelete.Text = "Delete"
        Me.btndelete.Variant = Sash.UI.Controls.SashButtonVariant.Destructive
        '
        'btnupdate
        '
        Me.btnupdate.Location = New System.Drawing.Point(185, 96)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(118, 37)
        Me.btnupdate.TabIndex = 21
        Me.btnupdate.Text = "Update"
        Me.btnupdate.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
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
        Me.lblgreet.ForeColor = System.Drawing.Color.FromArgb(CType(CType(11, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(88, Byte), Integer))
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
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnnew)
        Me.Controls.Add(Me.piclogout)
        Me.Controls.Add(Me.appointmentlist)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "AppointmentForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EverGreen/AppointmentForm"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.piclogout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnnew As Sash.UI.Controls.SashButton
    Friend WithEvents btndelete As Sash.UI.Controls.SashButton
    Friend WithEvents btnupdate As Sash.UI.Controls.SashButton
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
