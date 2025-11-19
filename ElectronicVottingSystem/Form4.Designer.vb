<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAbout
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblAbout = New System.Windows.Forms.Label()
        Me.lblAbout2 = New System.Windows.Forms.Label()
        Me.lblAbout1 = New System.Windows.Forms.Label()
        Me.lblAbout3 = New System.Windows.Forms.Label()
        Me.lblAbout4 = New System.Windows.Forms.Label()
        Me.lblAbout5 = New System.Windows.Forms.Label()
        Me.lblAbout6 = New System.Windows.Forms.Label()
        Me.btnBackAbout = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblAbout
        '
        Me.lblAbout.AutoSize = True
        Me.lblAbout.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAbout.Location = New System.Drawing.Point(58, 33)
        Me.lblAbout.Name = "lblAbout"
        Me.lblAbout.Size = New System.Drawing.Size(339, 25)
        Me.lblAbout.TabIndex = 0
        Me.lblAbout.Text = "ABOUT KCAU VOTING SYSTEM"
        '
        'lblAbout2
        '
        Me.lblAbout2.AutoSize = True
        Me.lblAbout2.Location = New System.Drawing.Point(109, 102)
        Me.lblAbout2.Name = "lblAbout2"
        Me.lblAbout2.Size = New System.Drawing.Size(226, 16)
        Me.lblAbout2.TabIndex = 1
        Me.lblAbout2.Text = "- A simple intergrated voting platform."
        '
        'lblAbout1
        '
        Me.lblAbout1.AutoSize = True
        Me.lblAbout1.Location = New System.Drawing.Point(109, 143)
        Me.lblAbout1.Name = "lblAbout1"
        Me.lblAbout1.Size = New System.Drawing.Size(215, 16)
        Me.lblAbout1.TabIndex = 2
        Me.lblAbout1.Text = "- Designed for students on session."
        '
        'lblAbout3
        '
        Me.lblAbout3.AutoSize = True
        Me.lblAbout3.Location = New System.Drawing.Point(109, 183)
        Me.lblAbout3.Name = "lblAbout3"
        Me.lblAbout3.Size = New System.Drawing.Size(172, 16)
        Me.lblAbout3.TabIndex = 3
        Me.lblAbout3.Text = "- Register with your Reg No."
        '
        'lblAbout4
        '
        Me.lblAbout4.AutoSize = True
        Me.lblAbout4.Location = New System.Drawing.Point(109, 221)
        Me.lblAbout4.Name = "lblAbout4"
        Me.lblAbout4.Size = New System.Drawing.Size(158, 16)
        Me.lblAbout4.TabIndex = 4
        Me.lblAbout4.Text = "- Login with set password."
        '
        'lblAbout5
        '
        Me.lblAbout5.AutoSize = True
        Me.lblAbout5.Location = New System.Drawing.Point(109, 261)
        Me.lblAbout5.Name = "lblAbout5"
        Me.lblAbout5.Size = New System.Drawing.Size(99, 16)
        Me.lblAbout5.TabIndex = 5
        Me.lblAbout5.Text = "- Cast your vote"
        '
        'lblAbout6
        '
        Me.lblAbout6.AutoSize = True
        Me.lblAbout6.Location = New System.Drawing.Point(109, 298)
        Me.lblAbout6.Name = "lblAbout6"
        Me.lblAbout6.Size = New System.Drawing.Size(55, 16)
        Me.lblAbout6.TabIndex = 6
        Me.lblAbout6.Text = "- Logout"
        '
        'btnBackAbout
        '
        Me.btnBackAbout.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackAbout.Location = New System.Drawing.Point(63, 374)
        Me.btnBackAbout.Name = "btnBackAbout"
        Me.btnBackAbout.Size = New System.Drawing.Size(101, 35)
        Me.btnBackAbout.TabIndex = 7
        Me.btnBackAbout.Text = "Back"
        Me.btnBackAbout.UseVisualStyleBackColor = True
        '
        'frmAbout
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1004, 670)
        Me.Controls.Add(Me.btnBackAbout)
        Me.Controls.Add(Me.lblAbout6)
        Me.Controls.Add(Me.lblAbout5)
        Me.Controls.Add(Me.lblAbout4)
        Me.Controls.Add(Me.lblAbout3)
        Me.Controls.Add(Me.lblAbout1)
        Me.Controls.Add(Me.lblAbout2)
        Me.Controls.Add(Me.lblAbout)
        Me.Name = "frmAbout"
        Me.Text = "About Form"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblAbout As Label
    Friend WithEvents lblAbout2 As Label
    Friend WithEvents lblAbout1 As Label
    Friend WithEvents lblAbout3 As Label
    Friend WithEvents lblAbout4 As Label
    Friend WithEvents lblAbout5 As Label
    Friend WithEvents lblAbout6 As Label
    Friend WithEvents btnBackAbout As Button

    Private Sub frmAbout_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBackAbout.Click

    End Sub
End Class
