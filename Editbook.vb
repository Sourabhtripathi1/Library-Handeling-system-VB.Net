Public Class Editbook
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Main.Show()

    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getids()

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles na.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.inp("select * from BOOKS where Bname = '" + na.SelectedItem.ToString + "'    ")

        id.Text = dt(0)(1)
        ed.Text = dt(0)(2)
        at.Text = dt(0)(3)
        pub.Text = dt(0)(4)

        shf.Text = dt(0)(6)
        isbn.Text = dt(0)(7)
        pr.Text = dt(0)(8)

    End Sub

    Private Function rfs()
        na.Text = ""
        id.Clear()
        ed.Clear()
        at.Clear()
        pub.Clear()
        pr.Clear()

        shf.Clear()
        isbn.Clear()

    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim obj As New Class1
        Dim ch As DialogResult

        ch = MessageBox.Show("Are you Sure to update details", "Confirm", MessageBoxButtons.YesNo)
        If ch = DialogResult.Yes Then
            obj.out("update BOOKS set
                Shelf='" + shf.Text + "',
                Price=" + pr.Text + ",
                Publisher='" + pub.Text + "'
                where Bname='" + na.SelectedItem.ToString + "'
                ")
            rfs()
            MessageBox.Show("Record Updated")
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim ch As DialogResult

        ch = MessageBox.Show("Are you Sure to Delete record", "Confirm", MessageBoxButtons.YesNo)
        If ch = DialogResult.Yes Then
            obj.out("delete from BOOKS  where Bname='" + na.SelectedItem.ToString + "'")

            MessageBox.Show("Record Deleted")
            rfs()
            na.Items.Clear()
            getids()
        End If

    End Sub

    Private Function getids()
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select Bname from BOOKS")

        For i = 0 To dt.Rows.Count - 1
            na.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt2 = obj.inp("Select Bname from BOOKS where Bname like '" & na.Text & "%'  ")

        For i = 0 To dt2.Rows.Count - 1
            auto.Add(dt2(i)(0))
        Next

        na.AutoCompleteCustomSource = auto
    End Function
End Class