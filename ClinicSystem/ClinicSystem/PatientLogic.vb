' Patient operations. A patient and their address are two tables that have to
' agree, so each operation here runs in a single transaction. Rule violations
' are thrown as ApplicationException with a message that can be shown to the
' user as it is; the forms only check their own controls before calling in.
Module PatientLogic

    ' Everything a save needs, so the form is not passing a dozen arguments.
    Public Class PatientDetails
        Public FirstName As String
        Public LastName As String
        Public DateOfBirth As Date
        Public Sex As String
        Public Phone As String
        Public Email As String
        Public Password As String      ' blank on an update keeps the current one
        Public Street As String
        Public Barangay As String
        Public City As String
        Public Province As String
    End Class

    ' Writes a patient with their address. Pass 0 as patientId to add. Returns
    ' the patient id, which is new when adding.
    Public Function SavePatient(patientId As Integer, d As PatientDetails) As Integer
        Dim adding As Boolean = patientId <= 0

        CheckPatient(patientId, d, adding)

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO tblpatient (fname, lname, dob, sex, phonenum, email, password) " &
                        "VALUES (@fname, @lname, @dob, @sex, @phone, @email, @password)",
                        P("@fname", d.FirstName.Trim()), P("@lname", d.LastName.Trim()),
                        P("@dob", d.DateOfBirth.ToString("yyyy-MM-dd")), P("@sex", If(d.Sex, "").Trim()),
                        P("@phone", If(d.Phone, "").Trim()), P("@email", d.Email.Trim()),
                        P("@password", HashPassword(d.Password)))
                patientId = GetLastInsertedID()
            Else
                Execute("UPDATE tblpatient SET fname = @fname, lname = @lname, dob = @dob, sex = @sex, " &
                        "phonenum = @phone, email = @email WHERE id = @id",
                        P("@fname", d.FirstName.Trim()), P("@lname", d.LastName.Trim()),
                        P("@dob", d.DateOfBirth.ToString("yyyy-MM-dd")), P("@sex", If(d.Sex, "").Trim()),
                        P("@phone", If(d.Phone, "").Trim()), P("@email", d.Email.Trim()), P("@id", patientId))

                ' A blank password box keeps the current password.
                If d.Password IsNot Nothing AndAlso d.Password <> "" Then
                    Execute("UPDATE tblpatient SET password = @password WHERE id = @id",
                            P("@password", HashPassword(d.Password)), P("@id", patientId))
                End If
            End If

            ' patientid is unique, so this inserts the address if it was missing
            ' and updates it otherwise.
            Execute("INSERT INTO tblpatientaddress (patientid, street, barangay, city, province) " &
                    "VALUES (@id, @street, @barangay, @city, @province) " &
                    "ON DUPLICATE KEY UPDATE street = VALUES(street), barangay = VALUES(barangay), " &
                    "city = VALUES(city), province = VALUES(province)",
                    P("@id", patientId), P("@street", If(d.Street, "").Trim()), P("@barangay", If(d.Barangay, "").Trim()),
                    P("@city", If(d.City, "").Trim()), P("@province", If(d.Province, "").Trim()))

            LogActivity("Patients", If(adding, "Added patient", "Updated patient"), patientId)
            CommitTransaction()
            Return patientId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Removes a patient. Their address and appointments go with them
    ' (ON DELETE CASCADE), which is why this is worth a line in the log.
    Public Sub DeletePatient(patientId As Integer)
        If CInt(GetValue("SELECT COUNT(*) FROM tblpatient WHERE id = @id", P("@id", patientId))) = 0 Then
            Throw New ApplicationException("That patient is no longer in the system.")
        End If

        Dim appointments As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblappointment WHERE patientid = @id",
                                                    P("@id", patientId)))

        BeginTransaction()
        Try
            Execute("DELETE FROM tblpatient WHERE id = @id", P("@id", patientId))
            LogActivity("Patients", "Deleted patient with " & appointments & " appointment(s)", patientId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Everything that has to be true of a patient, whoever is saving them.
    Private Sub CheckPatient(patientId As Integer, d As PatientDetails, adding As Boolean)
        If If(d.FirstName, "").Trim() = "" OrElse If(d.LastName, "").Trim() = "" Then
            Throw New ApplicationException("A first and last name are required.")
        End If
        If d.DateOfBirth > Today Then
            Throw New ApplicationException("A date of birth cannot be in the future.")
        End If
        If Not IsValidEmail(If(d.Email, "").Trim()) Then
            Throw New ApplicationException("Enter a valid email address, e.g. name@example.com.")
        End If
        If adding AndAlso If(d.Password, "") = "" Then
            Throw New ApplicationException("A password is required for a new patient.")
        End If
        If If(d.Password, "") <> "" AndAlso d.Password.Length < MinPasswordLength Then
            Throw New ApplicationException("The password must be at least " & MinPasswordLength & " characters.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM tblpatient WHERE email = @e AND id <> @id",
                         P("@e", d.Email.Trim()), P("@id", If(adding, -1, patientId)))) > 0 Then
            Throw New ApplicationException("Another patient already uses this email.")
        End If
    End Sub

End Module
