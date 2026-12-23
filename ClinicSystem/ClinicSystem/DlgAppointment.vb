Imports Sash.UI.Controls

' Booking and changing an appointment both happen here. The caller sets
' RecordID -- 0 to book, an appointment id to change -- and reads the
' DialogResult: OK means the appointment was written, anything else means
' nothing was.
Public Class DlgAppointment
    ' 0 means a new appointment.
    Public Property RecordID As Integer

    ' The date as stored (yyyy-MM-dd), so the logic can tell a move from a
    ' change that leaves the day alone.
    Private originalDate As String = ""

    Private Sub DlgAppointment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listdoctor()

        If RecordID > 0 Then
            Me.Text = "Edit appointment"
            lbltitle.Text = "Edit appointment"
            txtid.Text = "ID " & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New appointment"
            lbltitle.Text = "New appointment"
            txtid.Text = "new"
            cmbdoctor.SelectedIndex = -1
        End If
    End Sub

    ' The doctors to choose from. Bound to a copy so a later query can't empty
    ' the list while it is shown.
    Private Sub listdoctor()
        GetQuery("SELECT id, docname FROM tbldoctor ORDER BY docname", "tbldoctor")
        If ds.Tables("tbldoctor").Rows.Count = 0 Then
            MsgBox("No doctors found in the database.", MsgBoxStyle.Information, "No Doctors")
            Exit Sub
        End If

        cmbdoctor.DisplayMember = "docname"
        cmbdoctor.ValueMember = "id"
        cmbdoctor.DataSource = ds.Tables("tbldoctor").Copy()
    End Sub

    ' Reads the appointment being changed. Patient id is part of the query, so
    ' another patient's appointment is never loaded here.
    Private Sub LoadRecord()
        GetQuery("SELECT a.id, a.appointmenttype, a.procedurereq, a.appointmentdate, a.appointmenttime, a.reason, a.doctorid " &
                 "FROM tblappointment a WHERE a.id = @id AND a.patientid = @pid",
                 "dlgappointment", P("@id", RecordID), P("@pid", loggedinpatientid))
        If ds.Tables("dlgappointment").Rows.Count = 0 Then
            MsgBox("That appointment is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim r As DataRow = ds.Tables("dlgappointment").Rows(0)
        cmbapttype.SelectedItem = r.Item("appointmenttype").ToString()
        cmbprocedurereq.SelectedItem = r.Item("procedurereq").ToString()
        txtdate.Text = r.Item("appointmentdate").ToString()
        originalDate = r.Item("appointmentdate").ToString()
        cmbtime.SelectedItem = r.Item("appointmenttime").ToString()
        txtreason.Text = r.Item("reason").ToString()
        cmbdoctor.SelectedValue = CInt(r.Item("doctorid"))
    End Sub

    ' Only what this dialog can see: that every box has something in it and
    ' the date is a real one. The clinic's rules live in AppointmentLogic.
    Private Function validfields(ByRef appointmentDate As Date) As Boolean
        If Not SashField.AllFilled(cmbapttype, cmbdoctor, cmbprocedurereq, txtdate, cmbtime, txtreason) Then Return False
        appointmentDate = txtdate.Value.Value
        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim appointmentDate As Date
        If Not validfields(appointmentDate) Then Exit Sub

        Dim d As New AppointmentLogic.AppointmentDetails With {
            .DoctorID = CInt(cmbdoctor.SelectedValue),
            .AppointmentType = cmbapttype.Text.Trim(),
            .ProcedureRequired = cmbprocedurereq.Text.Trim(),
            .OnDate = appointmentDate,
            .AtTime = cmbtime.Text.Trim(),
            .Reason = txtreason.Text.Trim()
        }

        Try
            If RecordID > 0 Then
                AppointmentLogic.UpdateAppointment(RecordID, loggedinpatientid, d, originalDate)
            Else
                AppointmentLogic.BookAppointment(loggedinpatientid, d)
            End If
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the appointment: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Appointment updated successfully!", "Appointment saved successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
