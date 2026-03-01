Public Class Addmem
    Private Function uid()
        Dim rn As New Random
        Dim cx As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        Dim x As Int16 = rn.Next(0, cx.Length)
        Dim r As Char = cx(x)
        Dim s As Int32 = rn.Next(100, 1000)

        Dim sb As String = r + "-" + s.ToString
        Dim randomString As String = sb

        Return randomString
    End Function

    Private Function retcheckuid()
l:      Dim id As String = uid()
        Dim flag As Int16 = 0

        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("Select Member_id from Members")

        For i = 0 To dt.Rows.Count - 1
            If id = dt.Rows(0)(0) Then
                flag = 1
                Exit For
            End If
        Next

        If flag = 1 Then
            GoTo l
        End If

        Return id
    End Function
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        id.Text = retcheckuid().ToString()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        rfs()
    End Sub

    Private Function rfs()
        id.Text = retcheckuid.ToString()

        na.Clear()
        con.Clear()
        email.Clear()
        Button1.Enabled = True
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim obj As New Class1


        If (valid() = True) Then
            obj.out("insert into Members values('" & id.Text & "','" & na.Text & "','" + dob.Value.ToShortDateString() + "'," & con.Text & ",'" & email.Text & "'," & 0 & ")")
            MessageBox.Show("Member Added")
            rfs()

        End If

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Main.Show()

    End Sub

    Private Function valid() As Boolean
        Dim obj As New Class1

        Dim c As Int16 = 0

        If (obj.isemail(email.Text) = True) Then
            Return True
        Else
            Return False
        End If

    End Function
    Private Function setcol()
        email.BackColor = Color.White
        na.BackColor = Color.White
        con.BackColor = Color.White

    End Function

    Private Sub na_Enter(sender As Object, e As EventArgs) Handles na.Enter
        na.BackColor = Color.White
        Button1.Enabled = True
    End Sub

    Private Sub con_Enter(sender As Object, e As EventArgs) Handles con.Enter
        con.BackColor = Color.White
        Button1.Enabled = True
    End Sub

    Private Sub email_Enter(sender As Object, e As EventArgs) Handles email.Enter
        email.BackColor = Color.White
        Button1.Enabled = True
    End Sub

    Private Sub na_Leave(sender As Object, e As EventArgs) Handles na.Leave
        If na.Text.Length = 0 Then
            na.BackColor = Color.Red
            Button1.Enabled = False
        End If
    End Sub

    Private Sub con_Leave(sender As Object, e As EventArgs) Handles con.Leave
        Dim obj As New Class1
        If con.Text.Length > 0 Then
            If (obj.iscon(con.Text) = False) Then
                con.BackColor = Color.Red
                Button1.Enabled = False
            End If
        Else
            MessageBox.Show("Contact should consist 10 digits")
            Button1.Enabled = False
        End If
    End Sub
End Class