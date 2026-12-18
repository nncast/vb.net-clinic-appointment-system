Public Class AppointmentForm
    Public adding As Boolean = False
    Public updating As Boolean = False
    Public appointmentid As Integer = Nothing
    ' Date of the appointment being edited, as stored (yyyy-MM-dd).
    Private originalDate As String = ""

    Private Sub appointmentform_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        ' Only the listed choices are valid, so the boxes can't be typed into.
        For Each box As ComboBox In {cmbapttype, cmbprocedurereq, cmbtime, cmbdoctor}
            box.DropDownStyle = ComboBoxStyle.DropDownList
        Next

        btnnew.Enabled = True
        btnsave.Enabled = False
        pnlinput.Enabled = False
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


    Public Sub enablebuttons()
        btnnew.Enabled = 0
        btnupdate.Enabled = 0
        btndelete.Enabled = 0
        btncancel.Enabled = 1
        btnsave.Enabled = 1

        locknew.Visible = 1
        lockupdate.Visible = 1
        lockdelete.Visible = 1
        locksave.Visible = 0
    End Sub

    Public Sub disablebuttons()
        btnnew.Enabled = 1
        btnupdate.Enabled = 1
        btndelete.Enabled = 1
        btncancel.Enabled = 1
        btnsave.Enabled = 0

        locknew.Visible = 0
        lockupdate.Visible = 0
        lockdelete.Visible = 0
        locksave.Visible = 1
    End Sub

    Public Sub clearfields()
        txtid.Clear()
        cmbapttype.SelectedIndex = -1
        cmbprocedurereq.SelectedIndex = -1
        txtdate.Clear()
        cmbtime.SelectedIndex = -1
        cmbdoctor.SelectedIndex = -1
        txtreason.Clear()
    End Sub

    ' Only what this form can see: that every box has something in it and the
    ' date is a real one. The clinic's rules live in AppointmentLogic.
    Private Function validfields(ByRef appointmentDate As Date) As Boolean
        If cmbapttype.SelectedIndex = -1 Or cmbdoctor.SelectedIndex = -1 Or cmbprocedurereq.SelectedIndex = -1 Or Not txtdate.MaskCompleted Or cmbtime.SelectedIndex = -1 Or txtreason.Text.Trim = Nothing Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        If Not TryGetDate(txtdate, appointmentDate) Then
            MsgBox("Enter a valid appointment date (YYYY-MM-DD).", MsgBoxStyle.Exclamation, "Invalid Date")
            Return False
        End If

        Return True
    End Function

    Private Sub btnnew_click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearfields()
        appointmentid = Nothing
        adding = True
        pnlinput.Enabled = True
        listdoctor()
        cmbdoctor.SelectedIndex = -1
    End Sub

    Private Sub btnupdate_click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If appointmentid = Nothing Then
            MsgBox("Please select an appointment to update.", MsgBoxStyle.Information, "No Selection")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not (adding Or updating) Then Exit Sub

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
            If adding Then
                AppointmentLogic.BookAppointment(loggedinpatientid, d)
            Else
                AppointmentLogic.UpdateAppointment(appointmentid, loggedinpatientid, d, originalDate)
            End If
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the appointment: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Dim message As String = If(adding, "Appointment saved successfully!", "Appointment updated successfully!")
        fill()
        disablebuttons()
        clearfields()
        pnlinput.Enabled = False
        adding = False
        updating = False
        appointmentid = Nothing
        Toast.Notify(message)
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
            clearfields()
            appointmentid = Nothing
            Toast.Notify("Appointment deleted successfully!")
        End If
    End Sub

    Private Sub appointmentlist_doubleclick(sender As Object, e As EventArgs) Handles appointmentlist.DoubleClick
        If adding Or updating Or appointmentlist.SelectedItems.Count = 0 Then Exit Sub

        appointmentid = CInt(appointmentlist.SelectedItems(0).SubItems(7).Text)

        GetQuery("SELECT a.id, a.appointmenttype, a.procedurereq, a.appointmentdate, a.appointmenttime, a.reason, a.doctorid, d.docname FROM tblappointment a INNER JOIN tbldoctor d ON a.doctorid = d.id WHERE a.id = @id AND a.patientid = @pid",
                 "tblappointment", P("@id", appointmentid), P("@pid", loggedinpatientid))
        If ds.Tables("tblappointment").Rows.Count = 0 Then
            appointmentid = Nothing
            Exit Sub
        End If

        Dim row As DataRow = ds.Tables("tblappointment").Rows(0)
        Dim doctorid As Integer = CInt(row.Item("doctorid"))

        txtid.Text = row.Item("id").ToString
        cmbapttype.SelectedItem = row.Item("appointmenttype").ToString
        cmbprocedurereq.SelectedItem = row.Item("procedurereq").ToString
        txtdate.Text = row.Item("appointmentdate").ToString
        originalDate = row.Item("appointmentdate").ToString
        cmbtime.SelectedItem = row.Item("appointmenttime").ToString
        txtreason.Text = row.Item("reason").ToString

        listdoctor()
        cmbdoctor.SelectedValue = doctorid

        btnupdate.Enabled = True
        btndelete.Enabled = True
        lockupdate.Visible = 0
        lockdelete.Visible = 0
    End Sub

    Public Sub listdoctor()
        GetQuery("SELECT id, docname FROM tbldoctor ORDER BY docname", "tbldoctor")
        If ds.Tables("tbldoctor").Rows.Count = 0 Then
            MsgBox("No doctors found in the database.", MsgBoxStyle.Information, "No Doctors")
            Exit Sub
        End If

        ' Bind a copy so later queries can't empty the list while it is shown.
        cmbdoctor.DisplayMember = "docname"
        cmbdoctor.ValueMember = "id"
        cmbdoctor.DataSource = ds.Tables("tbldoctor").Copy()
    End Sub

    Private Sub btncancel_click(sender As Object, e As EventArgs) Handles btncancel.Click
        If updating Then
            If MsgBox("Are you sure you want to cancel updating this appointment?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                appointmentid = Nothing
            End If
        ElseIf adding Then
            If MsgBox("Are you sure you want to cancel adding a new appointment?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                adding = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                appointmentid = Nothing
            End If
        Else
            appointmentid = Nothing
            adding = False
            updating = False
            disablebuttons()
            clearfields()
            pnlinput.Enabled = False
        End If
    End Sub

    Private Sub logout_Click(sender As Object, e As EventArgs) Handles piclogout.Click
        If MsgBox("Are you sure you want to logout?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Logout") = MsgBoxResult.Yes Then
            loggedinpatientid = 0
            appointmentid = Nothing
            adding = False
            updating = False
            clearfields()
            appointmentlist.Items.Clear()
            pnlinput.Enabled = False
            disablebuttons()
            Me.Hide()
            LoginForm.Show()
        End If
    End Sub

    Private Sub cmbapttype_GotFocus(sender As Object, e As EventArgs) Handles cmbapttype.GotFocus
        HandleFocus(shapeappointmenttype, True)
    End Sub

    Private Sub cmbapttype_LostFocus(sender As Object, e As EventArgs) Handles cmbapttype.LostFocus
        HandleFocus(shapeappointmenttype, False)
    End Sub

    Private Sub cmbdoctor_GotFocus(sender As Object, e As EventArgs) Handles cmbdoctor.GotFocus
        HandleFocus(shapedoctor, True)
    End Sub

    Private Sub cmbdoctor_LostFocus(sender As Object, e As EventArgs) Handles cmbdoctor.LostFocus
        HandleFocus(shapedoctor, False)
    End Sub

    Private Sub cmbprocedurereq_GotFocus(sender As Object, e As EventArgs) Handles cmbprocedurereq.GotFocus
        HandleFocus(shapeprocedurereq, True)
    End Sub

    Private Sub cmbprocedurereq_LostFocus(sender As Object, e As EventArgs) Handles cmbprocedurereq.LostFocus
        HandleFocus(shapeprocedurereq, False)
    End Sub

    Private Sub txtdate_GotFocus(sender As Object, e As EventArgs) Handles txtdate.GotFocus
        HandleFocus(shapedate, True)
    End Sub

    Private Sub txtdate_LostFocus(sender As Object, e As EventArgs) Handles txtdate.LostFocus
        HandleFocus(shapedate, False)
    End Sub

    Private Sub cmbtime_GotFocus(sender As Object, e As EventArgs) Handles cmbtime.GotFocus
        HandleFocus(shapetime, True)
    End Sub

    Private Sub cmbtime_LostFocus(sender As Object, e As EventArgs) Handles cmbtime.LostFocus
        HandleFocus(shapetime, False)
    End Sub

    Private Sub txtreason_GotFocus(sender As Object, e As EventArgs) Handles txtreason.GotFocus
        HandleFocus(shapereason, True)
    End Sub

    Private Sub txtreason_LostFocus(sender As Object, e As EventArgs) Handles txtreason.LostFocus
        HandleFocus(shapereason, False)
    End Sub

    ' The login form is only hidden after signing in, so closing this window
    ' has to end the program; otherwise it keeps running in the background.
    Private Sub AppointmentForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.appointmentlist)
        Responsive.Follow(Me.RectangleShape9, Responsive.Follows.Width)
    End Sub
End Class
