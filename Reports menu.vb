Public Class Report_menu
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        rfs()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim cr As New Issued_books_report

        dt = obj.inp("Select * from ISSUED_BOOKS")


        Issuedreport.Visible = True

        cr.SetDataSource(dt)
        CrystalReportViewer1.ReportSource = cr

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button3.Click
        rfs()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim cr2 As New Membersrpt

        dt = obj.inp("Select * from Members")


        membersreport.Visible = True

        cr2.SetDataSource(dt)
        CrystalReportViewer2.ReportSource = cr2
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button2.Click
        rfs()
        Dim obj As New Class1
        Dim dt As New DataTable
        Dim cr3 As New Booksrpt

        dt = obj.inp("Select * from BOOKS")


        booksreport.Visible = True

        cr3.SetDataSource(dt)
        CrystalReportViewer3.ReportSource = cr3
    End Sub

    Private Function rfs()
        membersreport.Visible = False
        booksreport.Visible = False
        Issuedreport.Visible = False

    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        rfs()
    End Sub

    Private Sub Report_menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        rfs()
    End Sub
End Class