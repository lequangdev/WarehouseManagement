Public Class frmSuppliers

    Private selectedSupplierId As Guid = Guid.Empty

    Private Sub frmSuppliers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
        Me.FormBorderStyle = FormBorderStyle.None
    End Sub

    Private Sub LoadSuppliers()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetAll(Of Supplier)()
            dgvSuppliers.DataSource = list
            FormatSuppliersGrid()
            dgvSuppliers.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách nhà cung cấp: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            ' Basic validation
            If String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp")
                Return
            End If

            If String.IsNullOrWhiteSpace(txtPhone.Text) Then
                MessageBox.Show("Vui lòng nhập số điện thoại")
                Return
            End If

            If String.IsNullOrWhiteSpace(txtAddress.Text) Then
                MessageBox.Show("Vui lòng nhập địa chỉ")
                Return
            End If

            Dim supplier As New Supplier()
            supplier.Id = Guid.NewGuid()
            supplier.Name = txtName.Text.Trim()
            supplier.Phone = txtPhone.Text.Trim()
            supplier.Email = txtEmail.Text.Trim()
            supplier.Address = txtAddress.Text.Trim()
            supplier.Created_At = DateTime.Now
            supplier.Is_Deleted = False

            Dim repo As New Repository()
            repo.Insert(Of Supplier)(supplier)

            MessageBox.Show("Thêm nhà cung cấp thành công")
            LoadSuppliers()
            ClearInputs()

        Catch ex As Exception
            MessageBox.Show("Thêm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If selectedSupplierId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn nhà cung cấp để cập nhật")
                Return
            End If

            If String.IsNullOrWhiteSpace(txtName.Text) Then
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp")
                Return
            End If

            Dim supplier As New Supplier()
            supplier.Id = selectedSupplierId
            supplier.Name = txtName.Text.Trim()
            supplier.Phone = txtPhone.Text.Trim()
            supplier.Email = txtEmail.Text.Trim()
            supplier.Address = txtAddress.Text.Trim()
            supplier.Created_At = DateTime.Now
            supplier.Is_Deleted = False

            Dim repo As New Repository()
            repo.Update(Of Supplier)(supplier, selectedSupplierId)

            MessageBox.Show("Cập nhật thành công")
            LoadSuppliers()

        Catch ex As Exception
            MessageBox.Show("Cập nhật thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            If selectedSupplierId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa")
                Return
            End If

            Dim result = MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim repo As New Repository()
                repo.Delete(Of Supplier)(selectedSupplierId)
                MessageBox.Show("Xóa thành công")
                ClearInputs()
                LoadSuppliers()
            End If

        Catch ex As Exception
            MessageBox.Show("Xóa thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        ClearInputs()
        LoadSuppliers()
    End Sub

    Private Sub ClearInputs()
        selectedSupplierId = Guid.Empty
        txtName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtSearch.Clear()
    End Sub

    Private Sub dgvSuppliers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvSuppliers.SelectionChanged
        If dgvSuppliers.SelectedRows.Count = 0 Then
            Return
        End If

        Dim row = dgvSuppliers.SelectedRows(0)
        If row Is Nothing Then
            Return
        End If

        ' Read Id
        Try
            If dgvSuppliers.Columns.Contains("Id") Then
                Dim idx = dgvSuppliers.Columns("Id").Index
                Dim idCell As DataGridViewCell = row.Cells(idx)
                If idCell IsNot Nothing AndAlso idCell.Value IsNot Nothing Then
                    Try
                        If TypeOf idCell.Value Is Guid Then
                            selectedSupplierId = CType(idCell.Value, Guid)
                        Else
                            selectedSupplierId = Guid.Parse(idCell.Value.ToString())
                        End If
                    Catch
                        selectedSupplierId = Guid.Empty
                    End Try
                Else
                    selectedSupplierId = Guid.Empty
                End If
            Else
                selectedSupplierId = Guid.Empty
            End If
        Catch
            selectedSupplierId = Guid.Empty
        End Try

        ' Populate fields
        Try
            If dgvSuppliers.Columns.Contains("Name") Then
                Dim idx = dgvSuppliers.Columns("Name").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtName.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtName.Text = String.Empty
            End If

            If dgvSuppliers.Columns.Contains("Phone") Then
                Dim idx = dgvSuppliers.Columns("Phone").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtPhone.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtPhone.Text = String.Empty
            End If

            If dgvSuppliers.Columns.Contains("Email") Then
                Dim idx = dgvSuppliers.Columns("Email").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtEmail.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtEmail.Text = String.Empty
            End If

            If dgvSuppliers.Columns.Contains("Address") Then
                Dim idx = dgvSuppliers.Columns("Address").Index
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
                LoadSuppliers()
                Return
            End If

            Dim filters As New Dictionary(Of String, String)()
            filters.Add("Name", key)

            Dim list = repo.Search(Of Supplier)(filters)
            dgvSuppliers.DataSource = list
            FormatSuppliersGrid()
            dgvSuppliers.ClearSelection()

        Catch ex As Exception
            MessageBox.Show("Tìm kiếm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub FormatSuppliersGrid()
        Try
            If dgvSuppliers.DataSource Is Nothing Then Return

            If dgvSuppliers.Columns.Contains("Id") Then dgvSuppliers.Columns("Id").Visible = False
            If dgvSuppliers.Columns.Contains("Is_Deleted") Then dgvSuppliers.Columns("Is_Deleted").Visible = False
            If dgvSuppliers.Columns.Contains("is_deleted") Then dgvSuppliers.Columns("is_deleted").Visible = False

            If dgvSuppliers.Columns.Contains("Name") Then dgvSuppliers.Columns("Name").HeaderText = "Tên nhà cung cấp"
            If dgvSuppliers.Columns.Contains("Phone") Then dgvSuppliers.Columns("Phone").HeaderText = "Điện thoại"
            If dgvSuppliers.Columns.Contains("Email") Then dgvSuppliers.Columns("Email").HeaderText = "Email"
            If dgvSuppliers.Columns.Contains("Address") Then dgvSuppliers.Columns("Address").HeaderText = "Địa chỉ"
            If dgvSuppliers.Columns.Contains("Created_At") Then dgvSuppliers.Columns("Created_At").HeaderText = "Ngày tạo"
        Catch
            ' ignore
        End Try
    End Sub

    Private Sub tblMain_Paint(sender As Object, e As PaintEventArgs) Handles tblMain.Paint

    End Sub

    Private Sub btnClearSelection_Click(sender As Object, e As EventArgs) Handles btnClearSelection.Click
        dgvSuppliers.ClearSelection()
        ClearInputs()
    End Sub
End Class