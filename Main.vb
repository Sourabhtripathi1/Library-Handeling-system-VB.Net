Public Class Main

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Addbook.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Addmem.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Editmem.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Hide()
        Login.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Editbook.Show()

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click

        issue_book.Show()

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Return_book.Show()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Report_menu.Show()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Pay_fine.Show()

    End Sub

    Private Sub AddBooksToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddBooksToolStripMenuItem.Click
        Addbook.Show()

    End Sub

    Private Sub EditBooksToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditBooksToolStripMenuItem.Click
        Editbook.Show()

    End Sub

    Private Sub AddMemberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddMemberToolStripMenuItem.Click
        Addmem.Show()

    End Sub

    Private Sub EditMemberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditMemberToolStripMenuItem.Click
        Editmem.Show()

    End Sub

    Private Sub IssueBookToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles IssueBookToolStripMenuItem.Click
        issue_book.Show()

    End Sub

    Private Sub REturnBooksToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles REturnBooksToolStripMenuItem.Click
        Return_book.Show()

    End Sub

    Private Sub PayFineToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PayFineToolStripMenuItem.Click
        Pay_fine.Show()

    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Login.Show()

    End Sub

    Private Sub ExittToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExittToolStripMenuItem.Click
        Application.Exit()


    End Sub

    Private Sub SearchMemberToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SearchMemberToolStripMenuItem.Click
        Search_member.Show()

    End Sub

    Private Sub SearchBookRecordToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SearchBookRecordToolStripMenuItem.Click
        Searchbook.Show()

    End Sub


End Class