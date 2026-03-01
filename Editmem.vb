Imports System.Data.SqlClient

Public Class Editmem
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getids()

    End Sub

    Private Sub id_SelectedIndexChanged(sender As Object, e As EventArgs) Handles id.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable

        Button1.Enabled = True
        Button2.Enabled = True

        dt = obj.inp("select * from Members where MEmber_id='" + id.SelectedItem.ToString + "'   ")

        Dim a As Integer = id.SelectedIndex

        na.Text = dt.Rows(0)(1).ToString
        con.Text = dt(0)(3)
        email.Text = dt(0)(4)
        dob.Value = dt(0)(2)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Main.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim ch As DialogResult

        ch = MessageBox.Show("Are you sure to Update", "Confirm", MessageBoxButtons.YesNo)

        If ch = DialogResult.Yes Then
            obj.out("update Members set
                Contact=" + con.Text + ",
                Email='" + email.Text + "'
                where MEmber_id='" + id.SelectedItem.ToString + "'
                ")
            MessageBox.Show("Record Updated")
            rfs()


        End If
    End Sub

    Private Function rfs()
        id.Text = ""

        na.Clear()
        con.Clear()
        email.Clear()

    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        rfs()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim obj As New Class1
        Dim ch As DialogResult

        If ch = DialogResult.Yes Then
            obj.out("delete from Members  where MEmber_id='" + id.SelectedItem.ToString + "'")

            MessageBox.Show("Record Deleted")
            rfs()
            id.Items.Clear()
            getids()

        End If

    End Sub

    Private Function getids()
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select * from Members")

        For i = 0 To dt.Rows.Count - 1
            id.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt = obj.inp("Select MEmber_id from Members where MEmber_id like '" & id.Text & "%'  ")

        For i = 0 To dt.Rows.Count - 1
            auto.Add(dt(i)(0))
        Next

        id.AutoCompleteCustomSource = auto
    End Function



End Class