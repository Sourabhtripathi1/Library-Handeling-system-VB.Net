Imports System.Data.SqlClient

Public Class Login

    Dim check As Int16 = 0

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim fl As Integer = 0
        Dim dt As New DataTable

        If check < 4 Then
            dt = obj.inp("Select * from Admin")

            For i = 0 To dt.Rows.Count - 1

                If TextBox1.Text = dt(i)(0) And TextBox2.Text = dt(i)(1) Then
                    Main.Show()
                    fl = 1
                    TextBox1.Text = ""
                    TextBox2.Text = ""
                End If
            Next
            If fl = 0 Then
                MessageBox.Show("Invalid User or Password")
                check = check + 1
                TextBox1.Text = ""
                TextBox2.Text = ""

            End If
        Else
            MessageBox.Show("Login attempts exceed" + vbNewLine + "Application is Closing")
            Application.Exit()

        End If


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        generate_pass.Show()

    End Sub

End Class