Public Class Searchbook
    Dim obj As New Class1

    Private Sub na2_LostFocus(sender As Object, e As EventArgs)
        Dim dt As New DataTable

        dt = obj.inp("Select * from BOOKS where Bname = '" & na.Text & "'  ")


        id.Text = dt(0)(0)
        ed2.Text = dt(0)(2)
        ath2.Text = dt(0)(3)
        pub2.Text = dt(0)(4)
        amt2.Text = dt(0)(5)
        shf2.Text = dt(0)(6)
        isbn2.Text = dt(0)(7)
        pr2.Text = dt(0)(8)
    End Sub

    Private Sub Searchbook_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getids()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dt As New DataTable
        dt = obj.inp("Select * from BOOKS where Bname = '" & na.Text & "'  ")


        id.Text = dt(0)(0)
        ed2.Text = dt(0)(2)
        ath2.Text = dt(0)(3)
        pub2.Text = dt(0)(4)
        amt2.Text = dt(0)(5)
        shf2.Text = dt(0)(6)
        isbn2.Text = dt(0)(7)
        pr2.Text = dt(0)(8)
    End Sub

    Private Sub na_SelectedIndexChanged(sender As Object, e As EventArgs) Handles na.SelectedIndexChanged
        Dim dt As New DataTable
        dt = obj.inp("Select * from BOOKS where Bname = '" & na.Text & "'  ")


        id.Text = dt(0)(0)
        ed2.Text = dt(0)(2)
        ath2.Text = dt(0)(3)
        pub2.Text = dt(0)(4)
        amt2.Text = dt(0)(5)
        shf2.Text = dt(0)(6)
        isbn2.Text = dt(0)(7)
        pr2.Text = dt(0)(8)
    End Sub

    Private Function rfs()
        id.Clear()

        ed2.Clear()
        ath2.Clear()
        pub2.Clear()
        pr2.Clear()
        na.Text = ""
        shf2.Clear()
        isbn2.Clear()

    End Function

    Private Function getids()
        Dim obj As New Class1
        Dim dt2 As New DataTable

        dt2 = obj.inp("select Bname from BOOKS")

        For i = 0 To dt2.Rows.Count - 1
            na.Items.Add(dt2(i)(0))
        Next

        Dim dt As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt = obj.inp("Select Bname from BOOKS where Bname like '" & na.Text & "%'  ")

        For i = 0 To dt.Rows.Count - 1
            auto.Add(dt(i)(0))
        Next

        na.AutoCompleteCustomSource = auto

    End Function
End Class