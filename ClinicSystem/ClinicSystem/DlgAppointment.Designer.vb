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
        Me.txtreason = New Sash.UI.Controls.SashTextBox()
        Me.cmbtime = New Sash.UI.Controls.SashComboBox()
        Me.txtdate = New Sash.UI.Controls.SashDateBox()
        Me.cmbprocedurereq = New Sash.UI.Controls.SashComboBox()
        Me.cmbdoctor = New Sash.UI.Controls.SashComboBox()
        Me.cmbapttype = New Sash.UI.Controls.SashComboBox()
        Me.txtid = New System.Windows.Forms.TextBox()
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.btncancel = New Sash.UI.Controls.SashButton()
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
        Me.pnlinput.Controls.Add(Me.txtreason)
        Me.pnlinput.Controls.Add(Me.cmbtime)
        Me.pnlinput.Controls.Add(Me.txtdate)
        Me.pnlinput.Controls.Add(Me.cmbprocedurereq)
        Me.pnlinput.Controls.Add(Me.cmbdoctor)
        Me.pnlinput.Controls.Add(Me.cmbapttype)
        Me.pnlinput.Location = New System.Drawing.Point(0, 56)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(837, 239)
        Me.pnlinput.TabIndex = 0
        '
        'txtreason
        '
        Me.txtreason.LabelText = "Reason for visit"
        Me.txtreason.Location = New System.Drawing.Point(559, 106)
        Me.txtreason.Multiline = True
        Me.txtreason.Name = "txtreason"
        Me.txtreason.Size = New System.Drawing.Size(244, 124)
        Me.txtreason.TabIndex = 5
        '
        'cmbtime
        '
        Me.cmbtime.Items.AddRange(New Object() {"09:00 AM", "09:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "02:00 PM", "02:30 PM", "03:00 PM", "03:30 PM", "04:00 PM", "04:30 PM", "05:00 PM", "05:30 PM"})
        Me.cmbtime.LabelText = "Time"
        Me.cmbtime.Location = New System.Drawing.Point(297, 106)
        Me.cmbtime.Name = "cmbtime"
        Me.cmbtime.Size = New System.Drawing.Size(244, 84)
        Me.cmbtime.TabIndex = 4
        '
        'txtdate
        '
        Me.txtdate.Format = "yyyy-MM-dd"
        Me.txtdate.LabelText = "Date"
        Me.txtdate.Location = New System.Drawing.Point(35, 106)
        Me.txtdate.Name = "txtdate"
        Me.txtdate.Size = New System.Drawing.Size(244, 84)
        Me.txtdate.TabIndex = 3
        '
        'cmbprocedurereq
        '
        Me.cmbprocedurereq.Items.AddRange(New Object() {"None", "Vaccination", "Blood Test", "Ultrasound", "X-Ray"})
        Me.cmbprocedurereq.LabelText = "Procedure"
        Me.cmbprocedurereq.Location = New System.Drawing.Point(559, 10)
        Me.cmbprocedurereq.Name = "cmbprocedurereq"
        Me.cmbprocedurereq.Size = New System.Drawing.Size(244, 84)
        Me.cmbprocedurereq.TabIndex = 2
        '
        'cmbdoctor
        '
        Me.cmbdoctor.LabelText = "Doctor"
        Me.cmbdoctor.Location = New System.Drawing.Point(297, 10)
        Me.cmbdoctor.Name = "cmbdoctor"
        Me.cmbdoctor.Size = New System.Drawing.Size(244, 84)
        Me.cmbdoctor.TabIndex = 1
        '
        'cmbapttype
        '
        Me.cmbapttype.Items.AddRange(New Object() {"Check-Up", "Follow-Up"})
        Me.cmbapttype.LabelText = "Appointment type"
        Me.cmbapttype.Location = New System.Drawing.Point(35, 10)
        Me.cmbapttype.Name = "cmbapttype"
        Me.cmbapttype.Size = New System.Drawing.Size(244, 84)
        Me.cmbapttype.TabIndex = 0
        '
        'btncancel
        '
        Me.btncancel.Location = New System.Drawing.Point(573, 311)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(118, 37)
        Me.btncancel.TabIndex = 21
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Location = New System.Drawing.Point(706, 311)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(118, 37)
        Me.btnsave.TabIndex = 21
        Me.btnsave.Text = "Save"
        '
        'DlgAppointment
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 24.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(837, 372)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.pnlheader)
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
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
    Friend WithEvents txtreason As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbtime As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtdate As Sash.UI.Controls.SashDateBox
    Friend WithEvents cmbprocedurereq As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbdoctor As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbapttype As Sash.UI.Controls.SashComboBox
    Friend WithEvents txtid As System.Windows.Forms.TextBox
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
End Class
