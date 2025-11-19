Public Class frmRegister

    ' Button to go back to Landing
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Hide()
        frmLanding.Show()
    End Sub

    ' Register Button
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        ' Example TextBoxes: txtRegNo, txtFirstName, txtMiddleName, txtLastName, txtDepartment, txtPassword, txtConfirmPassword

        ' ------------------------
        ' 1. Validate Inputs
        ' ------------------------
        If txtRegNo.Text = "" OrElse txtFirstName.Text = "" OrElse txtLastName.Text = "" OrElse txtDepartment.Text = "" OrElse txtPassword.Text = "" OrElse txtConfirmPassword.Text = "" Then
            MessageBox.Show("Please fill in all required fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Optional: Check if RegNo already exists in your database or list
        ' If ExistsRegNo(txtRegNo.Text) Then
        '     MessageBox.Show("This registration number is already registered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        '     Exit Sub
        ' End If

        ' ------------------------
        ' 2. Save Registration
        ' ------------------------
        ' Example: If using a List(Of Voter) or database, insert the details here
        ' SaveVoter(txtRegNo.Text, txtFirstName.Text, txtMiddleName.Text, txtLastName.Text, txtDepartment.Text, txtPassword.Text)

        ' ------------------------
        ' 3. Inform user and navigate to login
        ' ------------------------
        MessageBox.Show("Registration successful! Please login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        frmLogin.Show()  ' Open Login form
        Me.Hide()        ' Hide Registration form
    End Sub

End Class