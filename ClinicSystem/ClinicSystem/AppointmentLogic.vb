' Appointment operations. One table, but the rules around it are the ones
' worth keeping out of the form: a doctor sees one patient per slot, nothing
' moves into the past, and a patient only touches their own appointments.
' Rule violations are thrown as ApplicationException with a message that can
' be shown to the user as it is.
Module AppointmentLogic

    ' Everything a booking needs, so the form is not passing seven arguments.
    Public Class AppointmentDetails
        Public DoctorID As Integer
        Public AppointmentType As String
        Public ProcedureRequired As String
        Public OnDate As Date
        Public AtTime As String
        Public Reason As String
    End Class

    ' Books an appointment for a patient. Returns the new appointment id.
    Public Function BookAppointment(patientId As Integer, d As AppointmentDetails) As Integer
        CheckAppointment(0, patientId, d, True, "")

        BeginTransaction()
        Try
            Execute("INSERT INTO tblappointment (patientid, doctorid, appointmenttype, procedurereq, appointmentdate, appointmenttime, reason) " &
                    "VALUES (@pid, @doc, @type, @proc, @d, @t, @reason)",
                    P("@pid", patientId), P("@doc", d.DoctorID), P("@type", If(d.AppointmentType, "").Trim()),
                    P("@proc", If(d.ProcedureRequired, "").Trim()), P("@d", d.OnDate.ToString("yyyy-MM-dd")),
                    P("@t", If(d.AtTime, "").Trim()), P("@reason", If(d.Reason, "").Trim()))

            Dim appointmentId As Integer = GetLastInsertedID()
            LogActivity("Appointments", "Booked appointment", appointmentId)
            CommitTransaction()
            Return appointmentId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    ' Changes an existing appointment. originalDate is the date it already had:
    ' a past appointment can still be edited, but none may be moved into the past.
    Public Sub UpdateAppointment(appointmentId As Integer, patientId As Integer, d As AppointmentDetails, originalDate As String)
        CheckAppointment(appointmentId, patientId, d, False, originalDate)

        BeginTransaction()
        Try
            ' patientid in the WHERE keeps a patient from changing someone else's appointment.
            Dim changed As Integer = Execute("UPDATE tblappointment SET appointmenttype = @type, procedurereq = @proc, " &
                    "appointmentdate = @d, appointmenttime = @t, reason = @reason, doctorid = @doc " &
                    "WHERE id = @id AND patientid = @pid",
                    P("@type", If(d.AppointmentType, "").Trim()), P("@proc", If(d.ProcedureRequired, "").Trim()),
                    P("@d", d.OnDate.ToString("yyyy-MM-dd")), P("@t", If(d.AtTime, "").Trim()),
                    P("@reason", If(d.Reason, "").Trim()), P("@doc", d.DoctorID),
                    P("@id", appointmentId), P("@pid", patientId))

            LogActivity("Appointments", "Updated appointment", appointmentId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Cancels an appointment. Only the patient who booked it can.
    Public Sub DeleteAppointment(appointmentId As Integer, patientId As Integer)
        If CInt(GetValue("SELECT COUNT(*) FROM tblappointment WHERE id = @id AND patientid = @pid",
                         P("@id", appointmentId), P("@pid", patientId))) = 0 Then
            Throw New ApplicationException("That appointment is not yours, or it has already been cancelled.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM tblappointment WHERE id = @id AND patientid = @pid",
                    P("@id", appointmentId), P("@pid", patientId))
            LogActivity("Appointments", "Cancelled appointment", appointmentId)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' Everything that has to be true of an appointment, booked or edited.
    Private Sub CheckAppointment(appointmentId As Integer, patientId As Integer, d As AppointmentDetails,
                                 adding As Boolean, originalDate As String)
        If If(d.AppointmentType, "").Trim() = "" OrElse If(d.ProcedureRequired, "").Trim() = "" OrElse
           If(d.AtTime, "").Trim() = "" OrElse If(d.Reason, "").Trim() = "" Then
            Throw New ApplicationException("Fill in the type, procedure, time and reason.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM tbldoctor WHERE id = @id", P("@id", d.DoctorID))) = 0 Then
            Throw New ApplicationException("Pick a doctor for this appointment.")
        End If

        ' A past appointment can still be edited, but no appointment may be
        ' moved into the past.
        If d.OnDate < Today AndAlso (adding OrElse d.OnDate.ToString("yyyy-MM-dd") <> originalDate) Then
            Throw New ApplicationException("The appointment date cannot be in the past.")
        End If

        If Not adding Then
            If CInt(GetValue("SELECT COUNT(*) FROM tblappointment WHERE id = @id AND patientid = @pid",
                             P("@id", appointmentId), P("@pid", patientId))) = 0 Then
                Throw New ApplicationException("That appointment is not yours, or it has already been cancelled.")
            End If
        End If

        ' A doctor can only see one patient per time slot.
        Dim taken As Integer = CInt(GetValue("SELECT COUNT(*) FROM tblappointment " &
                                             "WHERE doctorid = @doc AND appointmentdate = @d AND appointmenttime = @t AND id <> @id",
                                             P("@doc", d.DoctorID), P("@d", d.OnDate.ToString("yyyy-MM-dd")),
                                             P("@t", If(d.AtTime, "").Trim()), P("@id", If(adding, -1, appointmentId))))
        If taken > 0 Then
            Dim doctor As Object = GetValue("SELECT docname FROM tbldoctor WHERE id = @id", P("@id", d.DoctorID))
            Throw New ApplicationException(If(doctor Is Nothing OrElse IsDBNull(doctor), "That doctor", doctor.ToString()) &
                                           " already has an appointment at " & d.AtTime.Trim() & " on " &
                                           d.OnDate.ToString("yyyy-MM-dd") & ". Please choose another time.")
        End If
    End Sub

End Module
