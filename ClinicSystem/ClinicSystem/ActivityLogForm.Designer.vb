<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ActivityLogForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.logview = New System.Windows.Forms.ListView()
        Me.colid = New System.Windows.Forms.ColumnHeader()
        Me.colwho = New System.Windows.Forms.ColumnHeader()
        Me.colmodule = New System.Windows.Forms.ColumnHeader()
        Me.colaction = New System.Windows.Forms.ColumnHeader()
        Me.colrecord = New System.Windows.Forms.ColumnHeader()
        Me.colwhen = New System.Windows.Forms.ColumnHeader()
        Me.lblheading = New System.Windows.Forms.Label()
        Me.lblsearch = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblheading
        '
        Me.lblheading.AutoSize = True
        Me.lblheading.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblheading.Location = New System.Drawing.Point(18, 18)
        Me.lblheading.Name = "lblheading"
        Me.lblheading.Size = New System.Drawing.Size(103, 20)
        Me.lblheading.TabIndex = 3
        Me.lblheading.Text = "Activity log"
        '
        'lblsearch
        '
        Me.lblsearch.AutoSize = True
        Me.lblsearch.Location = New System.Drawing.Point(18, 56)
        Me.lblsearch.Name = "lblsearch"
        Me.lblsearch.Size = New System.Drawing.Size(44, 13)
        Me.lblsearch.TabIndex = 4
        Me.lblsearch.Text = "Search:"
        '
        'txtsearch
        '
        Me.txtsearch.Location = New System.Drawing.Point(68, 53)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(260, 20)
        Me.txtsearch.TabIndex = 0
        '
        'logview
        '
        Me.logview.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.logview.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colid, Me.colwho, Me.colmodule, Me.colaction, Me.colrecord, Me.colwhen})
        Me.logview.FullRowSelect = True
        Me.logview.GridLines = True
        Me.logview.Location = New System.Drawing.Point(18, 88)
        Me.logview.MultiSelect = False
        Me.logview.Name = "logview"
        Me.logview.Size = New System.Drawing.Size(844, 360)
        Me.logview.TabIndex = 1
        Me.logview.UseCompatibleStateImageBehavior = False
        Me.logview.View = System.Windows.Forms.View.Details
        '
        'colid
        '
        Me.colid.Text = "ID"
        Me.colid.Width = 50
        '
        'colwho
        '
        Me.colwho.Text = "Who"
        Me.colwho.Width = 190
        '
        'colmodule
        '
        Me.colmodule.Text = "Screen"
        Me.colmodule.Width = 110
        '
        'colaction
        '
        Me.colaction.Text = "What happened"
        Me.colaction.Width = 250
        '
        'colrecord
        '
        Me.colrecord.Text = "Record"
        Me.colrecord.Width = 70
        '
        'colwhen
        '
        Me.colwhen.Text = "When"
        Me.colwhen.Width = 160
        '
        'btnclose
        '
        Me.btnclose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnclose.BackColor = System.Drawing.Color.Black
        Me.btnclose.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.ForeColor = System.Drawing.Color.White
        Me.btnclose.Location = New System.Drawing.Point(744, 460)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(118, 32)
        Me.btnclose.TabIndex = 2
        Me.btnclose.Text = "Close"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'ActivityLogForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(880, 506)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.lblsearch)
        Me.Controls.Add(Me.lblheading)
        Me.Controls.Add(Me.logview)
        Me.MinimumSize = New System.Drawing.Size(640, 400)
        Me.Name = "ActivityLogForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "EverGreen/ActivityLog"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents logview As System.Windows.Forms.ListView
    Friend WithEvents colid As System.Windows.Forms.ColumnHeader
    Friend WithEvents colwho As System.Windows.Forms.ColumnHeader
    Friend WithEvents colmodule As System.Windows.Forms.ColumnHeader
    Friend WithEvents colaction As System.Windows.Forms.ColumnHeader
    Friend WithEvents colrecord As System.Windows.Forms.ColumnHeader
    Friend WithEvents colwhen As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblheading As System.Windows.Forms.Label
    Friend WithEvents lblsearch As System.Windows.Forms.Label
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents btnclose As System.Windows.Forms.Button
End Class
