Public Class Search_member
    Dim obj As New Class1


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dt As New DataTable

        dt = obj.inp("Select * from Members where MEmber_id = '" & id.Text & "'  ")

        If dt.Rows.Count > 0 Then
            na.Text = dt(0)(1)
            con.Text = dt(0)(3)
            email.Text = dt(0)(4)
            dob.Value = Convert.ToDateTime(dt(0)(2))
            fine.Text = dt(0)(5)
        End If

    End Sub

    Private Sub Search_member_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getids()

    End Sub

    Private Sub id_LostFocus(sender As Object, e As EventArgs)
        Dim dt As New DataTable

        dt = obj.inp("Select * from Members where MEmber_id = '" & id.Text & "'  ")
        If dt.Rows.Count > 0 Then
            na.Text = dt(0)(1)
            con.Text = dt(0)(3)
            email.Text = dt(0)(4)
            dob.Value = Convert.ToDateTime(dt(0)(2))
            fine.Text = dt(0)(5)
        End If

    End Sub



    Private Sub id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles id.SelectedIndexChanged
        Dim dt As New DataTable

        dt = obj.inp("Select * from Members where MEmber_id = '" & id.Text & "'  ")
        If dt.Rows.Count > 0 Then
            na.Text = dt(0)(1)
            con.Text = dt(0)(3)
            email.Text = dt(0)(4)
            dob.Value = Convert.ToDateTime(dt(0)(2))
            fine.Text = dt(0)(5)
        End If
    End Sub

    Private Function getids()
        Dim dt As New DataTable
        Dim dt2 As New DataTable

        dt2 = obj.inp("select * from Members")

        For i = 0 To dt2.Rows.Count - 1
            id.Items.Add(dt2(i)(0))
        Next

        Dim auto As New AutoCompleteStringCollection

        dt = obj.inp("Select MEmber_id from Members where MEmber_id like '" & id.Text & "%'  ")

        For i = 0 To dt.Rows.Count - 1
            auto.Add(dt(i)(0))
        Next

        id.AutoCompleteCustomSource = auto
    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        rfs()
    End Sub

    Private Function rfs()
        id.Text = ""

        fine.Clear()
        na.Clear()
        con.Clear()
        email.Clear()

    End Function
End Class