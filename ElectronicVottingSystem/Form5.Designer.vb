<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmContact
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblPhone = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblContact = New System.Windows.Forms.Label()
        Me.btnBackContact = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblPhone
        '
        Me.lblPhone.AutoSize = True
        Me.lblPhone.Location = New System.Drawing.Point(39, 100)
        Me.lblPhone.Name = "lblPhone"
        Me.lblPhone.Size = New System.Drawing.Size(170, 16)
        Me.lblPhone.TabIndex = 0
        Me.lblPhone.Text = "Phone number: 0769567354"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(39, 140)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(228, 16)
        Me.lblEmail.TabIndex = 1
        Me.lblEmail.Text = "Email: 2405635@students.kcau.ac.ke"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(39, 182)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(241, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Address:  Kenya Power Lane - Ruaraka"
        '
        'lblContact
        '
        Me.lblContact.AutoSize = True
        Me.lblContact.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblContact.Location = New System.Drawing.Point(37, 47)
        Me.lblContact.Name = "lblContact"
        Me.lblContact.Size = New System.Drawing.Size(155, 25)
        Me.lblContact.TabIndex = 3
        Me.lblContact.Text = "CONTACT US"
        '
        'btnBackContact
        '
        Me.btnBackContact.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackContact.Location = New System.Drawing.Point(42, 237)
        Me.btnBackContact.Name = "btnBackContact"
        Me.btnBackContact.Size = New System.Drawing.Size(95, 37)
        Me.btnBackContact.TabIndex = 4
        Me.btnBackContact.Text = "Back"
        Me.btnBackContact.UseVisualStyleBackColor = True
        '
        'frmContact
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1079, 593)
        Me.Controls.Add(Me.btnBackContact)
        Me.Controls.Add(Me.lblContact)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.lblPhone)
        Me.Name = "frmContact"
        Me.Text = "Contact Form"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblPhone As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblContact As Label
    Friend WithEvents btnBackContact As Button

    Private Sub frmContact_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBackContact.Click

    End Sub
End Class
