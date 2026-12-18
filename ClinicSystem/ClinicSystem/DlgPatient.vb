' Adding and editing a patient both happen here. The caller sets RecordID --
' 0 to add, a patient id to edit -- and reads the DialogResult: OK means the
' patient was written, anything else means nothing was.
Public Class DlgPatient
    ' 0 means a new patient.
    Public Property RecordID As Integer

    Private ReadOnly passwordTip As New ToolTip()

    Private Sub DlgPatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbsex.DropDownStyle = ComboBoxStyle.DropDownList
        passwordTip.SetToolTip(txtpassword, "Required for a new patient. When editing, leave blank to keep the current password.")

        If RecordID > 0 Then
            Me.Text = "Edit patient"
            lbltitle.Text = "Edit patient"
            txtid.Text = "ID " & RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New patient"
            lbltitle.Text = "New patient"
            txtid.Text = "new"
        End If
    End Sub

    ' Reads the patient being edited. The password is hashed and never shown,
    ' so the box starts empty and a blank box keeps the current password.
    Private Sub LoadRecord()
        GetQuery("SELECT p.id, p.fname, p.lname, p.dob, p.sex, p.phonenum, p.email, a.street, a.barangay, a.city, a.province " &
                 "FROM tblpatient p LEFT JOIN tblpatientaddress a ON p.id = a.patientid WHERE p.id = @id", "dlgpatient", P("@id", RecordID))
        If ds.Tables("dlgpatient").Rows.Count = 0 Then
            MsgBox("That patient is no longer there.", MsgBoxStyle.Information, "Not Found")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Dim r = ds.Tables("dlgpatient").Rows(0)
        txtfname.Text = r.Item("fname").ToString()
        txtlname.Text = r.Item("lname").ToString()
        txtdob.Text = r.Item("dob").ToString()
        cmbsex.Text = r.Item("sex").ToString()
        txtphonenum.Text = r.Item("phonenum").ToString()
        txtstreet.Text = r.Item("street").ToString()
        txtbarangay.Text = r.Item("barangay").ToString()
        txtcity.Text = r.Item("city").ToString()
        txtprovince.Text = r.Item("province").ToString()
        txtemail.Text = r.Item("email").ToString()
        txtpassword.Clear()
    End Sub

    ' Only what this dialog can see: that the boxes are filled in and the date
    ' is a real one. Everything else is checked in PatientLogic.
    Private Function validfields(ByRef dob As Date) As Boolean
        If txtfname.Text.Trim() = "" Or txtlname.Text.Trim() = "" Or Not txtdob.MaskCompleted Or cmbsex.SelectedIndex = -1 Or Not txtphonenum.MaskCompleted Or txtstreet.Text.Trim() = "" Or txtbarangay.Text.Trim() = "" Or txtcity.Text.Trim() = "" Or txtprovince.Text.Trim() = "" Or txtemail.Text.Trim() = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Critical, "Validation Error")
            Return False
        End If

        If Not TryGetDate(txtdob, dob) Then
            MsgBox("Enter a valid date of birth (YYYY-MM-DD).", MsgBoxStyle.Critical, "Validation Error")
            Return False
        End If

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Dim dob As Date
        If Not validfields(dob) Then Exit Sub

        Dim d As New PatientLogic.PatientDetails With {
            .FirstName = txtfname.Text.Trim(),
            .LastName = txtlname.Text.Trim(),
            .DateOfBirth = dob,
            .Sex = cmbsex.Text.Trim(),
            .Phone = txtphonenum.Text.Trim(),
            .Email = txtemail.Text.Trim(),
            .Password = txtpassword.Text.Trim(),
            .Street = txtstreet.Text.Trim(),
            .Barangay = txtbarangay.Text.Trim(),
            .City = txtcity.Text.Trim(),
            .Province = txtprovince.Text.Trim()
        }

        Try
            PatientLogic.SavePatient(RecordID, d)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Critical, "Validation Error")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the patient: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Patient updated successfully!", "Patient added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub txtfname_GotFocus(sender As Object, e As EventArgs) Handles txtfname.GotFocus
        HandleFocus(shapefname, True)
    End Sub

    Private Sub txtfname_LostFocus(sender As Object, e As EventArgs) Handles txtfname.LostFocus
        HandleFocus(shapefname, False)
    End Sub

    Private Sub txtlname_GotFocus(sender As Object, e As EventArgs) Handles txtlname.GotFocus
        HandleFocus(shapelname, True)
    End Sub

    Private Sub txtlname_LostFocus(sender As Object, e As EventArgs) Handles txtlname.LostFocus
        HandleFocus(shapelname, False)
    End Sub

    Private Sub txtdob_GotFocus(sender As Object, e As EventArgs) Handles txtdob.GotFocus
        HandleFocus(shapedob, True)
    End Sub

    Private Sub txtdob_LostFocus(sender As Object, e As EventArgs) Handles txtdob.LostFocus
        HandleFocus(shapedob, False)
    End Sub

    Private Sub cmbsex_GotFocus(sender As Object, e As EventArgs) Handles cmbsex.GotFocus
        HandleFocus(shapesex, True)
    End Sub

    Private Sub cmbsex_LostFocus(sender As Object, e As EventArgs) Handles cmbsex.LostFocus
        HandleFocus(shapesex, False)
    End Sub

    Private Sub txtphonenum_GotFocus(sender As Object, e As EventArgs) Handles txtphonenum.GotFocus
        HandleFocus(shapephonenum, True)
    End Sub

    Private Sub txtphonenum_LostFocus(sender As Object, e As EventArgs) Handles txtphonenum.LostFocus
        HandleFocus(shapephonenum, False)
    End Sub

    Private Sub txtstreet_GotFocus(sender As Object, e As EventArgs) Handles txtstreet.GotFocus
        HandleFocus(shapestreet, True)
    End Sub

    Private Sub txtstreet_LostFocus(sender As Object, e As EventArgs) Handles txtstreet.LostFocus
        HandleFocus(shapestreet, False)
    End Sub

    Private Sub txtbarangay_GotFocus(sender As Object, e As EventArgs) Handles txtbarangay.GotFocus
        HandleFocus(shapebarangay, True)
    End Sub

    Private Sub txtbarangay_LostFocus(sender As Object, e As EventArgs) Handles txtbarangay.LostFocus
        HandleFocus(shapebarangay, False)
    End Sub

    Private Sub txtcity_GotFocus(sender As Object, e As EventArgs) Handles txtcity.GotFocus
        HandleFocus(shapecity, True)
    End Sub

    Private Sub txtcity_LostFocus(sender As Object, e As EventArgs) Handles txtcity.LostFocus
        HandleFocus(shapecity, False)
    End Sub

    Private Sub txtprovince_GotFocus(sender As Object, e As EventArgs) Handles txtprovince.GotFocus
        HandleFocus(shapeprovince, True)
    End Sub

    Private Sub txtprovince_LostFocus(sender As Object, e As EventArgs) Handles txtprovince.LostFocus
        HandleFocus(shapeprovince, False)
    End Sub

    Private Sub txtemail_GotFocus(sender As Object, e As EventArgs) Handles txtemail.GotFocus
        HandleFocus(shapeemail, True)
    End Sub

    Private Sub txtemail_LostFocus(sender As Object, e As EventArgs) Handles txtemail.LostFocus
        HandleFocus(shapeemail, False)
    End Sub

    Private Sub txtpassword_GotFocus(sender As Object, e As EventArgs) Handles txtpassword.GotFocus
        HandleFocus(shapepassword, True)
    End Sub

    Private Sub txtpassword_LostFocus(sender As Object, e As EventArgs) Handles txtpassword.LostFocus
        HandleFocus(shapepassword, False)
    End Sub
End Class
