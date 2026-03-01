Public Class Return_book
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Main.Show()
        Me.Close()

    End Sub

    Private Sub mid_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mid.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select * from ISSUED_BOOKS where Member_id='" + mid.SelectedItem.ToString + "'  ")

        If dt.Rows.Count > 0 Then
            If dt.Rows.Count = 1 Then
                bna.Enabled = False
                mna.Text = dt(0)(3)
                bna.Text = dt(0)(6)
                bid.Text = dt(0)(2)
                DateTimePicker1.Value = dt(0)(4)
                DateTimePicker2.Value = dt(0)(5)
            Else
                mna.Text = dt(0)(3)
                bna.Enabled = True
                clrbid()
                loadbid()
            End If
        Else
            MessageBox.Show("Record not found")
        End If

    End Sub

    Private Sub bna_SelectedIndexChanged(sender As Object, e As EventArgs) Handles bna.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select * from ISSUED_BOOKS where Member_id='" + mid.SelectedItem.ToString + "' and Bookna ='" + bna.SelectedItem.ToString + "' ")

        bid.Text = dt(0)(2)
        DateTimePicker1.Value = dt(0)(4)
        DateTimePicker2.Value = dt(0)(5)


    End Sub

    Private Sub Return_book_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadmid()


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim obj As New Class1

        add_fine()

        obj.out("delete from ISSUED_BOOKS where Member_id='" + mid.Text.ToString + "' and Bookna='" + bna.Text.ToString + "'  ")
        incamt()
        MessageBox.Show("Book returned")
        rfs()

        clrbid()
        clrmid()

        loadmid()


    End Sub

    Public Function rfs()
        mid.Text = ""
        bna.Text = ""

        mid.Items.Clear()
        mna.Clear()
        bna.Items.Clear()
        bid.Clear()

        loadmid()

    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        rfs()
    End Sub

    Public Function loadmid()

        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select distinct Member_id  from ISSUED_BOOKS")

        For i = 0 To dt.Rows.Count - 1
            mid.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt = obj.inp("Select Member_id from ISSUED_BOOKS where Member_id like '" & mid.Text & "%'  ")

        For i = 0 To dt.Rows.Count - 1
            auto.Add(dt(i)(0))
        Next

        mid.AutoCompleteCustomSource = auto
    End Function

    Public Function loadbid()
        Dim obj As New Class1
        Dim dt As New DataTable

        dt = obj.inp("select Bookna from ISSUED_BOOKS where Member_id='" + mid.Text.ToString + "' ")

        For i = 0 To dt.Rows.Count - 1
            bna.Items.Add(dt(i)(0))
        Next

        Dim dt2 As New DataTable
        Dim auto As New AutoCompleteStringCollection

        dt2 = obj.inp("Select Bookna from ISSUED_BOOKS where Member_id='" + mid.Text.ToString + "' and Bookna like '" & bna.Text.ToString & "&' ")

        For i = 0 To dt2.Rows.Count - 1
            auto.Add(dt2(i)(0))
        Next

        bna.AutoCompleteCustomSource = auto
    End Function

    Public Function clrmid()
        mid.Items.Clear()
    End Function

    Public Function clrbid()
        bna.Items.Clear()
    End Function

    Public Function add_fine()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim n As Int32 = 0

        If DateTimePicker2.Value.Date < DateTimePicker3.Value.Date Then
            dt = obj.inp("select * from Members where MEmber_id='" + mid.SelectedItem.ToString + "'  ")
        n = Convert.ToInt32(dt(0)(5))
            n = add(n)
            obj.out("Update Members set fine='" & n & "' where MEmber_id='" + mid.Text.ToString + "'      ")

            MessageBox.Show("Last date of Return is expired " + vbNewLine + "Fine of Rs.50  is generated")


        End If
    End Function

    Public Function add(ByRef s As Int32)
        Return s + 50
    End Function

    Public Function incamt()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim n As Int16

        dt = obj.inp("select Availability from BOOKS where Bname = '" + bna.SelectedItem.ToString + "'    ")

        n = Convert.ToInt16(dt(0)(0))
        n = n + 1

        obj.out("update BOOKS set Availability=" & n & " where  Bname = '" + bna.SelectedItem.ToString + "'  ")


    End Function

End Class