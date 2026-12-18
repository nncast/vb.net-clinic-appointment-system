' Read-only view of the activity log. Two kinds of people sign in, so each
' line names its actor by role and id, resolved to a name where the account
' still exists.
Public Class ActivityLogForm

    Private Sub ActivityLogForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fill()
    End Sub

    Public Sub fill()
        If Not EnsureActivityLogTable() Then
            logview.Items.Clear()
            Return
        End If

        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT l.id, l.actorrole, l.actorid, l.module, l.action, l.recordid, l.loggedat, " &
                              "CONCAT(p.fname, ' ', p.lname) AS patientname, a.username AS adminname " &
                              "FROM tblactivitylog l " &
                              "LEFT JOIN tblpatient p ON l.actorrole = 'Patient' AND l.actorid = p.id " &
                              "LEFT JOIN tbladmin a ON l.actorrole = 'Admin' AND l.actorid = a.id "
        If search <> "" Then
            query &= "WHERE l.module LIKE @s OR l.action LIKE @s OR l.actorrole LIKE @s " &
                     "OR l.loggedat LIKE @s OR CONCAT(p.fname, ' ', p.lname) LIKE @s OR a.username LIKE @s "
        End If
        query &= "ORDER BY l.loggedat DESC, l.id DESC"

        GetQuery(query, "tblactivitylog", P("@s", "%" & search & "%"))
        logview.Items.Clear()

        For Each row As DataRow In ds.Tables("tblactivitylog").Rows
            Dim item = logview.Items.Add(row("id").ToString())
            With item.SubItems
                .Add(WhoActed(row))
                .Add(row("module").ToString())
                .Add(row("action").ToString())
                .Add(If(IsDBNull(row("recordid")), "N/A", "#" & row("recordid").ToString()))
                .Add(Convert.ToDateTime(row("loggedat")).ToString("yyyy-MM-dd HH:mm:ss"))
            End With
        Next
    End Sub

    ' The role always survives; the name only as long as the account does.
    Private Function WhoActed(row As DataRow) As String
        Dim role As String = row("actorrole").ToString()
        If role = "System" Then Return "System"

        Dim name As Object = If(role = "Admin", row("adminname"), row("patientname"))
        If name Is Nothing OrElse IsDBNull(name) OrElse name.ToString().Trim() = "" Then
            Return role & " (account removed)"
        End If
        Return role & ": " & name.ToString()
    End Function

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

End Class
