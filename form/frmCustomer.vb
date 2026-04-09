Public Class frmCustomer

    Private selectedCustomerId As Guid = Guid.Empty
    Private Sub frmCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = FormBorderStyle.None
        LoadCustomers()
    End Sub

    Private Sub LoadCustomers()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetAll(Of Customer)()
            dgvCustomers.DataSource = list

            FormatCustomersGrid()
            dgvCustomers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách khách hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If selectedCustomerId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn khách hàng để cập nhật")
                Return
            End If

            If String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Vui lòng nhập tên khách hàng")
                Return
            End If

            Dim customer As New Customer()
            customer.Id = selectedCustomerId
            customer.Name = txtName.Text.Trim()
            customer.Phone = txtPhone.Text.Trim()
            customer.Email = txtEmail.Text.Trim()
            customer.Address = txtAddress.Text.Trim()
            customer.Created_At = DateTime.Now
            customer.is_deleted = False

            Dim repo As New Repository()
            repo.Update(Of Customer)(customer, selectedCustomerId)

            MessageBox.Show("Cập nhật thành công")
            LoadCustomers()

        Catch ex As Exception
            MessageBox.Show("Cập nhật thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim isValid As Boolean = True
        Try
            Label2.Text = ""
            Label3.Text = ""
            Label4.Text = ""
            Label5.Text = ""
            ' Validate required fields
            If String.IsNullOrWhiteSpace(txtName.Text) Then
                Label2.Text = "Vui lòng nhập tên khách hàng"
                isValid = False
            End If

            If String.IsNullOrWhiteSpace(txtPhone.Text) Then
                Label4.Text = "Vui lòng nhập số điện thoại khách hàng"
                isValid = False
            End If

            If String.IsNullOrWhiteSpace(txtEmail.Text) Then
                Label5.Text = "Vui lòng nhập email khách hàng"
                isValid = False
            End If

            If String.IsNullOrWhiteSpace(txtAddress.Text) Then
                Label3.Text = "Vui lòng nhập địa chỉ khách hàng"
                isValid = False
            End If

            If Not isValid Then Exit Sub
            ' Build customer entity from form inputs
            Dim customer As New Customer()
            customer.Id = Guid.NewGuid()
            customer.Name = txtName.Text.Trim()
            customer.Phone = txtPhone.Text.Trim()
            customer.Email = txtEmail.Text.Trim()
            customer.Address = txtAddress.Text.Trim()
            customer.Created_At = DateTime.Now
            customer.is_deleted = False

            ' Insert into database using repository
            Dim repo As New Repository()
            repo.Insert(Of Customer)(customer)

            MessageBox.Show("Thêm thành công")
            LoadCustomers()
            ClearInputs()
        Catch ex As Exception
            MessageBox.Show("Thêm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If selectedCustomerId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn khách hàng để xóa")
                Return
            End If

            Dim result = MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim repo As New Repository()
                repo.Delete(Of Customer)(selectedCustomerId)
                MessageBox.Show("Xóa thành công")
                ClearInputs()
                LoadCustomers()
            End If

        Catch ex As Exception
            MessageBox.Show("Xóa thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadCustomers()
        ClearInputs()
    End Sub

    Private Sub ClearInputs()
        selectedCustomerId = Guid.Empty
        txtName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtSearch.Clear()
    End Sub

    Private Sub dgvCustomers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCustomers.SelectionChanged
        If dgvCustomers.SelectedRows.Count = 0 Then
            Return
        End If

        Dim row = dgvCustomers.SelectedRows(0)
        If row Is Nothing Then
            Return
        End If

        ' Read Id if column exists
        Try
            If dgvCustomers.Columns.Contains("Id") Then
                Dim idx = dgvCustomers.Columns("Id").Index
                Dim idCell As DataGridViewCell = row.Cells(idx)
                If idCell IsNot Nothing AndAlso idCell.Value IsNot Nothing Then
                    Try
                        If TypeOf idCell.Value Is Guid Then
                            selectedCustomerId = CType(idCell.Value, Guid)
                        Else
                            selectedCustomerId = Guid.Parse(idCell.Value.ToString())
                        End If
                    Catch
                        selectedCustomerId = Guid.Empty
                    End Try
                Else
                    selectedCustomerId = Guid.Empty
                End If
            Else
                selectedCustomerId = Guid.Empty
            End If
        Catch
            selectedCustomerId = Guid.Empty
        End Try

        ' Populate fields from row if columns exist
        Try
            If dgvCustomers.Columns.Contains("Name") Then
                Dim idx = dgvCustomers.Columns("Name").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtName.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtName.Text = String.Empty
            End If

            If dgvCustomers.Columns.Contains("Phone") Then
                Dim idx = dgvCustomers.Columns("Phone").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtPhone.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtPhone.Text = String.Empty
            End If

            If dgvCustomers.Columns.Contains("Email") Then
                Dim idx = dgvCustomers.Columns("Email").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtEmail.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtEmail.Text = String.Empty
            End If

            If dgvCustomers.Columns.Contains("Address") Then
                Dim idx = dgvCustomers.Columns("Address").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtAddress.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtAddress.Text = String.Empty
            End If

        Catch
            ' ignore
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim key = txtSearch.Text.Trim()
            Dim repo As New Repository()

            If String.IsNullOrEmpty(key) Then
                LoadCustomers()
                Return
            End If

            Dim filters As New Dictionary(Of String, String)()
            filters.Add("Name", key)
            ' Search currently uses column names; adjust if needed

            Dim list = repo.Search(Of Customer)(filters)
            dgvCustomers.DataSource = list

            FormatCustomersGrid()
            dgvCustomers.ClearSelection()

        Catch ex As Exception
            MessageBox.Show("Tìm kiếm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dgvCustomers.ClearSelection()
        ClearInputs()
    End Sub

    Private Sub btnClearSelection_Click(sender As Object, e As EventArgs)
        dgvCustomers.ClearSelection()
        ClearInputs()
    End Sub

    Private Sub FormatCustomersGrid()
        Try
            If dgvCustomers.DataSource Is Nothing Then Return

            If dgvCustomers.Columns.Contains("Id") Then dgvCustomers.Columns("Id").Visible = False
            If dgvCustomers.Columns.Contains("is_deleted") Then dgvCustomers.Columns("is_deleted").Visible = False
            If dgvCustomers.Columns.Contains("Is_Deleted") Then dgvCustomers.Columns("Is_Deleted").Visible = False

            If dgvCustomers.Columns.Contains("Name") Then dgvCustomers.Columns("Name").HeaderText = "Tên khách hàng"
            If dgvCustomers.Columns.Contains("Phone") Then dgvCustomers.Columns("Phone").HeaderText = "Điện thoại"
            If dgvCustomers.Columns.Contains("Email") Then dgvCustomers.Columns("Email").HeaderText = "Email"
            If dgvCustomers.Columns.Contains("Address") Then dgvCustomers.Columns("Address").HeaderText = "Địa chỉ"
            If dgvCustomers.Columns.Contains("Created_At") Then dgvCustomers.Columns("Created_At").HeaderText = "Ngày tạo"
        Catch
            ' ignore
        End Try
    End Sub

    ' Draw colored rounded border for tblMain (#60A5FA)
    Private Sub tblMain_Paint(sender As Object, e As PaintEventArgs) Handles tblMain.Paint
        Try
            Dim g = e.Graphics
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias

            Dim r As New System.Drawing.Rectangle(1, 1, Math.Max(0, tblMain.Width - 3), Math.Max(0, tblMain.Height - 3))
            Dim borderColor As System.Drawing.Color = System.Drawing.Color.FromArgb(96, 165, 250) ' #60A5FA
            Dim radius As Integer = 8

            Using path As New System.Drawing.Drawing2D.GraphicsPath()
                path.AddArc(r.X, r.Y, radius, radius, 180, 90)
                path.AddArc(r.Right - radius, r.Y, radius, radius, 270, 90)
                path.AddArc(r.Right - radius, r.Bottom - radius, radius, radius, 0, 90)
                path.AddArc(r.X, r.Bottom - radius, radius, radius, 90, 90)
                path.CloseFigure()

                Using pen As New System.Drawing.Pen(borderColor, 0.5F)
                    pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
                    g.DrawPath(pen, path)
                End Using
            End Using
        Catch
            ' ignore painting errors
        End Try
    End Sub

    Private Sub tblMain_Resize(sender As Object, e As EventArgs) Handles tblMain.Resize
        tblMain.Invalidate()
    End Sub

    Private Sub tplRightRow2_Paint(sender As Object, e As PaintEventArgs) Handles tplRightRow2.Paint

    End Sub
End Class