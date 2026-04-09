<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUserLogin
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
        Label1 = New Label()
        txtLoginName = New TextBox()
        txtLoginPass = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        btnLogin = New Button()
        panelLogin = New Panel()
        panelLogin.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(114, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(130, 30)
        Label1.TabIndex = 0
        Label1.Text = "Đăng Nhập"
        ' 
        ' txtLoginName
        ' 
        txtLoginName.BackColor = Color.FromArgb(CByte(18), CByte(40), CByte(90))
        txtLoginName.BorderStyle = BorderStyle.FixedSingle
        txtLoginName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoginName.ForeColor = Color.White
        txtLoginName.Location = New Point(30, 89)
        txtLoginName.Margin = New Padding(3, 2, 3, 2)
        txtLoginName.Multiline = True
        txtLoginName.Name = "txtLoginName"
        txtLoginName.PlaceholderText = "Tên đăng nhập"
        txtLoginName.Size = New Size(280, 36)
        txtLoginName.TabIndex = 1
        ' 
        ' txtLoginPass
        ' 
        txtLoginPass.BackColor = Color.FromArgb(CByte(18), CByte(40), CByte(90))
        txtLoginPass.BorderStyle = BorderStyle.FixedSingle
        txtLoginPass.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoginPass.ForeColor = Color.White
        txtLoginPass.Location = New Point(30, 152)
        txtLoginPass.Margin = New Padding(3, 2, 3, 2)
        txtLoginPass.Multiline = True
        txtLoginPass.Name = "txtLoginPass"
        txtLoginPass.PasswordChar = "*"c
        txtLoginPass.PlaceholderText = "Mật khẩu"
        txtLoginPass.Size = New Size(280, 36)
        txtLoginPass.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(188), CByte(255))
        Label2.Location = New Point(30, 72)
        Label2.Name = "Label2"
        Label2.Size = New Size(85, 15)
        Label2.TabIndex = 3
        Label2.Text = "Tên đăng nhập"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(188), CByte(255))
        Label3.Location = New Point(30, 134)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 15)
        Label3.TabIndex = 4
        Label3.Text = "Mật khẩu"
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(0), CByte(188), CByte(255))
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.FromArgb(CByte(4), CByte(9), CByte(30))
        btnLogin.Location = New Point(30, 202)
        btnLogin.Margin = New Padding(3, 2, 3, 2)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(280, 40)
        btnLogin.TabIndex = 5
        btnLogin.Text = "Đăng Nhập"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' panelLogin
        ' 
        panelLogin.BackColor = Color.FromArgb(CByte(8), CByte(18), CByte(50))
        panelLogin.BorderStyle = BorderStyle.FixedSingle
        panelLogin.Controls.Add(btnLogin)
        panelLogin.Controls.Add(Label3)
        panelLogin.Controls.Add(txtLoginPass)
        panelLogin.Controls.Add(Label2)
        panelLogin.Controls.Add(txtLoginName)
        panelLogin.Controls.Add(Label1)
        panelLogin.ForeColor = Color.White
        panelLogin.Location = New Point(175, 60)
        panelLogin.Name = "panelLogin"
        panelLogin.Padding = New Padding(30, 25, 30, 25)
        panelLogin.Size = New Size(350, 300)
        panelLogin.TabIndex = 0
        ' 
        ' frmUserLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(4), CByte(9), CByte(30))
        ClientSize = New Size(700, 440)
        Controls.Add(panelLogin)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(3, 2, 3, 2)
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmUserLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Đăng nhập"
        panelLogin.ResumeLayout(False)
        panelLogin.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtLoginName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnLogin As Button
    Protected WithEvents txtLoginPass As TextBox
    Friend WithEvents panelLogin As Panel
End Class
