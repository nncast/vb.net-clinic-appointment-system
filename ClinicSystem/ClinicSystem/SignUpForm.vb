Imports Sash.UI.Controls

Public Class SignUpForm

    Private Sub SignUpForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
    End Sub

    Public Sub clearfields()
        For Each box As SashField In {txtfname, txtlname, txtdob, txtphonenum, txtstreet, txtbarangay, txtcity, txtprovince, txtemail, txtpassword}
            box.Text = ""
            box.ErrorText = ""
        Next
        cmbsex.SelectedIndex = -1
        cmbsex.ErrorText = ""
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnregister.Click
        Dim street As String = txtstreet.Text.Trim()
        Dim barangay As String = txtbarangay.Text.Trim()
        Dim city As String = txtcity.Text.Trim()
        Dim province As String = txtprovince.Text.Trim()
        Dim email As String = txtemail.Text.Trim()
        Dim password As String = txtpassword.Text.Trim()

        If Not SashField.AllFilled(txtfname, txtlname, cmbsex, txtdob, txtphonenum, txtstreet, txtbarangay, txtcity, txtprovince, txtemail, txtpassword) Then Exit Sub

        If PhoneNumber(txtphonenum.Text) = "" Then
            txtphonenum.Refuse("Enter 11 digits")
            Exit Sub
        End If

        If Not IsValidEmail(email) Then
            txtemail.Refuse("Not a full email address")
            Exit Sub
        End If

        If password.Length < MinPasswordLength Then
            txtpassword.Refuse("At least " & MinPasswordLength & " characters")
            Exit Sub
        End If

        Dim d As New PatientLogic.PatientDetails With {
            .FirstName = txtfname.Text.Trim(),
            .LastName = txtlname.Text.Trim(),
            .DateOfBirth = txtdob.Value.Value,
            .Sex = cmbsex.SelectedItem.ToString(),
            .Phone = PhoneNumber(txtphonenum.Text),
            .Email = email,
            .Password = password,
            .Street = street,
            .Barangay = barangay,
            .City = city,
            .Province = province
        }

        Try
            PatientLogic.SavePatient(0, d)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Cannot Register")
            Exit Sub
        Catch ex As Exception
            MsgBox("Registration failed: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        MsgBox("Registration successful!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Success")
        clearfields()
        Me.Hide()
        LoginForm.Show()
    End Sub

    Private Sub lbllogin_Click(sender As Object, e As EventArgs) Handles lbllogin.Click
        If MsgBox("Are you sure you want to cancel signing up?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel Signup") = MsgBoxResult.Yes Then
            Me.Hide()
            LoginForm.Show()
            clearfields()
        End If
    End Sub

    ' Closing sign-up goes back to the (hidden) login form instead of leaving
    ' the program running with no window.
    Private Sub SignUpForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            Me.Hide()
            LoginForm.Show()
        End If
    End Sub
End Class
