Public Class PatientForm
    Public ptid As Integer = Nothing

    Private Sub PatientForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
        ClearSelection()
    End Sub

    Public Sub fill()
        ' Passwords are hashed and never shown.
        GetQuery("SELECT p.id, p.fname, p.lname, p.dob, p.sex, p.phonenum, p.email, a.street, a.barangay, a.city, a.province FROM tblpatient p LEFT JOIN tblpatientaddress a ON p.id = a.patientid", "tblpatient")
        patientview.Items.Clear()
        For i = 0 To ds.Tables("tblpatient").Rows.Count - 1
            Dim item = patientview.Items.Add(ds.Tables("tblpatient").Rows(i).Item("id").ToString())
            With item.SubItems
                .Add(ds.Tables("tblpatient").Rows(i).Item("fname").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("lname").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("dob").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("sex").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("phonenum").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("street").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("barangay").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("city").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("province").ToString())
                .Add(ds.Tables("tblpatient").Rows(i).Item("email").ToString())
            End With
        Next
    End Sub

    ' Nothing is picked. The buttons stay as they are: they say so themselves
    ' when there is nothing to work on, rather than going dark on a dark
    ' background where their labels would disappear.
    Private Sub ClearSelection()
        ptid = Nothing
    End Sub

    ' Add, edit and the list's double-click all go through the same dialog:
    ' it takes the patient id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenPatient(recordId As Integer)
        Using dlg As New DlgPatient()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                ClearSelection()
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenPatient(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If ptid = Nothing Then
            MsgBox("Select a patient to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenPatient(ptid)
    End Sub

    ' Picking a row is enough to update or delete it.
    Private Sub patientview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles patientview.SelectedIndexChanged
        If patientview.SelectedItems.Count = 0 Then
            ClearSelection()
            Exit Sub
        End If

        ptid = CInt(patientview.SelectedItems(0).SubItems(0).Text)
    End Sub

    Private Sub patientview_DoubleClick(sender As Object, e As EventArgs) Handles patientview.DoubleClick
        If patientview.SelectedItems.Count = 0 Then Exit Sub
        OpenPatient(CInt(patientview.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If ptid = Nothing Then
            MsgBox("Select a patient to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
        Else
            If MsgBox("Are you sure you want to delete this patient? Their address and appointments will also be deleted.", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
                ' The address and appointments go with it (ON DELETE CASCADE).
                Try
                    PatientLogic.DeletePatient(ptid)
                Catch ex As ApplicationException
                    MsgBox(ex.Message, MsgBoxStyle.Critical, "Validation Error")
                    Exit Sub
                Catch ex As Exception
                    MsgBox("Could not delete the patient: " & ex.Message, MsgBoxStyle.Critical, "Error")
                    Exit Sub
                End Try

                fill()
                ClearSelection()
                Toast.Notify("Patient deleted successfully!")
            End If
        End If
    End Sub

    Private Sub btnactivitylog_Click(sender As Object, e As EventArgs) Handles btnactivitylog.Click
        ActivityLogForm.fill()
        ActivityLogForm.ShowDialog(Me)
    End Sub

    Private Sub piclogout_Click(sender As Object, e As EventArgs) Handles piclogout.Click
        If MsgBox("Are you sure you want to logout?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Logout") = MsgBoxResult.Yes Then
            ClearSelection()
            Me.Hide()
            LoginForm.Show()
        End If
    End Sub

    ' The login form is only hidden after signing in, so closing this window
    ' has to end the program; otherwise it keeps running in the background.
    Private Sub PatientForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Application.Exit()
    End Sub

    ' Window resizing. Holds the window to the size this layout was drawn
    ' for, and keeps the drawn panels in step with the anchored ones.
    Private Sub ResponsiveLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        Responsive.Hold(Me)
        Responsive.Fill(Me.patientview)
    End Sub
End Class
