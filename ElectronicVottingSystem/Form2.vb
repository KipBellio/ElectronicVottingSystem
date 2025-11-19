Public Class frmLanding

    ' -----------------------------
    ' Landing Form Buttons
    ' -----------------------------

    ' Open About form
    Private Sub btnAbout_Click(sender As Object, e As EventArgs) Handles btnAbout.Click
        If Not frmAbout.Visible Then
            frmAbout.Show()    ' Show About form
            Me.Hide()          ' Hide Landing form
        End If
    End Sub

    ' Open Contact form
    Private Sub btnContact_Click(sender As Object, e As EventArgs) Handles btnContact.Click
        If Not frmContact.Visible Then
            frmContact.Show()  ' Show Contact form
            Me.Hide()          ' Hide Landing form
        End If
    End Sub

    ' Open Login form
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Not frmLogin.Visible Then
            frmLogin.Show()    ' Show Login form
            Me.Hide()          ' Hide Landing form
        End If
    End Sub

    ' Open Registration form
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If Not frmRegister.Visible Then
            frmRegister.Show()  ' Show Register form
            Me.Hide()           ' Hide Landing form
        End If
    End Sub

    Private Sub frmLanding_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class