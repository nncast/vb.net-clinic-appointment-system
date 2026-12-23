<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DlgAppointment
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
        Me.pnlinput = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtreason = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cmbtime = New System.Windows.Forms.ComboBox()
        Me.txtdate = New System.Windows.Forms.MaskedTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbprocedurereq = New System.Windows.Forms.ComboBox()
        Me.cmbdoctor = New System.Windows.Forms.ComboBox()
        Me.cmbapttype = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.ShapeContainer2 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.shapereason = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.shapeprocedurereq = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.shapetime = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.shapedate = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.shapedoctor = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.shapeappointmenttype = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.txtid = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.ShapeContainer4 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape5 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.ShapeContainer6 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.RectangleShape6 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.pnlheader.SuspendLayout()
        Me.pnlinput.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.Black
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Controls.Add(Me.txtid)
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(837, 56)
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
        Me.lbltitle.Size = New System.Drawing.Size(186, 33)
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "New appointment"
        '
        'txtid
        '
        Me.txtid.BackColor = System.Drawing.Color.Black
        Me.txtid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(72, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(176, Byte), Integer))
        Me.txtid.Location = New System.Drawing.Point(717, 12)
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
        Me.pnlinput.Controls.Add(Me.Label3)
        Me.pnlinput.Controls.Add(Me.txtreason)
        Me.pnlinput.Controls.Add(Me.Label2)
        Me.pnlinput.Controls.Add(Me.cmbtime)
        Me.pnlinput.Controls.Add(Me.txtdate)
        Me.pnlinput.Controls.Add(Me.Label1)
        Me.pnlinput.Controls.Add(Me.cmbprocedurereq)
        Me.pnlinput.Controls.Add(Me.cmbdoctor)
        Me.pnlinput.Controls.Add(Me.cmbapttype)
        Me.pnlinput.Controls.Add(Me.Label10)
        Me.pnlinput.Controls.Add(Me.Label9)
        Me.pnlinput.Controls.Add(Me.Label8)
        Me.pnlinput.Controls.Add(Me.Label7)
        Me.pnlinput.Controls.Add(Me.ShapeContainer2)
        Me.pnlinput.Location = New System.Drawing.Point(0, 56)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(837, 195)
        Me.pnlinput.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.DimGray
        Me.Label3.Location = New System.Drawing.Point(100, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 18)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "YYYY-MM-DD"
        '
        'txtreason
        '
        Me.txtreason.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtreason.Location = New System.Drawing.Point(570, 110)
        Me.txtreason.Multiline = True
        Me.txtreason.Name = "txtreason"
        Me.txtreason.Size = New System.Drawing.Size(213, 62)
        Me.txtreason.TabIndex = 6
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(548, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(143, 24)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "Reason for visit:"
        '
        'cmbtime
        '
        Me.cmbtime.DropDownHeight = 50
        Me.cmbtime.DropDownWidth = 50
        Me.cmbtime.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbtime.FormattingEnabled = True
        Me.cmbtime.IntegralHeight = False
        Me.cmbtime.Items.AddRange(New Object() {"09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "02:00 PM", "02:30 PM", "03:00 PM", "03:30 PM", "04:00 PM", "04:30 PM", "05:00 PM", "05:30 PM"})
        Me.cmbtime.Location = New System.Drawing.Point(304, 111)
        Me.cmbtime.Name = "cmbtime"
        Me.cmbtime.Size = New System.Drawing.Size(155, 32)
        Me.cmbtime.TabIndex = 5
        '
        'txtdate
        '
        Me.txtdate.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtdate.Location = New System.Drawing.Point(51, 117)
        Me.txtdate.Mask = "0000-00-00"
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(100, 25)
        Me.txtdate.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(546, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(179, 24)
        Me.Label1.TabIndex = 13
        Me.Label1.Text = "Procedure Request :"
        '
        'cmbprocedurereq
        '
        Me.cmbprocedurereq.DropDownHeight = 70
        Me.cmbprocedurereq.DropDownWidth = 20
        Me.cmbprocedurereq.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbprocedurereq.FormattingEnabled = True
        Me.cmbprocedurereq.IntegralHeight = False
        Me.cmbprocedurereq.Items.AddRange(New Object() {"None", "Vaccination", "Blood Test", "Ultrasound", "X-Ray"})
        Me.cmbprocedurereq.Location = New System.Drawing.Point(570, 29)
        Me.cmbprocedurereq.Name = "cmbprocedurereq"
        Me.cmbprocedurereq.Size = New System.Drawing.Size(155, 32)
        Me.cmbprocedurereq.TabIndex = 3
        '
        'cmbdoctor
        '
        Me.cmbdoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbdoctor.FormattingEnabled = True
        Me.cmbdoctor.Location = New System.Drawing.Point(304, 29)
        Me.cmbdoctor.Name = "cmbdoctor"
        Me.cmbdoctor.Size = New System.Drawing.Size(155, 32)
        Me.cmbdoctor.TabIndex = 2
        '
        'cmbapttype
        '
        Me.cmbapttype.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbapttype.FormattingEnabled = True
        Me.cmbapttype.Items.AddRange(New Object() {"Check-Up", "Follow-Up"})
        Me.cmbapttype.Location = New System.Drawing.Point(53, 29)
        Me.cmbapttype.Name = "cmbapttype"
        Me.cmbapttype.Size = New System.Drawing.Size(155, 32)
        Me.cmbapttype.TabIndex = 1
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(282, 82)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(59, 24)
        Me.Label10.TabIndex = 7
        Me.Label10.Text = "Time :"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(35, 82)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(59, 24)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Date :"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(282, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(77, 24)
        Me.Label8.TabIndex = 4
        Me.Label8.Text = "Doctor :"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(35, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(173, 24)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Appointment Type :"
        '
        'ShapeContainer2
        '
        Me.ShapeContainer2.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer2.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer2.Name = "ShapeContainer2"
        Me.ShapeContainer2.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.shapereason, Me.shapeprocedurereq, Me.shapetime, Me.shapedate, Me.shapedoctor, Me.shapeappointmenttype})
        Me.ShapeContainer2.Size = New System.Drawing.Size(837, 195)
        Me.ShapeContainer2.TabIndex = 9
        Me.ShapeContainer2.TabStop = False
        '
        'shapereason
        '
        Me.shapereason.BorderColor = System.Drawing.Color.Black
        Me.shapereason.CornerRadius = 10
        Me.shapereason.FillColor = System.Drawing.Color.White
        Me.shapereason.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapereason.Location = New System.Drawing.Point(552, 106)
        Me.shapereason.Name = "shapereason"
        Me.shapereason.Size = New System.Drawing.Size(246, 71)
        '
        'shapeprocedurereq
        '
        Me.shapeprocedurereq.BorderColor = System.Drawing.Color.Black
        Me.shapeprocedurereq.CornerRadius = 10
        Me.shapeprocedurereq.FillColor = System.Drawing.Color.White
        Me.shapeprocedurereq.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapeprocedurereq.Location = New System.Drawing.Point(549, 25)
        Me.shapeprocedurereq.Name = "shapeprocedurereq"
        Me.shapeprocedurereq.Size = New System.Drawing.Size(179, 37)
        '
        'shapetime
        '
        Me.shapetime.BorderColor = System.Drawing.Color.Black
        Me.shapetime.CornerRadius = 10
        Me.shapetime.FillColor = System.Drawing.Color.White
        Me.shapetime.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapetime.Location = New System.Drawing.Point(283, 107)
        Me.shapetime.Name = "shapetime"
        Me.shapetime.Size = New System.Drawing.Size(179, 37)
        '
        'shapedate
        '
        Me.shapedate.BorderColor = System.Drawing.Color.Black
        Me.shapedate.CornerRadius = 10
        Me.shapedate.FillColor = System.Drawing.Color.White
        Me.shapedate.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapedate.Location = New System.Drawing.Point(40, 107)
        Me.shapedate.Name = "shapedate"
        Me.shapedate.Size = New System.Drawing.Size(116, 37)
        '
        'shapedoctor
        '
        Me.shapedoctor.BorderColor = System.Drawing.Color.Black
        Me.shapedoctor.CornerRadius = 10
        Me.shapedoctor.FillColor = System.Drawing.Color.White
        Me.shapedoctor.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapedoctor.Location = New System.Drawing.Point(283, 25)
        Me.shapedoctor.Name = "shapedoctor"
        Me.shapedoctor.Size = New System.Drawing.Size(179, 37)
        '
        'shapeappointmenttype
        '
        Me.shapeappointmenttype.BorderColor = System.Drawing.Color.Black
        Me.shapeappointmenttype.CornerRadius = 10
        Me.shapeappointmenttype.FillColor = System.Drawing.Color.White
        Me.shapeappointmenttype.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.shapeappointmenttype.Location = New System.Drawing.Point(40, 25)
        Me.shapeappointmenttype.Name = "shapeappointmenttype"
        Me.shapeappointmenttype.Size = New System.Drawing.Size(172, 37)
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btncancel)
        Me.Panel5.Controls.Add(Me.ShapeContainer6)
        Me.Panel5.Location = New System.Drawing.Point(555, 257)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(141, 63)
        Me.Panel5.TabIndex = 21
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.Color.Black
        Me.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.ForeColor = System.Drawing.Color.White
        Me.btncancel.Location = New System.Drawing.Point(10, 10)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(118, 37)
        Me.btncancel.TabIndex = 10
        Me.btncancel.Text = "Cancel"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'ShapeContainer6
        '
        Me.ShapeContainer6.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer6.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer6.Name = "ShapeContainer6"
        Me.ShapeContainer6.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape6})
        Me.ShapeContainer6.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer6.TabIndex = 1
        Me.ShapeContainer6.TabStop = False
        '
        'RectangleShape6
        '
        Me.RectangleShape6.BackColor = System.Drawing.Color.Black
        Me.RectangleShape6.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape6.CornerRadius = 10
        Me.RectangleShape6.FillColor = System.Drawing.Color.Black
        Me.RectangleShape6.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape6.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape6.Name = "RectangleShape3"
        Me.RectangleShape6.Size = New System.Drawing.Size(130, 46)
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.btnsave)
        Me.Panel3.Controls.Add(Me.ShapeContainer4)
        Me.Panel3.Location = New System.Drawing.Point(696, 257)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(141, 63)
        Me.Panel3.TabIndex = 21
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.Black
        Me.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.ForeColor = System.Drawing.Color.White
        Me.btnsave.Location = New System.Drawing.Point(10, 10)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(118, 37)
        Me.btnsave.TabIndex = 11
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'ShapeContainer4
        '
        Me.ShapeContainer4.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer4.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer4.Name = "ShapeContainer4"
        Me.ShapeContainer4.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.RectangleShape5})
        Me.ShapeContainer4.Size = New System.Drawing.Size(141, 63)
        Me.ShapeContainer4.TabIndex = 1
        Me.ShapeContainer4.TabStop = False
        '
        'RectangleShape5
        '
        Me.RectangleShape5.BackColor = System.Drawing.Color.Black
        Me.RectangleShape5.BorderColor = System.Drawing.Color.Black
        Me.RectangleShape5.CornerRadius = 10
        Me.RectangleShape5.FillColor = System.Drawing.Color.Black
        Me.RectangleShape5.FillStyle = Microsoft.VisualBasic.PowerPacks.FillStyle.Solid
        Me.RectangleShape5.Location = New System.Drawing.Point(3, 4)
        Me.RectangleShape5.Name = "RectangleShape3"
        Me.RectangleShape5.Size = New System.Drawing.Size(130, 46)
        '
        'DlgAppointment
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(837, 328)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.pnlinput)
        Me.Font = New System.Drawing.Font("Candara", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgAppointment"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New appointment"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtreason As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cmbtime As System.Windows.Forms.ComboBox
    Friend WithEvents txtdate As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbprocedurereq As System.Windows.Forms.ComboBox
    Friend WithEvents cmbdoctor As System.Windows.Forms.ComboBox
    Friend WithEvents cmbapttype As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents ShapeContainer2 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents shapereason As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents shapeprocedurereq As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents shapetime As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents shapedate As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents shapedoctor As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents shapeappointmenttype As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents txtid As System.Windows.Forms.TextBox
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer4 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape5 As Microsoft.VisualBasic.PowerPacks.RectangleShape
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents ShapeContainer6 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents RectangleShape6 As Microsoft.VisualBasic.PowerPacks.RectangleShape
End Class
