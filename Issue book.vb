Imports System.Data.SqlClient

Public Class issue_book
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Main.Show()

    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        getmids()

        getbids()

        DateTimePicker2.Value = DateTimePicker1.Value.AddDays(7).ToShortDateString
    End Sub

    Private Sub mid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mid.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.inp("select * from Members where MEmber_id = '" + mid.SelectedItem.ToString + "'  ")

        mna2.Text = dt(0)(1)

        mna.Text = dt(0)(1)
        con.Text = dt(0)(3)
        email.Text = dt(0)(4)
        dob.Value = dt(0)(2)

        Dim fin As Integer = dt(0)(5)

        If fin >= 100 Then
            MessageBox.Show("Member is defaulter.Please clear the olderf record")
            mrfs()

        End If
    End Sub

    Private Sub bid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles bna.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.inp("select * from BOOKS where Bname = '" + bna.SelectedItem.ToString + "'    ")

        bid.Text = dt(0)(1)
        ed.Text = dt(0)(2)
        at.Text = dt(0)(3)
        pub.Text = dt(0)(4)
        shf.Text = dt(0)(6)
        isbn.Text = dt(0)(7)
        pr.Text = dt(0)(8)

        Dim amt As Integer = Convert.ToInt16(dt(0)(5))

        If amt <= 0 Then
            MessageBox.Show("Stock of book is insufficient to issue")
            brfs()

        End If


    End Sub

    Private Function brfs()
        bna.Text = ""
        bid.Clear()
        ed.Clear()
        at.Clear()
        pub.Clear()
        pr.Clear()
        shf.Clear()
        isbn.Clear()

    End Function

    Private Function mrfs()
        mid.Text = ""
        mna.Clear()
        con.Clear()
        email.Clear()
        mna2.Clear()
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        brfs()
        mrfs()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1
        Dim dt As New DataTable


        dt = obj.inp("select *  from ISSUED_BOOKS where Member_id = '" + mid.SelectedItem.ToString + "'   ")


        If dt.Rows.Count > 3 Then
            MessageBox.Show("issue limit reached")
        Else
            issue()

        End If

        brfs()
        mrfs()

    End Sub

    Private Function issue()
        Dim obj As New Class1

        Dim n As Integer = newSno()

        obj.out("Insert into ISSUED_BOOKS values(" & n & ",'" + mid.SelectedItem.ToString + "','" + bna.SelectedItem.ToString + "','" + mna.Text + "','" + DateTimePicker1.Value.ToShortDateString() + "','" + DateTimePicker2.Value.ToShortDateString() + "','" + bid.Text + "') ")

        updamt()

    End Function

    Public Function newSno()
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.inp("select * from ISSUED_BOOKS")

        Dim n As Integer = 1

        If dt.Rows.Count = 0 Then
            n = 1
        Else
            For i = 0 To dt.Rows.Count - 1

                If n <> Convert.ToInt16(dt(i)(0)) Then
                    Exit For
                End If
                n = n + 1
            Next
        End If

        Return n
    End Function

    Public Function updamt()
        Dim obj As New Class1
        Dim dt2 As New DataTable
        dt2 = obj.inp("Select Availability from BOOKS where Bname = '" + bna.SelectedItem.ToString + "'")

        Dim x As Int16 = dt2(0)(0)
        x = x - 1

        obj.out("update BOOKS set Availability=" & x & " where Bname = '" + bna.SelectedItem.ToString + "'  ")

    End Function

    Public Function checkfine()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim n As Int32 = 0

        dt = obj.inp("select * from Members where MEmber_id = '" + mid.SelectedItem.ToString + "'  ")

        n = Convert.ToInt32(dt(0)(5))

        If n > 100 Then
            Return 0
        Else
            Return 1

        End If

    End Function

    Private Function getbids()
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select Bname from BOOKS")

        For i = 0 To dt.Rows.Count - 1
            bna.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt2 = obj.inp("Select Bname from BOOKS where Bname like '" & bna.Text & "%'  ")

        For i = 0 To dt2.Rows.Count - 1
            auto.Add(dt2(i)(0))
        Next

        bna.AutoCompleteCustomSource = auto
    End Function

    Private Function getmids()
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select MEmber_id  from Members")

        For i = 0 To dt.Rows.Count - 1
            mid.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt = obj.inp("Select MEmber_id from Members where MEmber_id like '" & mid.Text & "%'  ")

        For i = 0 To dt.Rows.Count - 1
            auto.Add(dt(i)(0))
        Next

        mid.AutoCompleteCustomSource = auto
    End Function

End Class