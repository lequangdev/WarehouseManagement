Imports System.Linq

Public Class frmExportOrder

    Private items As New List(Of Export_Order_Detail)()

    Private Sub frmExportOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomers()
        LoadProducts()
        dtpDate.Value = DateTime.Now
        RefreshGrid()
        Me.FormBorderStyle = FormBorderStyle.None
    End Sub

    Private Sub LoadCustomers()
        Try
            Dim repo As New Repository()
            Dim list = repo.GetAll(Of Customer)()
            cboCustomer.DataSource = list
            cboCustomer.DisplayMember = "Name"
            cboCustomer.ValueMember = "Id"
            cboCustomer.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách khách hàng: " & ex.Message)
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
            lblAvailableVal.Text = "0"
        Catch ex As Exception
            MessageBox.Show("Không thể tải danh sách sản phẩm: " & ex.Message)
        End Try
    End Sub

    Private Sub cboProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProduct.SelectedIndexChanged
        UpdateAvailableLabel()
    End Sub

    Private Sub UpdateAvailableLabel()
        Try
            If cboProduct.SelectedValue Is Nothing Then
                lblAvailableVal.Text = "0"
                Return
            End If

            Dim prodId As Guid
            Try
                prodId = CType(cboProduct.SelectedValue, Guid)
            Catch
                lblAvailableVal.Text = "0"
                Return
            End Try

            Dim repo As New Repository()
            Dim inventories = repo.GetAll(Of Inventory)()
            Dim inv = inventories.FirstOrDefault(Function(i) i.Product_Id = prodId)
            Dim available As Integer = 0
            If inv IsNot Nothing Then available = inv.Quantity

            ' subtract quantities already in current items list for this product
            Dim reserved As Integer = items.Where(Function(d) d.Product_Id = prodId).Sum(Function(d) d.Quantity)
            available -= reserved

            If available < 0 Then available = 0
            lblAvailableVal.Text = available.ToString()
        Catch
            lblAvailableVal.Text = "0"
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

            Dim qtyToAdd = Convert.ToInt32(numQuantity.Value)

            Dim unitPrice = 0D
            If Not Decimal.TryParse(txtUnitPrice.Text, unitPrice) Then
                MessageBox.Show("Đơn giá không hợp lệ")
                Return
            End If

            Dim repo As New Repository
            Dim inventories = repo.GetAll(Of Inventory)
            Dim inv = inventories.FirstOrDefault(Function(i) i.Product_Id = prodId)
            Dim invQty = If(inv IsNot Nothing, inv.Quantity, 0)

            Dim reserved = items.Where(Function(d) d.Product_Id = prodId).Sum(Function(d) d.Quantity)
            Dim available = invQty - reserved

            If qtyToAdd > available Then
                MessageBox.Show($"Không đủ tồn kho. Tồn hiện có: {available}")
                Return
            End If

            ' check existing in items
            Dim existing = items.FirstOrDefault(Function(i) i.Product_Id = prodId)
            If existing IsNot Nothing Then
                existing.Quantity += qtyToAdd
                existing.Unit_Price = unitPrice
                existing.Total_Price = existing.Quantity * existing.Unit_Price
            Else
                Dim det As New Export_Order_Detail
                det.Id = Guid.NewGuid
                det.Product_Id = prodId
                det.Quantity = qtyToAdd
                det.Unit_Price = unitPrice
                det.Total_Price = det.Quantity * det.Unit_Price
                items.Add(det)
            End If

            RefreshGrid()
            UpdateAvailableLabel()
        Catch ex As Exception
            MessageBox.Show("Thêm mục thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRemoveItem_Click(sender As Object, e As EventArgs) Handles btnRemoveItem.Click
        Try
            If dgvExportItems.SelectedRows.Count = 0 Then
                MessageBox.Show("Vui lòng chọn mục để xóa")
                Return
            End If

            Dim row = dgvExportItems.SelectedRows(0)
            If row Is Nothing Then Return

            Dim idObj As Object = Nothing
            If dgvExportItems.Columns.Contains("Id") Then
                Dim idx = dgvExportItems.Columns("Id").Index
                idObj = row.Cells(idx).Value
            ElseIf dgvExportItems.Columns.Contains("ProductId") Then
                Dim idx = dgvExportItems.Columns("ProductId").Index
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
                        UpdateAvailableLabel()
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
                UpdateAvailableLabel()
            Else
                MessageBox.Show("Không tìm thấy mục để xóa")
            End If

        Catch ex As Exception
            MessageBox.Show("Xóa mục thất bại: " & ex.Message)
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

            dgvExportItems.DataSource = display
            FormatExportItemsGrid()
            dgvExportItems.ClearSelection()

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
            If cboCustomer.SelectedValue Is Nothing Then
                MessageBox.Show("Vui lòng chọn khách hàng")
                Return
            End If

            If items.Count = 0 Then
                MessageBox.Show("Phiếu xuất chưa có mục nào")
                Return
            End If

            Dim repo As New Repository()

            ' re-check inventory availability to avoid race conditions
            Dim inventories = repo.GetAll(Of Inventory)()
            For Each det In items
                Dim inv = inventories.FirstOrDefault(Function(i) i.Product_Id = det.Product_Id)
                Dim invQty As Integer = If(inv IsNot Nothing, inv.Quantity, 0)
                If invQty < det.Quantity Then
                    MessageBox.Show($"Không đủ tồn kho cho sản phẩm: {det.Product_Id.ToString()}. Tồn hiện có: {invQty}")
                    Return
                End If
            Next

            Dim order As New Export_Order()
            order.Id = Guid.NewGuid()
            order.Code = "EXP-" & DateTime.Now.ToString("yyyyMMddHHmmss")
            order.Customer_id = CType(cboCustomer.SelectedValue, Guid)
            order.Export_date = dtpDate.Value
            order.Total_Amount = items.Sum(Function(i) i.Total_Price)
            order.Created_At = DateTime.Now

            repo.Insert(Of Export_Order)(order)

            ' apply changes
            For Each det In items
                det.Export_Order_Id = order.Id
                repo.Insert(Of Export_Order_Detail)(det)

                Dim inventoriesNow = repo.GetAll(Of Inventory)()
                Dim inv = inventoriesNow.FirstOrDefault(Function(x) x.Product_Id = det.Product_Id)
                If inv Is Nothing Then
                    MessageBox.Show("Không tìm thấy bản ghi tồn kho cho sản phẩm: " & det.Product_Id.ToString())
                    ' optionally rollback not implemented
                    Return
                End If

                If inv.Quantity < det.Quantity Then
                    MessageBox.Show("Không đủ tồn kho để xuất cho sản phẩm: " & det.Product_Id.ToString())
                    Return
                End If

                inv.Quantity -= det.Quantity
                inv.Last_Updated = DateTime.Now
                repo.Update(Of Inventory)(inv, inv.Id)

                Dim trans As New Inventory_Transaction()
                trans.Id = Guid.NewGuid()
                trans.Product_Id = det.Product_Id
                trans.Transaction_Type = "OUT"
                trans.Quantity = det.Quantity
                trans.Reference_Id = inv.Id
                trans.Note = "Xuất kho"
                trans.Created_At = DateTime.Now
                repo.Insert(Of Inventory_Transaction)(trans)
            Next

            MessageBox.Show("Lưu phiếu xuất thành công")
            items.Clear()
            RefreshGrid()
            UpdateAvailableLabel()

        Catch ex As Exception
            MessageBox.Show("Lưu thất bại: " & ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        items.Clear()
        RefreshGrid()
        UpdateAvailableLabel()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            If items.Count = 0 Then
                MessageBox.Show("Phiếu xuất chưa có mục nào để in")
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
                                         g.DrawString("PHIẾU XUẤT KHO", fontTitle, Brushes.Black, left, top)
                                         top += lineHeight * 2

                                         ' Customer and Date
                                         Dim customerName As String = ""
                                         Try
                                             If cboCustomer.SelectedValue IsNot Nothing Then
                                                 Dim cId As Guid = CType(cboCustomer.SelectedValue, Guid)
                                                 Dim c = repo.GetAll(Of Customer)().FirstOrDefault(Function(x) x.Id = cId)
                                                 If c IsNot Nothing Then customerName = c.Name
                                             End If
                                         Catch
                                         End Try

                                         g.DrawString($"Khách hàng: {customerName}", fontNormal, Brushes.Black, left, top)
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

    Private Sub FormatExportItemsGrid()
        Try
            If dgvExportItems.DataSource Is Nothing Then Return

            If dgvExportItems.Columns.Contains("Id") Then dgvExportItems.Columns("Id").Visible = False
            If dgvExportItems.Columns.Contains("ProductId") Then dgvExportItems.Columns("ProductId").Visible = False

            If dgvExportItems.Columns.Contains("ProductName") Then dgvExportItems.Columns("ProductName").HeaderText = "Sản phẩm"
            If dgvExportItems.Columns.Contains("Unit") Then dgvExportItems.Columns("Unit").HeaderText = "Đơn vị"
            If dgvExportItems.Columns.Contains("Quantity") Then dgvExportItems.Columns("Quantity").HeaderText = "Số lượng"
            If dgvExportItems.Columns.Contains("UnitPrice") Then dgvExportItems.Columns("UnitPrice").HeaderText = "Đơn giá"
            If dgvExportItems.Columns.Contains("TotalPrice") Then dgvExportItems.Columns("TotalPrice").HeaderText = "Thành tiền"
        Catch
            ' ignore
        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadCustomers()
        LoadProducts()
    End Sub
End Class