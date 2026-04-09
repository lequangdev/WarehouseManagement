Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Partial Class frmProduct

    Private selectedProductId As Guid = Guid.Empty

    Private Sub frmProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategories()
        LoadProducts()
    End Sub

    Private Sub LoadCategories()
        Try
            Dim repo As New Repository()
            Dim categories = repo.GetAll(Of Product_Category)()
            cboNhomHang.DataSource = categories
            cboNhomHang.DisplayMember = "Name"
            cboNhomHang.ValueMember = "Id"
            cboNhomHang.SelectedIndex = -1

            ' Populate units (adjust as needed)
            cboDonVi.Items.Clear()
            cboDonVi.Items.AddRange(New String() {"Cái", "Chiếc", "Kg", "Hộp", "Thùng"})
            cboDonVi.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Không thể tải nhóm hàng: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadProducts()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetProductsWithCategoryName()
            dgvProduct.DataSource = list

            FormatProductsGrid()
            dgvProduct.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách hàng hóa: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            ' Basic validation
            If String.IsNullOrWhiteSpace(txtMaHang.Text) Then
                MessageBox.Show("Vui lòng nhập mã hàng")
                Return
            End If
            If String.IsNullOrWhiteSpace(txtTenHang.Text) Then
                MessageBox.Show("Vui lòng nhập tên hàng")
                Return
            End If

            Dim product As New Product()
            product.Id = Guid.NewGuid()
            product.Product_Code = txtMaHang.Text.Trim()
            product.Name = txtTenHang.Text.Trim()

            If cboNhomHang.SelectedValue IsNot Nothing Then
                Try
                    product.Category_Id = CType(cboNhomHang.SelectedValue, Guid)
                Catch
                    product.Category_Id = Guid.Empty
                End Try
            Else
                product.Category_Id = Guid.Empty
            End If

            product.Unit = If(cboDonVi.SelectedItem IsNot Nothing, cboDonVi.SelectedItem.ToString(), cboDonVi.Text)
            product.Created_At = DateTime.Now
            product.Is_Deleted = False

            Dim repo As New Repository()
            repo.Insert(Of Product)(product)

            MessageBox.Show("Thêm hàng hóa thành công")
            LoadProducts()
            ClearInputs()

        Catch ex As Exception
            MessageBox.Show("Thêm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCapNhat_Click(sender As Object, e As EventArgs) Handles btnCapNhat.Click
        Try
            If selectedProductId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn hàng hóa để cập nhật")
                Return
            End If

            If String.IsNullOrWhiteSpace(txtTenHang.Text) Then
                MessageBox.Show("Vui lòng nhập tên hàng")
                Return
            End If

            Dim product As New Product()
            product.Id = selectedProductId
            product.Product_Code = txtMaHang.Text.Trim()
            product.Name = txtTenHang.Text.Trim()

            If cboNhomHang.SelectedValue IsNot Nothing Then
                Try
                    product.Category_Id = CType(cboNhomHang.SelectedValue, Guid)
                Catch
                    product.Category_Id = Guid.Empty
                End Try
            Else
                product.Category_Id = Guid.Empty
            End If

            product.Unit = If(cboDonVi.SelectedItem IsNot Nothing, cboDonVi.SelectedItem.ToString(), cboDonVi.Text)
            product.Created_At = DateTime.Now
            product.Is_Deleted = False

            Dim repo As New Repository()
            repo.Update(Of Product)(product, selectedProductId)

            MessageBox.Show("Cập nhật thành công")
            LoadProducts()

        Catch ex As Exception
            MessageBox.Show("Cập nhật thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            If selectedProductId = Guid.Empty Then
                MessageBox.Show("Vui lòng chọn hàng hóa để xóa")
                Return
            End If

            Dim result = MessageBox.Show("Bạn có chắc muốn xóa hàng hóa này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Dim product As New Product()
                product.Id = selectedProductId
                product.Product_Code = txtMaHang.Text.Trim()
                product.Name = txtTenHang.Text.Trim()

                If cboNhomHang.SelectedValue IsNot Nothing Then
                    Try
                        product.Category_Id = CType(cboNhomHang.SelectedValue, Guid)
                    Catch
                        product.Category_Id = Guid.Empty
                    End Try
                Else
                    product.Category_Id = Guid.Empty
                End If

                product.Unit = If(cboDonVi.SelectedItem IsNot Nothing, cboDonVi.SelectedItem.ToString(), cboDonVi.Text)
                product.Created_At = DateTime.Now
                product.Is_Deleted = True

                Dim repo As New Repository()
                repo.Update(Of Product)(product, selectedProductId)
                MessageBox.Show("Xóa thành công")
                ClearInputs()
                LoadProducts()
            End If

        Catch ex As Exception
            MessageBox.Show("Xóa thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        ClearInputs()
        LoadProducts()
    End Sub

    Private Sub ClearInputs()
        selectedProductId = Guid.Empty
        txtMaHang.Clear()
        txtTenHang.Clear()
        If cboNhomHang.DataSource IsNot Nothing Then cboNhomHang.SelectedIndex = -1
        cboDonVi.SelectedIndex = -1
        txtSearch.Clear()
        ' clear new category inputs as well
        If txtCategoryName IsNot Nothing Then txtCategoryName.Clear()
        If txtCategoryDesc IsNot Nothing Then txtCategoryDesc.Clear()
    End Sub

    Private Sub dgvProduct_SelectionChanged(sender As Object, e As EventArgs) Handles dgvProduct.SelectionChanged
        If dgvProduct.SelectedRows.Count = 0 Then
            Return
        End If

        Dim row = dgvProduct.SelectedRows(0)
        If row Is Nothing Then
            Return
        End If

        ' Read Id
        Try
            If dgvProduct.Columns.Contains("Id") Then
                Dim idx = dgvProduct.Columns("Id").Index
                Dim idCell As DataGridViewCell = row.Cells(idx)
                If idCell IsNot Nothing AndAlso idCell.Value IsNot Nothing Then
                    Try
                        If TypeOf idCell.Value Is Guid Then
                            selectedProductId = CType(idCell.Value, Guid)
                        Else
                            selectedProductId = Guid.Parse(idCell.Value.ToString())
                        End If
                    Catch
                        selectedProductId = Guid.Empty
                    End Try
                Else
                    selectedProductId = Guid.Empty
                End If
            Else
                selectedProductId = Guid.Empty
            End If
        Catch
            selectedProductId = Guid.Empty
        End Try

        ' Populate fields
        Try
            If dgvProduct.Columns.Contains("Product_Code") Then
                Dim idx = dgvProduct.Columns("Product_Code").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtMaHang.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtMaHang.Text = String.Empty
            End If

            If dgvProduct.Columns.Contains("Name") Then
                Dim idx = dgvProduct.Columns("Name").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                txtTenHang.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                txtTenHang.Text = String.Empty
            End If

            If dgvProduct.Columns.Contains("Category_Id") Then
                Dim idx = dgvProduct.Columns("Category_Id").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                If c IsNot Nothing AndAlso c.Value IsNot Nothing Then
                    Try
                        Dim gid As Guid = Guid.Parse(c.Value.ToString())
                        If cboNhomHang.DataSource IsNot Nothing Then cboNhomHang.SelectedValue = gid
                    Catch
                        ' ignore
                    End Try
                Else
                    If cboNhomHang.DataSource IsNot Nothing Then cboNhomHang.SelectedIndex = -1
                End If
            Else
                If cboNhomHang.DataSource IsNot Nothing Then cboNhomHang.SelectedIndex = -1
            End If

            If dgvProduct.Columns.Contains("Unit") Then
                Dim idx = dgvProduct.Columns("Unit").Index
                Dim c As DataGridViewCell = row.Cells(idx)
                cboDonVi.Text = If(c IsNot Nothing AndAlso c.Value IsNot Nothing, c.Value.ToString(), String.Empty)
            Else
                cboDonVi.Text = String.Empty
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
                LoadProducts()
                Return
            End If

            Dim list = repo.SearchProductsWithCategoryName(key)
            dgvProduct.DataSource = list

            FormatProductsGrid()
            dgvProduct.ClearSelection()

        Catch ex As Exception
            MessageBox.Show("Tìm kiếm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAddCategory_Click(sender As Object, e As EventArgs) Handles btnAddCategory.Click
        Try
            If String.IsNullOrWhiteSpace(txtCategoryName.Text) Then
                MessageBox.Show("Vui lòng nhập tên nhóm")
                Return
            End If

            Dim cat As New Product_Category()
            cat.Id = Guid.NewGuid()
            cat.Name = txtCategoryName.Text.Trim()
            cat.Description = txtCategoryDesc.Text.Trim()
            cat.Created_At = DateTime.Now

            Dim repo As New Repository()
            repo.Insert(Of Product_Category)(cat)

            MessageBox.Show("Thêm nhóm thành công")
            LoadCategories()

            ' select new category if available
            Try
                If cboNhomHang.DataSource IsNot Nothing Then
                    cboNhomHang.SelectedValue = cat.Id
                End If
            Catch
            End Try

            txtCategoryName.Clear()
            txtCategoryDesc.Clear()

        Catch ex As Exception
            MessageBox.Show("Thêm nhóm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub FormatProductsGrid()
        Try
            If dgvProduct.DataSource Is Nothing Then Return

            If dgvProduct.Columns.Contains("Id") Then dgvProduct.Columns("Id").Visible = False
            If dgvProduct.Columns.Contains("Is_Deleted") Then dgvProduct.Columns("Is_Deleted").Visible = False
            If dgvProduct.Columns.Contains("is_deleted") Then dgvProduct.Columns("is_deleted").Visible = False

            If dgvProduct.Columns.Contains("Product_Code") Then dgvProduct.Columns("Product_Code").HeaderText = "Mã hàng"
            If dgvProduct.Columns.Contains("Name") Then dgvProduct.Columns("Name").HeaderText = "Tên hàng"
            If dgvProduct.Columns.Contains("Category_Id") Then dgvProduct.Columns("Category_Id").Visible = False
            If dgvProduct.Columns.Contains("CategoryName") Then
                dgvProduct.Columns("CategoryName").HeaderText = "Nhóm"
                dgvProduct.Columns("CategoryName").Visible = True
            End If
            If dgvProduct.Columns.Contains("Unit") Then dgvProduct.Columns("Unit").HeaderText = "Đơn vị"
            If dgvProduct.Columns.Contains("Import_Price") Then dgvProduct.Columns("Import_Price").HeaderText = "Giá nhập"
            If dgvProduct.Columns.Contains("Export_Price") Then dgvProduct.Columns("Export_Price").HeaderText = "Giá xuất"
            If dgvProduct.Columns.Contains("Created_At") Then dgvProduct.Columns("Created_At").HeaderText = "Ngày tạo"
        Catch
            ' ignore
        End Try
    End Sub

    ' Draw colored rounded border for tblMain (#334155)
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

                ' Use a thin pen (0.5 px) for subtle border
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

    Private Sub cboNhomHang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboNhomHang.SelectedIndexChanged

    End Sub

    Private Sub btnClearSelection_Click(sender As Object, e As EventArgs) Handles btnClearSelection.Click
        dgvProduct.ClearSelection()
        ClearInputs()
    End Sub

End Class