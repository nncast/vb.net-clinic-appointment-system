Imports MySql.Data.MySqlClient

Module Globals
    Public loggedinpatientid As Integer
    Public loggedinadminid As Integer

    ' What was typed, as 0000-000-0000 whether or not the dashes were typed, or ""
    ' when it is not eleven digits.
    Public Function PhoneNumber(typed As String) As String
        Dim digits As String = typed.Replace("-", "").Replace(" ", "")
        If Not digits Like "###########" Then Return ""
        Return digits.Substring(0, 4) & "-" & digits.Substring(4, 3) & "-" & digits.Substring(7)
    End Function

    ' True for an address like name@example.com (the email is the patient's login).
    Public Function IsValidEmail(email As String) As Boolean
        If email.Contains(" ") OrElse Not email.Contains("@") Then Return False
        Try
            Return New Net.Mail.MailAddress(email).Address = email
        Catch ex As FormatException
            Return False
        End Try
    End Function

    ' Replaces a plain-text password left over from before hashing with its hash.
    Public Sub UpgradeLegacyPassword(table As String, id As Integer, password As String, stored As String)
        If NeedsRehash(stored) Then
            SetQuery("UPDATE " & table & " SET password = @p WHERE id = @id", P("@p", HashPassword(password)), P("@id", id))
        End If
    End Sub

    ' ---- Activity log ------------------------------------------------------
    '
    ' Every save, edit and delete that goes through the logic modules writes
    ' one line here, naming who did it. Two kinds of people sign in (admins in
    ' tbladmin, patients in tblpatient), so the actor is stored as a role and
    ' an id rather than one foreign key.

    ' "Admin" or "Patient" for whoever is signed in, "System" when nobody is.
    Public Function CurrentActorRole() As String
        If loggedinadminid <> 0 Then Return "Admin"
        If loggedinpatientid <> 0 Then Return "Patient"
        Return "System"
    End Function

    Public Function CurrentActorID() As Integer
        If loggedinadminid <> 0 Then Return loggedinadminid
        Return loggedinpatientid
    End Function

    ' Writes one line to the trail. Called from inside the logic modules'
    ' transactions, so it joins whichever transaction is open.
    Public Sub LogActivity(moduleName As String, action As String, recordId As Integer)
        If Not EnsureActivityLogTable() Then Return

        Const sql As String = "INSERT INTO tblactivitylog (actorrole, actorid, module, action, recordid) " &
                              "VALUES (@role, @actor, @m, @a, @r)"
        Dim actor As Integer = CurrentActorID()
        Dim args As MySqlParameter() = {P("@role", CurrentActorRole()),
                                        P("@actor", If(actor = 0, DBNull.Value, CType(actor, Object))),
                                        P("@m", Truncate(moduleName, 100)), P("@a", Truncate(action, 100)),
                                        P("@r", recordId)}

        Try
            If InTransaction() Then
                Execute(sql, args)
            Else
                SetQuery(sql, args)
            End If
        Catch
            ' A trail nobody can write is not worth failing a booking over.
        End Try
    End Sub

    Private Function Truncate(value As String, length As Integer) As String
        If value Is Nothing Then Return ""
        If value.Length <= length Then Return value
        Return value.Substring(0, length)
    End Function

    ' Creates the table on an install that predates it, the same way the app
    ' already copes with a missing tbladmin.
    Private activityLogChecked As Boolean = False
    Private activityLogExists As Boolean = False

    Public Function EnsureActivityLogTable() As Boolean
        If activityLogChecked Then Return activityLogExists

        Try
            Dim present As Integer = CInt(GetValue("SELECT COUNT(*) FROM information_schema.tables " &
                                                   "WHERE table_schema = DATABASE() AND table_name = 'tblactivitylog'"))
            If present = 0 Then
                SetQuery("CREATE TABLE tblactivitylog (" &
                         "id INT UNSIGNED NOT NULL AUTO_INCREMENT, " &
                         "actorrole VARCHAR(20) NOT NULL DEFAULT 'System', " &
                         "actorid INT NULL, " &
                         "module VARCHAR(100) NOT NULL, " &
                         "action VARCHAR(100) NOT NULL, " &
                         "recordid INT NULL, " &
                         "loggedat DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, " &
                         "PRIMARY KEY (id), KEY idx_activitylog_loggedat (loggedat)" &
                         ") ENGINE=InnoDB")
            End If
            activityLogExists = True
        Catch
            activityLogExists = False
        End Try

        activityLogChecked = True
        Return activityLogExists
    End Function

End Module
