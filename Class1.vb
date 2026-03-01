Imports System.Data.SqlClient
Imports System.Text.RegularExpressions

Public Class Class1

    Dim con As New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" & Application.StartupPath & "\LMS_vb.mdf;Integrated Security=True;Connect Timeout=30")

    Public Function out(ByRef cmd As String)
        Dim cd As SqlCommand = New SqlCommand(cmd, con)
        Dim adp As New SqlDataAdapter(cd)

        Dim dt As New DataTable
        adp.Fill(dt)


    End Function

    Public Function inp(ByRef cmd As String) As DataTable
        Dim cd As SqlCommand = New SqlCommand(cmd, con)
        Dim adp As New SqlDataAdapter(cd)

        Dim dt As New DataTable
        adp.Fill(dt)

        Return dt
    End Function

    Public Function isemail(ByRef x As String) As Boolean
        Dim c As Int16 = 0
        Dim c1 As Int16 = 0
        Dim a As Char

        For Each a In x
            If a = "@" Then
                c = c + 1
            End If

            If a = "." Then
                c1 = c1 + 1
            End If

        Next

        If c >= 1 And c1 = 1 Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Function isnum(ByVal con As String) As Boolean
        If Regex.IsMatch(con, "^[0-9]") Then
            Return True
        Else
            Return False

        End If

    End Function

    Public Function iscon(ByVal con As String) As Boolean
        If con.Length = 10 And Regex.IsMatch(con, "^[0-9]") Then
            Return True
        Else
            Return False
        End If

    End Function

End Class
