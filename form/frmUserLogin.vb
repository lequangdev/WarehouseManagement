Imports System.Drawing.Drawing2D

Public Class frmUserLogin

    Private repo As New Repository

    Private Sub frmUserLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyRoundedStyles()
    End Sub

    Private Sub ApplyRoundedStyles()
        ' Không bo góc form/panel, chỉ giữ màu nền
        panelLogin.BackColor = Color.FromArgb(8, 18, 50)
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim username = txtLoginName.Text
        Dim password = txtLoginPass.Text

        Dim user = repo.Login(username, password)

        If user IsNot Nothing Then

            Session.CurrentUser = user

            Dim main As New MainForm
            main.Show()

            Me.Hide()

        Else
            MessageBox.Show("Sai tài khoản hoặc mật khẩu")

        End If

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub panelLogin_Paint(sender As Object, e As PaintEventArgs) Handles panelLogin.Paint

    End Sub
End Class