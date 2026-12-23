Imports Sash.UI.Controls

Public Class LoginForm
    Private adminTableExists As Boolean = True

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppIcon.Hook()
        Connect()

        ' Databases created before v0.1.1 have no admin table yet (see database/upgrade-v0.1.1.sql).
        adminTableExists = CInt(GetValue("SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = 'tbladmin'")) > 0

        ' Pressing Enter logs in.
        Me.AcceptButton = btnlogin
    End Sub

    Public Sub clearfields()
        txtemail.Text = ""
        txtpassword.Text = ""
        txtemail.ErrorText = ""
        txtpassword.ErrorText = ""
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim login As String = txtemail.Text.Trim()
        Dim password As String = txtpassword.Text.Trim()

        If Not SashField.AllFilled(txtemail, txtpassword) Then Exit Sub

        ' Admin accounts are stored (hashed) in tbladmin instead of being hard-coded.
        If adminTableExists Then
            GetQuery("SELECT id, password FROM tbladmin WHERE username = @u", "tbladmin", P("@u", login))
            If ds.Tables("tbladmin").Rows.Count > 0 Then
                Dim admin As DataRow = ds.Tables("tbladmin").Rows(0)
                If VerifyPassword(password, admin("password").ToString()) Then
                    UpgradeLegacyPassword("tbladmin", CInt(admin("id")), password, admin("password").ToString())
                    ' The activity log records who acted, so remember which admin this is.
                    loggedinadminid = CInt(admin("id"))
                    loggedinpatientid = 0
                    clearfields()
                    Me.Hide()
                    PatientForm.Show()
                    ' Load only runs the first time, so reload to include patients who signed up since.
                    PatientForm.fill()
                    Exit Sub
                End If
            End If
        ElseIf login.Equals("admin", StringComparison.OrdinalIgnoreCase) Then
            MsgBox("This database has no admin account table yet. Import database/upgrade-v0.1.1.sql, then log in again.", MsgBoxStyle.Exclamation, "Database Upgrade Needed")
            Exit Sub
        End If

        GetQuery("SELECT id, password FROM tblpatient WHERE email = @e", "tblpatient", P("@e", login))

        If ds.Tables("tblpatient").Rows.Count > 0 AndAlso VerifyPassword(password, ds.Tables("tblpatient").Rows(0)("password").ToString()) Then
            Dim patient As DataRow = ds.Tables("tblpatient").Rows(0)
            Dim patientid As Integer = CInt(patient("id"))
            UpgradeLegacyPassword("tblpatient", patientid, password, patient("password").ToString())
            loggedinpatientid = patientid
            loggedinadminid = 0

            MsgBox("Login successful!", MsgBoxStyle.Information, "Welcome")
            clearfields()
            Me.Hide()
            AppointmentForm.Show()
            AppointmentForm.fill()
        Else
            txtemail.Refuse("Incorrect email or password")
        End If

    End Sub

    ' Nothing worth keeping is lost by leaving the login form, so there is no confirmation.
    Private Sub lblsignup_Click(sender As Object, e As EventArgs) Handles lblsignup.Click
        clearfields()
        Me.Hide()
        SignUpForm.Show()
    End Sub
End Class
