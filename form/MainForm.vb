Public Class MainForm

    ' Colors used for active/inactive header buttons
    Private ReadOnly activeBack As Color = Color.FromArgb(96, 165, 250) ' light blue
    Private ReadOnly inactiveBack As Color = Color.FromArgb(30, 36, 50) ' dark

    Private Sub SetActiveButton(active As Button)
        Try
            Dim buttons As Button() = {btnProducts, btnSuppliers, btnCustomers, btnInventory, btnImport, btnExport, btnStatistics, BtnLogout}
            For Each b In buttons
                If b Is Nothing Then Continue For
                If b Is active Then
                    b.Tag = True
                Else
                    b.Tag = False
                End If
                b.Invalidate()
            Next
            ' repaint header background for glow effect
            If headerPanel IsNot Nothing Then headerPanel.Invalidate()
        Catch
            ' ignore errors
        End Try
    End Sub

    Private Sub CloseAllContentChildren()
        For Each c In contentPanel.Controls.OfType(Of Form)().ToArray()
            Try
                c.Close()
            Catch
            End Try
        Next
    End Sub

    Private Function OpenChildContent(Of T As Form)() As T
        ' If an instance of T already exists in contentPanel, bring to front
        For Each f In contentPanel.Controls.OfType(Of Form)()
            If TypeOf f Is T Then
                f.BringToFront()
                f.WindowState = FormWindowState.Normal
                f.Show()
                Return DirectCast(f, T)
            End If
        Next

        ' otherwise create new form and host inside contentPanel
        Dim instance As T = Activator.CreateInstance(Of T)()
        instance.TopLevel = False
        instance.FormBorderStyle = FormBorderStyle.None
        instance.Dock = DockStyle.Fill
        contentPanel.Controls.Add(instance)
        instance.Show()
        instance.BringToFront()
        Return instance
    End Function

    Private Sub menuHangHoa_Click(sender As Object, e As EventArgs) Handles menuHangHoa.Click, btnProducts.Click
        Dim f = OpenChildContent(Of frmProduct)()

        ' highlight button
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnProducts)
        End If
    End Sub

    Private Sub menuNhaCungCap_Click(sender As Object, e As EventArgs) Handles menuNhaCungCap.Click, btnSuppliers.Click
        Dim f = OpenChildContent(Of frmSuppliers)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnSuppliers)
        End If
    End Sub

    Private Sub menuKhachHang_Click(sender As Object, e As EventArgs) Handles menuKhachHang.Click, btnCustomers.Click
        Dim f = OpenChildContent(Of frmCustomer)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnCustomers)
        End If
    End Sub

    Private Sub menuTonKho_Click(sender As Object, e As EventArgs) Handles menuTonKho.Click, btnInventory.Click
        Dim f = OpenChildContent(Of frmInventory)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnInventory)
        End If
    End Sub

    Private Sub menuXuatKho_Click(sender As Object, e As EventArgs) Handles menuXuatKho.Click, btnExport.Click
        Dim f = OpenChildContent(Of frmExportOrder)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnExport)
        End If
    End Sub

    Private Sub menuNhapKho_Click(sender As Object, e As EventArgs) Handles menuNhapKho.Click, btnImport.Click
        Dim f = OpenChildContent(Of frmImportOrder)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnImport)
        End If
    End Sub

    Private Sub menuBaoCao_Click(sender As Object, e As EventArgs) Handles menuBaoCao.Click, btnStatistics.Click
        Dim f = OpenChildContent(Of frmStatistics)()
        If TypeOf sender Is Button Then
            SetActiveButton(DirectCast(sender, Button))
        Else
            SetActiveButton(btnStatistics)
        End If
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If Session.CurrentUser.role = "staff" Then

            'ẩn các chức năng admin -> ẩn các nút header tương ứng
            If btnProducts IsNot Nothing Then btnProducts.Visible = False
            If btnSuppliers IsNot Nothing Then btnSuppliers.Visible = False
            If btnCustomers IsNot Nothing Then btnCustomers.Visible = False
            If btnStatistics IsNot Nothing Then btnStatistics.Visible = False
        End If

        ' Style header and header buttons
        Try
            StyleHeader()
        Catch
        End Try

        ' Ensure contentPanel visible
        If contentPanel IsNot Nothing Then contentPanel.BringToFront()

        ' Automatically open the product form when MainForm starts
        Try
            Dim prod = OpenChildContent(Of frmProduct)()
            SetActiveButton(btnProducts)
        Catch
            ' ignore errors on startup
        End Try
    End Sub

    Private Sub MainForm_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If contentPanel IsNot Nothing Then contentPanel.Invalidate()
    End Sub

    Private Sub MainForm_MdiChildActivate(sender As Object, e As EventArgs) Handles Me.MdiChildActivate
        ' keep MDI handlers for compatibility but contentPanel hosts forms
    End Sub

    ' --- Styling helpers ---
    Private Sub StyleHeader()
        If headerPanel Is Nothing Then Return

        ' custom paint header gradient
        AddHandler headerPanel.Paint, AddressOf HeaderPanel_Paint
        AddHandler headerPanel.Resize, AddressOf HeaderPanel_Resize

        Dim buttons As Button() = {btnProducts, btnSuppliers, btnCustomers, btnInventory, btnImport, btnExport, btnStatistics, BtnLogout}
        For Each b In buttons
            If b Is Nothing Then Continue For
            b.FlatStyle = FlatStyle.Flat
            b.FlatAppearance.BorderSize = 0
            b.FlatAppearance.MouseDownBackColor = Color.Transparent
            b.FlatAppearance.MouseOverBackColor = Color.Transparent
            b.BackColor = Color.Transparent
            b.ForeColor = Color.White
            b.Font = New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold)
            b.Padding = New Padding(10, 6, 10, 6)
            b.Cursor = Cursors.Hand
            ' owner-draw
            AddHandler b.Paint, AddressOf DrawHeaderButton
            AddHandler b.Resize, AddressOf HeaderButton_Resize
        Next

        headerPanel.Padding = New Padding(16)
        AdjustHeaderButtonMargins()
        ' ensure header is top of controls so it remains visible
        headerPanel.BringToFront()
        ' ensure content panel is behind header
        If contentPanel IsNot Nothing Then contentPanel.SendToBack()
    End Sub

    Private Sub HeaderPanel_Paint(sender As Object, e As PaintEventArgs)
        Try
            Dim g = e.Graphics
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Dim rect = headerPanel.ClientRectangle

            ' dark gradient background
            Using brush As New Drawing.Drawing2D.LinearGradientBrush(rect, Color.FromArgb(15, 23, 42), Color.FromArgb(25, 35, 58), Drawing2D.LinearGradientMode.Horizontal)
                g.FillRectangle(brush, rect)
            End Using

            ' subtle rounded glow behind active button(s)
            For Each ctl In headerPanel.Controls
                Dim b = TryCast(ctl, Button)
                If b IsNot Nothing AndAlso b.Tag IsNot Nothing AndAlso CBool(b.Tag) = True Then
                    Dim br = b.Bounds
                    br.Inflate(6, 6)
                    Using glowBrush As New Drawing2D.LinearGradientBrush(br, Color.FromArgb(60, 96, 165, 250), Color.Transparent, Drawing2D.LinearGradientMode.Horizontal)
                        g.FillEllipse(glowBrush, br)
                    End Using
                End If
            Next
        Catch
        End Try
    End Sub

    Private Sub HeaderPanel_Resize(sender As Object, e As EventArgs)
        AdjustHeaderButtonMargins()
        headerPanel.Invalidate()
        If contentPanel IsNot Nothing Then contentPanel.Invalidate()
    End Sub

    Private Sub HeaderButton_Resize(sender As Object, e As EventArgs)
        Dim b = TryCast(sender, Button)
        If b IsNot Nothing Then
            b.Invalidate()
            AdjustHeaderButtonMargins()
        End If
    End Sub

    Private Sub DrawHeaderButton(sender As Object, e As PaintEventArgs)
        Dim b = TryCast(sender, Button)
        If b Is Nothing Then Return

        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim rect = b.ClientRectangle
        rect.Inflate(-2, -4)

        ' compute radius safely
        Dim inner As Integer = Math.Min(rect.Height, rect.Width) \ 2
        Dim radius As Integer = Math.Min(20, inner)

        Using path As New Drawing2D.GraphicsPath()
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90)
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90)
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90)
            path.CloseFigure()

            Dim active = (b.Tag IsNot Nothing AndAlso CBool(b.Tag) = True)

            If active Then
                Using brush As New Drawing2D.LinearGradientBrush(rect, Color.FromArgb(40, 110, 255), Color.FromArgb(85, 170, 255), Drawing2D.LinearGradientMode.Vertical)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(Color.FromArgb(140, 180, 255), 2)
                    g.DrawPath(pen, path)
                End Using
            Else
                ' inactive pill with subtle border and inner gradient
                Using brush As New Drawing2D.LinearGradientBrush(rect, Color.FromArgb(34, 41, 56), Color.FromArgb(24, 30, 45), Drawing2D.LinearGradientMode.Vertical)
                    g.FillPath(brush, path)
                End Using
                Using pen As New Pen(Color.FromArgb(80, 120, 180), 1)
                    g.DrawPath(pen, path)
                End Using
            End If

            ' draw text centered
            TextRenderer.DrawText(g, b.Text, b.Font, rect, b.ForeColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub AdjustHeaderButtonMargins()
        If headerPanel Is Nothing Then Return
        Dim buttons As Button() = {btnProducts, btnSuppliers, btnCustomers, btnInventory, btnImport, btnExport, btnStatistics, BtnLogout
        }
        Dim containerHeight As Integer = Math.Max(0, headerPanel.ClientSize.Height - headerPanel.Padding.Top - headerPanel.Padding.Bottom)
        For Each b In buttons
            If b Is Nothing Then Continue For
            Dim vert As Integer = Math.Max(0, (containerHeight - b.Height) \ 2)
            b.Margin = New Padding(6, vert, 6, vert)
        Next
    End Sub

    Private Sub BtnLogout_Click(sender As Object, e As EventArgs) Handles BtnLogout.Click
        If MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            ' Mở lại form login
            Dim login As New frmUserLogin()
            login.Show()

            ' Đóng form hiện tại (MainForm)
            Me.Close()
        End If
    End Sub
End Class