Public Class frmContact

    ' Back button returns to Landing form
    Private Sub btnBackContact_Click(sender As Object, e As EventArgs) Handles btnBackContact.Click
        Me.Hide()         ' Hide Contact form
        frmLanding.Show() ' Show the existing Landing form instance
    End Sub

End Class