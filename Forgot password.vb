Public Class generate_pass

    Dim c As Int16 = 0
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim obj As New Class1
        Dim dt As New DataTable


        dt = obj.inp("Select * from Admin where Username='" & TextBox1.Text & "'  ")

        If dt.Rows.Count > 0 Then
            If TextBox2.Text = Convert.ToInt64(dt(0)(3)) And DateTimePicker1.Value.Date = Convert.ToDateTime(dt(0)(2)) Then
                Label4.Visible = True
                Label5.Visible = True

                TextBox3.Visible = True
                TextBox4.Visible = True

            Else
                MessageBox.Show("Invalid Credentials")
            End If
        Else
            MessageBox.Show("Invalid user ")
            c = c + 1
            TextBox1.Clear()
            TextBox2.Clear()

            If c > 3 Then
                MessageBox.Show("Change password attempt exceed" + vbNewLine + "Application is Closing")
                Application.Exit()

            End If
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1

        If TextBox3.Text = TextBox4.Text Then
            obj.out("Update Admin set Password='" & TextBox3.Text & "' where Username='" & TextBox1.Text & "'  ")
            MessageBox.Show("Password Updated")
            Login.Show()

            Me.Close()

        End If

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()
    End Sub
End Class