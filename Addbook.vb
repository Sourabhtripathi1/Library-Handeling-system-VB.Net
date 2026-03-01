Imports System.Data
Imports System.Data.SqlClient

Public Class Addbook


    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim obj As New Class1
        Dim X As Integer
        Dim dt As New DataTable

        dt = obj.inp("Select Books_id from BOOKS")

        X = dt.Rows.Count + 1

        id.Text = Convert.ToString(X)

        l1.Hide()
        l2.Hide()

        GroupBox1.Hide()
        GroupBox2.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        rfs()
    End Sub

    Private Function rfs()
        Dim obj As New Class1
        Dim X As Integer
        Dim dt As New DataTable

        dt = obj.inp("Select Books_id from BOOKS")

        X = dt.Rows.Count + 1

        id.Text = Convert.ToString(X)

        na.Clear()
        ed.Clear()
        at.Clear()
        pub.Clear()
        pr.Clear()
        amt.Clear()
        shf.Clear()
        isbn.Clear()

    End Function

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Main.Show()

    End Sub

    Private Sub upd_Click(sender As Object, e As EventArgs) Handles upd.Click
        Dim obj As New Class1
        Dim ch As New DialogResult

        Dim dt As New DataTable
        dt = obj.inp("Select Availability from BOOKS where  Books_id = '" + id2.SelectedItem.ToString + "'  ")
        Dim n As Int16 = dt(0)(0)

        ch = MessageBox.Show("Are you confirm to add " + amt2.Text + " Books to database", "Confirm", MessageBoxButtons.YesNo)

        If ch = DialogResult.Yes Then

            MessageBox.Show(amt2.Text + "  books are added")

            n = n + Convert.ToInt32(amt2.Text)

            obj.out("update BOOKS set Availability=" & n & " where  Books_id = '" + id2.SelectedItem.ToString + "'  ")

        Else
            amt2.Clear()
        End If

    End Sub

    Private Sub addb_Click(sender As Object, e As EventArgs) Handles addb.Click
        setcolor()
        Dim obj As New Class1
        If (valid1() = True) Then
            obj.out("insert into BOOKS values(" & id.Text & ",'" & na.Text & "'," & ed.Text & ",'" & at.Text & "','" & pub.Text & "'," & amt.Text & ",'" & shf.Text & "'," & isbn.Text & "," & pr.Text & ") ")
            MessageBox.Show("Record added")
            rfs()
        Else
            MessageBox.Show("Invalid Entries")
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        l1.Show()
        l2.Hide()

        id2.Items.Clear()

        GroupBox1.Show()
        GroupBox2.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        id2.Items.Clear()

        Dim obj As New Class1
        Dim dt2 As New DataTable

        dt2 = obj.inp("select Books_id from BOOKS")

        For i = 0 To dt2.Rows.Count - 1
            id2.Items.Add(dt2(i)(0))
        Next


        l2.Show()
        l1.Hide()
        GroupBox1.Hide()
        GroupBox2.Show()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles id2.SelectedIndexChanged
        Dim obj As New Class1
        Dim dt As New DataTable
        dt = obj.inp("select * from BOOKS where Books_id = '" + id2.SelectedItem.ToString + "'    ")

        na2.Text = dt(0)(1)
        ed2.Text = dt(0)(2)
        ath2.Text = dt(0)(3)
        pub2.Text = dt(0)(4)
        amt2.Text = dt(0)(5)
        shf2.Text = dt(0)(6)
        isbn2.Text = dt(0)(7)
        pr2.Text = dt(0)(8)
    End Sub

    Private Function valid1() As Boolean
        Dim c As Int16 = 0



    End Function
    Public Function setcolor()
        na.BackColor = Color.White
        ed.BackColor = Color.White
        at.BackColor = Color.White
        pub.BackColor = Color.White
        pr.BackColor = Color.White
        amt.BackColor = Color.White
        shf.BackColor = Color.White
        isbn.BackColor = Color.White
    End Function

    Private Sub na_Leave(sender As Object, e As EventArgs) Handles na.Leave
        If na.Text.Length = 0 Then
            na.BackColor = Color.Red
            addb.Enabled = False
        End If
    End Sub
    Private Sub ed_Enter(sender As Object, e As EventArgs) Handles ed.Enter
        ed.BackColor = Color.White
        addb.Enabled = True
    End Sub

    Private Sub na_Enter(sender As Object, e As EventArgs) Handles na.Enter
        na.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub isbn_enter(sender As Object, e As EventArgs) Handles isbn.Enter
        isbn.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub pr_enter(sender As Object, e As EventArgs) Handles pr.Enter
        pr.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub at_enter(sender As Object, e As EventArgs) Handles at.Enter
        at.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub pub_enter(sender As Object, e As EventArgs) Handles pub.Enter
        pub.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub amt_Enter(sender As Object, e As EventArgs) Handles amt.Enter
        amt.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub shf_Enter(sender As Object, e As EventArgs) Handles shf.Enter
        shf.BackColor = Color.White
        addb.Enabled = True

    End Sub

    Private Sub ed_Leave(sender As Object, e As EventArgs) Handles ed.Leave
        If ed.Text.Count = 0 Then
            ed.BackColor = Color.Red
            addb.Enabled = False
        End If
    End Sub

    Private Sub amt2_Leave(sender As Object, e As EventArgs) Handles amt2.Leave
        Dim obj As New Class1

        If amt2.Text.Length > 0 Then
            If obj.isnum(amt2.Text) = False Then
                amt2.BackColor = Color.Red
                addb.Enabled = False
            End If
        Else
            MessageBox.Show("Stock is empty")
            amt2.BackColor = Color.Red
        End If
    End Sub

    Private Sub amt2_Enter(sender As Object, e As EventArgs) Handles amt2.Enter
        amt2.BackColor = Color.White
        addb.Enabled = True
    End Sub
End Class