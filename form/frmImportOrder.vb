Imports System.Linq

Public Class frmImportOrder

    Private items As New List(Of Import_Order_Detail)()

    Private Sub frmImportOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
        LoadProducts()
        dtpDate.Value = DateTime.Now
        RefreshGrid()
        Me.FormBorderStyle = FormBorderStyle.None
    End Sub

    Private Sub LoadSuppliers()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetAll(Of Supplier)()
            cboSupplier.DataSource = list
            cboSupplier.DisplayMember = "Name"
            cboSupplier.ValueMember = "Id"
            cboSupplier.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách nhà cung cấp: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadProducts()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetAll(Of Product)()
            cboProduct.DataSource = list
            cboProduct.DisplayMember = "Name"
            cboProduct.ValueMember = "Id"
            cboProduct.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        Try
            If cboProduct.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn sản phẩm")
                Return
            End If

            Dim prodId As Guid
            Try
                prodId = CType(cboProduct.SelectedValue, Guid)
            Catch
                MessageBox.Show("Sản phẩm không hợp lệ")
                Return
            End Try

            If numQuantity.Value <= 0 Then
                MessageBox.Show("Số lượng phải lớn hơn 0")
                Return
            End If

            Dim unitPrice = 0D
            If Not Decimal.TryParse(txtUnitPrice.Text, unitPrice) Then
                MessageBox.Show("Đơn giá không hợp lệ")
                Return
            End If

            ' check existing item
            Dim existing = items.FirstOrDefault(Function(i) i.Product_Id = prodId)
            If existing IsNot Nothing Then
                existing.Quantity += Convert.ToInt32(numQuantity.Value)
                existing.Unit_Price = unitPrice
                existing.Total_Price = existing.Quantity * existing.Unit_Price
            Else
                Dim det As New Import_Order_Detail
                det.Id = Guid.NewGuid
                det.Product_Id = prodId
                det.Quantity = Convert.ToInt32(numQuantity.Value)
                det.Unit_Price = unitPrice
                det.Total_Price = det.Quantity * det.Unit_Price
                items.Add(det)
            End If

            RefreshGrid()

        Catch ex As Exception
            MessageBox.Show("Thêm mục thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub RefreshGrid()
        Try
            Dim repo As New Repository()
            Dim products = repo.GetAll(Of Product)()

            Dim display As New List(Of Object)()

            For Each det In items
                Dim p = products.FirstOrDefault(Function(x) x.Id = det.Product_Id)
                display.Add(New With {
                    .Id = det.Id,
                    .ProductId = det.Product_Id,
                    .ProductName = If(p IsNot Nothing, p.Name, String.Empty),
                    .Quantity = det.Quantity,
                    .Unit = If(p IsNot Nothing, p.Unit, String.Empty),
                    .UnitPrice = det.Unit_Price,
                    .TotalPrice = det.Total_Price
                })
            Next

            dgvOrderItems.DataSource = display
            FormatOrderItemsGrid()
            dgvOrderItems.ClearSelection()

            Dim totalDecimal As Decimal = 0D
            For Each det In items
                totalDecimal += det.Total_Price
            Next

            lblTotal.Text = totalDecimal.ToString("N2")

        Catch ex As Exception
            MessageBox.Show("Không thể cập nhật danh sách mục: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If cboSupplier.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn nhà cung cấp")
                Return
            End If

            If items.Count = 0 Then
                MessageBox.Show("Phiếu nhập chưa có mục nào")
                Return
            End If

            Dim repo As New Repository()

            Dim order As New Import_Order()
            order.Id = Guid.NewGuid()
            order.Code = "IMP-" & DateTime.Now.ToString("yyyyMMddHHmmss")
            order.Supplier_Id = CType(cboSupplier.SelectedValue, Guid)
            order.Import_Date = dtpDate.Value
            order.Total_Amount = items.Sum(Function(i) i.Total_Price)
            order.Created_At = DateTime.Now

            repo.Insert(Of Import_Order)(order)

            For Each det In items
                det.Import_Order_Id = order.Id
                repo.Insert(Of Import_Order_Detail)(det)

                ' Update inventory
                Dim inventories = repo.GetAll(Of Inventory)()
                Dim inv = inventories.FirstOrDefault(Function(x) x.Product_Id = det.Product_Id)
                If inv Is Nothing Then
                    Dim invNew As New Inventory()
                    invNew.Id = Guid.NewGuid()
                    invNew.Product_Id = det.Product_Id
                    invNew.Quantity = det.Quantity
                    invNew.Last_Updated = DateTime.Now
                    repo.Insert(Of Inventory)(invNew)

                    Dim trans As New Inventory_Transaction()
                    trans.Id = Guid.NewGuid()
                    trans.Product_Id = det.Product_Id
                    trans.Transaction_Type = "IN"
                    trans.Quantity = det.Quantity
                    trans.Reference_Id = invNew.Id
                    trans.Note = "Nhập kho"
                    trans.Created_At = DateTime.Now
                    repo.Insert(Of Inventory_Transaction)(trans)
                Else
                    inv.Quantity += det.Quantity
                    inv.Last_Updated = DateTime.Now
                    repo.Update(Of Inventory)(inv, inv.Id)

                    Dim trans As New Inventory_Transaction()
                    trans.Id = Guid.NewGuid()
                    trans.Product_Id = det.Product_Id
                    trans.Transaction_Type = "IN"
                    trans.Quantity = det.Quantity
                    trans.Reference_Id = inv.Id
                    trans.Note = "Nhập kho"
                    trans.Created_At = DateTime.Now
                    repo.Insert(Of Inventory_Transaction)(trans)
                End If
            Next

            MessageBox.Show("Lưu phiếu nhập thành công")
            items.Clear()
            RefreshGrid()

        Catch ex As Exception
            MessageBox.Show("Lưu thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        items.Clear()
        RefreshGrid()
    End Sub

    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        Try
            If dgvOrderItems.SelectedRows.Count = 0 Then
                MessageBox.Show("Vui lòng chọn mục để xóa")
                Return
            End If

            Dim row = dgvOrderItems.SelectedRows(0)
            If row Is Nothing Then Return

            Dim idObj As Object = Nothing
            If dgvOrderItems.Columns.Contains("Id") Then
                Dim idx = dgvOrderItems.Columns("Id").Index
                idObj = row.Cells(idx).Value
            ElseIf dgvOrderItems.Columns.Contains("ProductId") Then
                Dim idx = dgvOrderItems.Columns("ProductId").Index
                idObj = row.Cells(idx).Value
            End If

            If idObj Is Nothing Then
                MessageBox.Show("Không xác định được mục để xóa")
                Return
            End If

            Dim detId As Guid = Guid.Empty
            If TypeOf idObj Is Guid Then
                detId = CType(idObj, Guid)
            Else
                If Guid.TryParse(idObj.ToString(), detId) = False Then
                    ' try parse product id and remove by product
                    Dim prodId As Guid
                    If Guid.TryParse(idObj.ToString(), prodId) Then
                        Dim item = items.FirstOrDefault(Function(d) d.Product_Id = prodId)
                        If item IsNot Nothing Then items.Remove(item)
                        RefreshGrid()
                        Return
                    End If
                    MessageBox.Show("Id mục không hợp lệ")
                    Return
                End If
            End If

            Dim found = items.FirstOrDefault(Function(d) d.Id = detId)
            If found IsNot Nothing Then
                items.Remove(found)
                RefreshGrid()
            Else
                MessageBox.Show("Không tìm thấy mục để xóa")
            End If

        Catch ex As Exception
            MessageBox.Show("Xóa mục thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            If items.Count = 0 Then
                MessageBox.Show("Phiếu nhập chưa có mục nào để in")
                Return
            End If

            Dim repo As New Repository()
            Dim products = repo.GetAll(Of Product)()

            Dim pd As New Drawing.Printing.PrintDocument()
            AddHandler pd.PrintPage, Sub(s As Object, ev As Drawing.Printing.PrintPageEventArgs)
                                         Dim g = ev.Graphics
                                         Dim fontTitle As New Font("Arial", 14, FontStyle.Bold)
                                         Dim fontHeader As New Font("Arial", 10, FontStyle.Bold)
                                         Dim fontNormal As New Font("Arial", 10)
                                         Dim left As Integer = 40
                                         Dim top As Integer = 40
                                         Dim lineHeight As Integer = CInt(fontNormal.GetHeight(g) + 6)

                                         ' Title
                                         g.DrawString("PHIẾU NHẬP KHO", fontTitle, Brushes.Black, left, top)
                                         top += lineHeight * 2

                                         ' Supplier and Date
                                         Dim supplierName As String = ""
                                         Try
                                             If cboSupplier.SelectedValue IsNot Nothing Then
                                                 Dim supId As Guid = CType(cboSupplier.SelectedValue, Guid)
                                                 Dim sup = repo.GetAll(Of Supplier)().FirstOrDefault(Function(x) x.Id = supId)
                                                 If sup IsNot Nothing Then supplierName = sup.Name
                                             End If
                                         Catch
                                         End Try

                                         g.DrawString($"Nhà cung cấp: {supplierName}", fontNormal, Brushes.Black, left, top)
                                         g.DrawString($"Ngày: {dtpDate.Value.ToShortDateString()}", fontNormal, Brushes.Black, left + 400, top)
                                         top += lineHeight * 2

                                         ' Table header
                                         g.DrawString("STT", fontHeader, Brushes.Black, left, top)
                                         g.DrawString("Sản phẩm", fontHeader, Brushes.Black, left + 40, top)
                                         g.DrawString("Số lượng", fontHeader, Brushes.Black, left + 380, top)
                                         g.DrawString("Đơn giá", fontHeader, Brushes.Black, left + 480, top)
                                         g.DrawString("Thành tiền", fontHeader, Brushes.Black, left + 580, top)
                                         top += lineHeight

                                         ' Items
                                         Dim idx As Integer = 1
                                         For Each det In items
                                             Dim p = products.FirstOrDefault(Function(x) x.Id = det.Product_Id)
                                             Dim name As String = If(p IsNot Nothing, p.Name, det.Product_Id.ToString())

                                             g.DrawString(idx.ToString(), fontNormal, Brushes.Black, left, top)
                                             g.DrawString(name, fontNormal, Brushes.Black, left + 40, top)
                                             g.DrawString(det.Quantity.ToString(), fontNormal, Brushes.Black, left + 380, top)
                                             g.DrawString(det.Unit_Price.ToString("N2"), fontNormal, Brushes.Black, left + 480, top)
                                             g.DrawString(det.Total_Price.ToString("N2"), fontNormal, Brushes.Black, left + 580, top)
                                             top += lineHeight
                                             idx += 1
                                         Next

                                         top += lineHeight
                                         g.DrawString($"Tổng: {lblTotal.Text}", fontHeader, Brushes.Black, left + 480, top)

                                         ev.HasMorePages = False
                                     End Sub

            Dim preview As New PrintPreviewDialog()
            preview.Document = pd
            preview.Width = 800
            preview.Height = 600
            preview.ShowDialog()

        Catch ex As Exception
            MessageBox.Show("In thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub FormatOrderItemsGrid()
        Try
            If dgvOrderItems.DataSource Is Nothing Then Return

            If dgvOrderItems.Columns.Contains("Id") Then dgvOrderItems.Columns("Id").Visible = False
            If dgvOrderItems.Columns.Contains("ProductId") Then dgvOrderItems.Columns("ProductId").Visible = False
            If dgvOrderItems.Columns.Contains("ProductId") Then dgvOrderItems.Columns("ProductId").Visible = False

            If dgvOrderItems.Columns.Contains("ProductName") Then dgvOrderItems.Columns("ProductName").HeaderText = "Sản phẩm"
            If dgvOrderItems.Columns.Contains("Unit") Then dgvOrderItems.Columns("Unit").HeaderText = "Đơn vị"
            If dgvOrderItems.Columns.Contains("Quantity") Then dgvOrderItems.Columns("Quantity").HeaderText = "Số lượng"
            If dgvOrderItems.Columns.Contains("UnitPrice") Then dgvOrderItems.Columns("UnitPrice").HeaderText = "Đơn giá"
            If dgvOrderItems.Columns.Contains("TotalPrice") Then dgvOrderItems.Columns("TotalPrice").HeaderText = "Thành tiền"
        Catch
            ' ignore
        End Try
    End Sub

    Private Sub pnlFooter_Paint(sender As Object, e As PaintEventArgs) Handles pnlFooter.Paint

    End Sub

    Private Sub cboSupplier_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSupplier.SelectedIndexChanged
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadSuppliers()
        LoadProducts()
    End Sub

    Private Sub lblUnitPrice_Click(sender As Object, e As EventArgs) Handles lblUnitPrice.Click

    End Sub
End Class