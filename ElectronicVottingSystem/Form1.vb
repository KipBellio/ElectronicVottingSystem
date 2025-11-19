Public Class frmLogin

    ' Login Button
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Example TextBoxes: txtRegNo, txtPassword

        ' ------------------------
        ' 1. Validate Inputs
        ' ------------------------
        If txtRegNo.Text = "" OrElse txtPassword.Text = "" Then
            MessageBox.Show("Please enter registration number and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' ------------------------
        ' 2. Verify Credentials
        ' ------------------------
        ' Replace this with your actual database or list verification logic
        ' Example: If CheckLogin(txtRegNo.Text, txtPassword.Text) Then ...
        Dim loginSuccess As Boolean = True  ' Temporary placeholder for demo

        If loginSuccess Then
            ' ------------------------
            ' 3. Navigate to Voting form
            ' ------------------------
            frmVoting.Show()   ' Open Voting form
            Me.Hide()          ' Hide Login form
        Else
            MessageBox.Show("Invalid registration number or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' Back Button to Landing form
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        frmLanding.Show()
    End Sub

End Class