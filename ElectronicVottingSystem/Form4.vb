Public Class frmAbout

    ' Back button returns to Landing form
    Private Sub btnBackAbout_Click(sender As Object, e As EventArgs) Handles btnBackAbout.Click
        Me.Hide()         ' Hide About form
        frmLanding.Show() ' Show the existing Landing form instance
    End Sub

End Class