Imports System.Linq

Public Class frmInventory

    Private Sub frmInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProductsIntoCombo()
        LoadInventory()
    End Sub

    Private Sub LoadProductsIntoCombo()
        Try
            Dim repo As New Repository()
            Dim products = repo.GetAll(Of Product)()
            cboAdjProduct.DataSource = products
            cboAdjProduct.DisplayMember = "Name"
            cboAdjProduct.ValueMember = "Id"
            cboAdjProduct.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadInventory(Optional productFilter As List(Of Guid) = Nothing)
        Try
            Dim repo As New Repository()
            Dim inventories = repo.GetAll(Of Inventory)()
            Dim products = repo.GetAll(Of Product)()

            If productFilter IsNot Nothing Then
                inventories = inventories.Where(Function(i) productFilter.Contains(i.Product_Id)).ToList()
            End If

            Dim display = inventories.Select(Function(i)
                                                 Dim p = products.FirstOrDefault(Function(x) x.Id = i.Product_Id)
                                                 Return New With {
                    .InventoryId = i.Id,
                    .ProductId = i.Product_Id,
                    .Product_Code = If(p IsNot Nothing, p.Product_Code, String.Empty),
                    .ProductName = If(p IsNot Nothing, p.Name, String.Empty),
                    .Quantity = i.Quantity,
                    .Unit = If(p IsNot Nothing, p.Unit, String.Empty),
                    .Last_Updated = i.Last_Updated
                }
                                             End Function).ToList()

            ' ensure grid will auto-generate columns from the anonymous type and remove any existing design-time columns
            dgvInventory.AutoGenerateColumns = True
            dgvInventory.Columns.Clear()

            ' bind
            dgvInventory.DataSource = display

            ' ensure formatting runs after binding completes
            Try
                RemoveHandler dgvInventory.DataBindingComplete, AddressOf dgvInventory_DataBindingComplete
            Catch
            End Try
            AddHandler dgvInventory.DataBindingComplete, AddressOf dgvInventory_DataBindingComplete

            dgvInventory.Refresh()

            ' fallback: if no columns created (empty result), create expected columns so headers are visible
            If dgvInventory.Columns.Count = 0 Then
                Try
                    Dim colCode As New DataGridViewTextBoxColumn()
                    colCode.Name = "Product_Code"
                    colCode.DataPropertyName = "Product_Code"
                    colCode.HeaderText = "Mã hàng"
                    dgvInventory.Columns.Add(colCode)

                    Dim colName As New DataGridViewTextBoxColumn()
                    colName.Name = "ProductName"
                    colName.DataPropertyName = "ProductName"
                    colName.HeaderText = "Tên hàng"
                    dgvInventory.Columns.Add(colName)

                    Dim colQty As New DataGridViewTextBoxColumn()
                    colQty.Name = "Quantity"
                    colQty.DataPropertyName = "Quantity"
                    colQty.HeaderText = "Số lượng"
                    dgvInventory.Columns.Add(colQty)

                    Dim colUnit As New DataGridViewTextBoxColumn()
                    colUnit.Name = "Unit"
                    colUnit.DataPropertyName = "Unit"
                    colUnit.HeaderText = "Đơn vị"
                    dgvInventory.Columns.Add(colUnit)

                    Dim colUpdated As New DataGridViewTextBoxColumn()
                    colUpdated.Name = "Last_Updated"
                    colUpdated.DataPropertyName = "Last_Updated"
                    colUpdated.HeaderText = "Cập nhật lần cuối"
                    dgvInventory.Columns.Add(colUpdated)
                Catch
                End Try
            End If

            dgvInventory.ClearSelection()
        Catch ex As Exception
            MessageBox.Show("Không thể tải tồn kho: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        numAdjQuantity.Value = 0
        txtAdjReason.Clear()
        LoadProductsIntoCombo()
        LoadInventory()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim key = txtSearch.Text.Trim()
            Dim repo As New Repository()

            If String.IsNullOrEmpty(key) Then
                LoadInventory()
                Return
            End If

            Dim productFilters As New Dictionary(Of String, String)()
            productFilters.Add("Name", key)
            productFilters.Add("Product_Code", key)

            Dim products = repo.Search(Of Product)(productFilters)
            Dim ids = products.Select(Function(p) p.Id).ToList()

            LoadInventory(ids)

        Catch ex As Exception
            MessageBox.Show("Tìm kiếm thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnApplyAdjust_Click(sender As Object, e As EventArgs) Handles btnApplyAdjust.Click
        Try
            If cboAdjProduct.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn sản phẩm để điều chỉnh")
                Return
            End If

            Dim prodId As Guid
            Try
                prodId = CType(cboAdjProduct.SelectedValue, Guid)
            Catch
                MessageBox.Show("Sản phẩm không hợp lệ")
                Return
            End Try

            Dim delta As Integer = Convert.ToInt32(numAdjQuantity.Value)
            If delta = 0 Then
                MessageBox.Show("Vui lòng nhập số lượng điều chỉnh khác 0")
                Return
            End If

            Dim reason As String = txtAdjReason.Text.Trim()

            Dim repo As New Repository()
            Dim inventories = repo.GetAll(Of Inventory)()
            Dim inventory = inventories.FirstOrDefault(Function(i) i.Product_Id = prodId)

            If inventory Is Nothing Then
                If delta < 0 Then
                    MessageBox.Show("Không thể giảm tồn kho cho sản phẩm chưa tồn tại")
                    Return
                End If

                ' create new inventory record
                Dim invNew As New Inventory()
                invNew.Id = Guid.NewGuid()
                invNew.Product_Id = prodId
                invNew.Quantity = delta
                invNew.Last_Updated = DateTime.Now

                repo.Insert(Of Inventory)(invNew)

                ' create transaction
                Dim trans As New Inventory_Transaction()
                trans.Id = Guid.NewGuid()
                trans.Product_Id = prodId
                trans.Transaction_Type = If(delta > 0, "IN", "OUT")
                trans.Quantity = Math.Abs(delta)
                trans.Reference_Id = invNew.Id
                trans.Note = reason
                trans.Created_At = DateTime.Now
                repo.Insert(Of Inventory_Transaction)(trans)

            Else
                Dim newQty = inventory.Quantity + delta
                If newQty < 0 Then
                    MessageBox.Show("Không đủ tồn kho để giảm số lượng này")
                    Return
                End If

                inventory.Quantity = newQty
                inventory.Last_Updated = DateTime.Now

                repo.Update(Of Inventory)(inventory, inventory.Id)

                Dim trans As New Inventory_Transaction()
                trans.Id = Guid.NewGuid()
                trans.Product_Id = prodId
                trans.Transaction_Type = If(delta > 0, "IN", "OUT")
                trans.Quantity = Math.Abs(delta)
                trans.Reference_Id = inventory.Id
                trans.Note = reason
                trans.Created_At = DateTime.Now
                repo.Insert(Of Inventory_Transaction)(trans)
            End If

            MessageBox.Show("Điều chỉnh tồn kho thành công")
            numAdjQuantity.Value = 0
            txtAdjReason.Clear()
            LoadInventory()

        Catch ex As Exception
            MessageBox.Show("Điều chỉnh thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLowStock_Click(sender As Object, e As EventArgs) Handles btnLowStock.Click
        Try
            Dim threshold = Convert.ToInt32(numThreshold.Value)
            Dim repo As New Repository()
            Dim inventories = repo.GetAll(Of Inventory)()
            Dim low = inventories.Where(Function(i) i.Quantity <= threshold).Select(Function(i) i.Product_Id).ToList()
            LoadInventory(low)
        Catch ex As Exception
            MessageBox.Show("Không thể lọc hàng sắp hết: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvInventory_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        Try
            FormatInventoryGrid()
            ' Avoid calling AutoResizeColumns() here — with AutoSizeColumnsMode=Fill
            ' calling AutoResizeColumns resets column widths unexpectedly when data changes.
            ' We keep Fill mode and enforce a minimum width for the Last_Updated column below.
        Catch
        End Try
    End Sub

    Private Sub FormatInventoryGrid()
        Try
            If dgvInventory.DataSource Is Nothing AndAlso dgvInventory.Columns.Count = 0 Then Return

            If dgvInventory.Columns.Contains("InventoryId") Then dgvInventory.Columns("InventoryId").Visible = False
            If dgvInventory.Columns.Contains("ProductId") Then dgvInventory.Columns("ProductId").Visible = False
            If dgvInventory.Columns.Contains("Product_Id") Then dgvInventory.Columns("Product_Id").Visible = False

            If dgvInventory.Columns.Contains("Product_Code") Then dgvInventory.Columns("Product_Code").HeaderText = "Mã hàng"
            If dgvInventory.Columns.Contains("ProductName") Then dgvInventory.Columns("ProductName").HeaderText = "Tên hàng"
            If dgvInventory.Columns.Contains("Unit") Then dgvInventory.Columns("Unit").HeaderText = "Đơn vị"
            If dgvInventory.Columns.Contains("Quantity") Then dgvInventory.Columns("Quantity").HeaderText = "Số lượng"
            If dgvInventory.Columns.Contains("Last_Updated") Then dgvInventory.Columns("Last_Updated").HeaderText = "Cập nhật lần cuối"
            If dgvInventory.Columns.Contains("Last_Updated") Then
                dgvInventory.Columns("Last_Updated").HeaderText = "Cập nhật lần cuối"
                ' ensure the last updated column has a reasonable minimum width so refresh/search doesn't shrink it
                dgvInventory.Columns("Last_Updated").MinimumWidth = 150
            End If
        Catch
            ' ignore
        End Try
    End Sub

End Class