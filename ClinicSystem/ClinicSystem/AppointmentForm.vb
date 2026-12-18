Public Class AppointmentForm
    Public appointmentid As Integer = Nothing

    Private Sub appointmentform_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        ClearSelection()
    End Sub

    Public Sub fill()
        GetQuery("SELECT a.id, a.appointmenttype, a.procedurereq, a.appointmentdate, a.appointmenttime, a.reason, d.docname FROM tblappointment a INNER JOIN tbldoctor d ON a.doctorid = d.id WHERE a.patientid = @pid ORDER BY a.appointmentdate, a.id",
                 "tblappointment", P("@pid", loggedinpatientid))
        appointmentlist.Items.Clear()
        For i = 0 To ds.Tables("tblappointment").Rows.Count - 1
            Dim item = appointmentlist.Items.Add((i + 1).ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("appointmenttype").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("docname").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("procedurereq").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("appointmentdate").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("appointmenttime").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("reason").ToString())
            item.SubItems.Add(ds.Tables("tblappointment").Rows(i).Item("id").ToString())
        Next
    End Sub

    ' Nothing is picked. The buttons stay as they are: they say so themselves
    ' when there is nothing to work on, rather than going dark on a dark
    ' background where their labels would disappear.
    Private Sub ClearSelection()
        appointmentid = Nothing
    End Sub

    ' Booking, changing and the list's double-click all go through the same
    ' dialog: it takes the appointment id -- 0 to book -- and answers with its
    ' DialogResult.
    Private Sub OpenAppointment(recordId As Integer)
        Using dlg As New DlgAppointment()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                ClearSelection()
            End If
        End Using
    End Sub

    Private Sub btnnew_click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenAppointment(0)
    End Sub

    Private Sub btnupdate_click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If appointmentid = Nothing Then
            MsgBox("Please select an appointment to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        OpenAppointment(appointmentid)
    End Sub

    ' Picking a row is enough to change or cancel it. The real appointment id
    ' is the last column; the first is just a row number.
    Private Sub appointmentlist_SelectedIndexChanged(sender As Object, e As EventArgs) Handles appointmentlist.SelectedIndexChanged
        If appointmentlist.SelectedItems.Count = 0 Then
            ClearSelection()
            Exit Sub
        End If

        appointmentid = CInt(appointmentlist.SelectedItems(0).SubItems(7).Text)
    End Sub

    Private Sub appointmentlist_doubleclick(sender As Object, e As EventArgs) Handles appointmentlist.DoubleClick
        If appointmentlist.SelectedItems.Count = 0 Then Exit Sub
        OpenAppointment(CInt(appointmentlist.SelectedItems(0).SubItems(7).Text))
    End Sub

    Private Sub btndelete_click(sender As Object, e As EventArgs) Handles btndelete.Click
        If appointmentid = Nothing Then
            MsgBox("Please select an appointment to delete.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this appointment?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
            Try
                AppointmentLogic.DeleteAppointment(appointmentid, loggedinpatientid)
            Catch ex As ApplicationException
                MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Cannot Delete")
                Exit Sub
            Catch ex As Exception
                MsgBox("Could not delete the appointment: " & ex.Message, MsgBoxStyle.Critical, "Error")
                Exit Sub
            End Try

            fill()
            ClearSelection()
            Toast.Notify("Appointment deleted successfully!")
        End If
    End Sub

    Private Sub logout_Click(sender As Object, e As EventArgs) Handles piclogout.Click
        If MsgBox("Are you sure you want to logout?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Logout") = MsgBoxResult.Yes Then
            loggedinpatientid = 0
            appointmentlist.Items.Clear()
            ClearSelection()
            Me.Hide()
            LoginForm.Show()
        End If
    End Sub

    ' The login form is only hidden after signing in, so closing this window
    ' has to end the program; otherwise it keeps running in the background.
    Private Sub AppointmentForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn for.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.appointmentlist)
    End Sub
End Class
