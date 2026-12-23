Imports Sash.UI.Controls

' Adding and editing a patient both happen here. The caller sets RecordID --
' 0 to add, a patient id to edit -- and reads the DialogResult: OK means the
' patient was written, anything else means nothing was.
Public Class DlgPatient
    ' 0 means a new patient.
    Public Property RecordID As Integer

    Private Sub DlgPatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtpassword.HintText = If(RecordID > 0, "Blank keeps the current one", "At least " & MinPasswordLength & " characters")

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
        txtpassword.Text = ""
    End Sub

    ' Only what this dialog can see: that the boxes are filled in and the date
    ' is a real one. Everything else is checked in PatientLogic.
    Private Function validfields(ByRef dob As Date) As Boolean
        If Not SashField.AllFilled(txtfname, txtlname, cmbsex, txtdob, txtstreet, txtbarangay, txtcity, txtprovince, txtphonenum, txtemail) Then Return False
        If RecordID = 0 AndAlso Not SashField.AllFilled(txtpassword) Then Return False
        If PhoneNumber(txtphonenum.Text) = "" Then Return txtphonenum.Refuse("Enter 11 digits")
        If Not IsValidEmail(txtemail.Text.Trim()) Then Return txtemail.Refuse("Enter one like name@example.com")
        Dim password As String = txtpassword.Text.Trim()
        If password <> "" AndAlso password.Length < MinPasswordLength Then Return txtpassword.Refuse("Use at least " & MinPasswordLength & " characters")
        dob = txtdob.Value.Value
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
            .Phone = PhoneNumber(txtphonenum.Text),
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
End Class
