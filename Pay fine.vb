Public Class Pay_fine
    Private Sub id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles id.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select * from Members where MEmber_id='" + id.SelectedItem.ToString + "'   ")

        Dim a As Integer = id.SelectedIndex

        na.Text = dt.Rows(0)(1).ToString
        con.Text = dt(0)(3)
        email.Text = dt(0)(4)
        fine.Text = dt(0)(5)

        amt.Enabled = True

    End Sub

    Private Function getids()
        Dim obj As New Class1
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        rfs()
    End Sub

    Private Sub Pay_fine_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getids()

    End Sub


    Private Function rfs()
        id.Text = ""
        fine.Clear()
        amt.Clear()

        na.Clear()
        con.Clear()
        email.Clear()

    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim n As Int16 = fine.Text
        Dim m As Int16 = amt.Text

        Dim r As Int16 = n - m

        Dim obj As New Class1

        obj.out("Update Members set  fine=" & r & " where MEmber_id='" + id.SelectedItem.ToString + "'   ")

        MessageBox.Show("Fine paid" + vbNewLine + vbNewLine + "Remaining Fine is : " + r.ToString)

        rfs()

    End Sub


End Class