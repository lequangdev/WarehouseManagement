Imports System.Data
Imports System.Security.Policy
Imports System.Text
Imports System.Windows.Forms.DataVisualization.Charting
Public Class frmStatistics

    Private repo As New Repository()

    Private Sub frmStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AutoScroll = True
        Me.FormBorderStyle = FormBorderStyle.None
        If cboReportType.Items.Count > 0 Then cboReportType.SelectedIndex = 0
        If cboImportExportFilter.Items.Count > 0 Then cboImportExportFilter.SelectedIndex = 0
        dtpTo.Value = DateTime.Now.Date
        dtpFrom.Value = New DateTime(DateTime.Now.Year, DateTime.Now.Month, 1)
        UpdateImportExportFilterVisibility()
        Try
            ' Generate default report (Doanh thu) on load
            btnGenerate.PerformClick()
        Catch
            ' ignore
        End Try
    End Sub

    Private Sub UpdateImportExportFilterVisibility()
        Dim isImportExport = (cboReportType.SelectedItem?.ToString() = "Nhập - Xuất")
        cboImportExportFilter.Visible = isImportExport
        lblFilter.Visible = isImportExport
    End Sub

    Private Sub cboReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReportType.SelectedIndexChanged
        UpdateImportExportFilterVisibility()
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Try
            Dim dt As DataTable = Nothing
            Select Case cboReportType.SelectedItem?.ToString()
                Case "Doanh thu"
                    Dim revResult = repo.GetRevenueDetailReport(dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1).AddSeconds(-1))
                    dgvReport.DataSource = revResult.Details
                    FormatReportGrid()

                    ' Tổng doanh thu
                    pnlFooter.Visible = True
                    lblTotalRevenue.Visible = True
                    lblTotalRevenue.Text = "Tổng doanh thu: " & revResult.TotalRevenue.ToString("N0")
                    lblTotalImport.Visible = False
                    lblTotalExport.Visible = False

                    ' Tạo bảng doanh thu theo ngày
                    Dim dtChart As DataTable = revResult.Details.DefaultView.ToTable()

                    Dim dateColumnName As String = "Ngày"   ' <-- thay bằng tên cột thật của bạn

                    Dim dtRevenueByDate = dtChart.AsEnumerable().
                    GroupBy(Function(r) Convert.ToDateTime(r(dateColumnName)).Date).
                    Select(Function(g) New With {
                        .Ngay = g.Key,
                        .DoanhThu = g.Sum(Function(x) Convert.ToDecimal(x("Tổng Giá")))   ' hoặc tên cột thành tiền
                    }).ToList()

                    Dim chartTable As New DataTable()
                    chartTable.Columns.Add("Ngay", GetType(String))
                    chartTable.Columns.Add("DoanhThu", GetType(Decimal))

                    For Each item In dtRevenueByDate
                        chartTable.Rows.Add(item.Ngay.ToString("dd/MM/yyyy"), item.DoanhThu)
                    Next

                    pnlChart.Visible = True
                    RenderChart(chartTable, "Ngay", "DoanhThu", "Doanh thu theo ngày")
                Case "Tồn kho"
                    dt = repo.GetInventory()
                    dgvReport.DataSource = dt
                    FormatReportGrid()
                    ' Ensure product name column header and position for inventory report
                    Try
                        If dgvReport.Columns.Contains("ProductName") Then
                            dgvReport.Columns("ProductName").HeaderText = "Tên sản phẩm"
                            dgvReport.Columns("ProductName").DisplayIndex = 0
                        ElseIf dgvReport.Columns.Contains("S?n ph?m") Then
                            dgvReport.Columns("S?n ph?m").HeaderText = "Tên sản phẩm"
                            dgvReport.Columns("S?n ph?m").DisplayIndex = 0
                        ElseIf dgvReport.Columns.Contains("Tên hàng") Then
                            dgvReport.Columns("Tên hàng").HeaderText = "Tên sản phẩm"
                            dgvReport.Columns("Tên hàng").DisplayIndex = 0
                        End If
                    Catch
                        ' ignore any errors adjusting columns
                    End Try
                    pnlFooter.Visible = False
                    pnlChart.Visible = False
                Case "Nhập - Xuất"
                    Dim result = repo.GetImportExportDetailReport(dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1).AddSeconds(-1))
                    Dim filterValue = cboImportExportFilter.SelectedItem?.ToString()
                    Dim dv As New DataView(result.Details)
                    If filterValue = "Nhập kho" Then
                        dv.RowFilter = "Loại = 'Nhập'"
                        lblTotalImport.Text = "Tổng nhập: " & result.TotalImport.ToString("N0")
                        lblTotalExport.Text = "Tổng xuất: —"
                    ElseIf filterValue = "Xuất kho" Then
                        dv.RowFilter = "Loại = 'Xuất'"
                        lblTotalImport.Text = "Tổng nhập: —"
                        lblTotalExport.Text = "Tổng xuất: " & result.TotalExport.ToString("N0")
                    Else
                        dv.RowFilter = ""
                        lblTotalImport.Text = "Tổng nhập: " & result.TotalImport.ToString("N0")
                        lblTotalExport.Text = "Tổng xuất: " & result.TotalExport.ToString("N0")
                    End If
                    dgvReport.DataSource = dv
                    FormatReportGrid()
                    pnlFooter.Visible = True
                    lblTotalRevenue.Visible = False
                    lblTotalImport.Visible = True
                    lblTotalExport.Visible = True
                    pnlChart.Controls.Clear()
                    pnlChart.Visible = False
                Case Else
                    MessageBox.Show("Vui lòng chọn loại báo cáo.")
            End Select
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thống kê: " & ex.Message)
        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        If dgvReport.Rows.Count = 0 Then
            MessageBox.Show("Không có dữ liệu để xuất.")
            Return
        End If

        Using sfd As New SaveFileDialog()
            sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            sfd.FileName = "report.csv"
            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    ExportDataGridViewToCsv(dgvReport, sfd.FileName)
                    MessageBox.Show("Đã xuất thành công: " & sfd.FileName)
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi xuất: " & ex.Message)
                End Try
            End If
        End Using
    End Sub

    Private Sub RenderChart(dt As DataTable, xColumn As String, yColumn As String, title As String)

        pnlChart.Controls.Clear()
        pnlChart.Height = 380
        Dim chart As New Chart()
        chart.Dock = DockStyle.Fill
        chart.BackColor = Color.FromArgb(8, 25, 45)

        Dim chartArea As New ChartArea()
        chartArea.BackColor = Color.FromArgb(8, 25, 45)
        chartArea.AxisX.LabelStyle.ForeColor = Color.White
        chartArea.AxisY.LabelStyle.ForeColor = Color.White
        chartArea.AxisX.LineColor = Color.White
        chartArea.AxisY.LineColor = Color.White
        chart.ChartAreas.Add(chartArea)
        Dim series As New Series()
        series.ChartType = SeriesChartType.Column
        ' Use gold color for price/amount columns
        series.Color = Color.Gold
        series.IsValueShownAsLabel = True
        series.IsXValueIndexed = True

        For Each row As DataRow In dt.Rows
            series.Points.AddXY(row(xColumn).ToString(), Convert.ToDouble(row(yColumn)))
            ' set label and point color to gold for clarity
            Try
                series.Points(series.Points.Count - 1).Color = Color.Gold
                series.Points(series.Points.Count - 1).LabelForeColor = Color.Gold
            Catch
                ' ignore if styling not supported
            End Try
        Next

        chart.Series.Add(series)

        Dim chartTitle As New Title()
        chartTitle.Text = title
        chartTitle.ForeColor = Color.White
        chartTitle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        chart.Titles.Add(chartTitle)

        pnlChart.Controls.Add(chart)

    End Sub

    Private Sub RenderImportExportChart(dt As DataTable)
        ' Show the import-export table in panel as a preview
        pnlChart.Controls.Clear()

        Dim preview As New DataGridView()
        preview.Dock = DockStyle.Fill
        preview.ReadOnly = True
        preview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        preview.DataSource = dt

        Dim lbl As New Label()
        lbl.Text = "Nhập - Xuất theo ngày"
        lbl.Dock = DockStyle.Top
        lbl.TextAlign = ContentAlignment.MiddleCenter

        pnlChart.Controls.Add(preview)
        pnlChart.Controls.Add(lbl)
    End Sub

    Private Sub ExportDataGridViewToCsv(dgv As DataGridView, filePath As String)
        Dim sb As New StringBuilder()

        ' headers
        Dim headers = dgv.Columns.Cast(Of DataGridViewColumn)().Select(Function(c) EscapeCsv(c.HeaderText))
        sb.AppendLine(String.Join(",", headers))

        For Each row As DataGridViewRow In dgv.Rows
            If row.IsNewRow Then Continue For
            Dim cells = New List(Of String)()
            For Each cell As DataGridViewCell In row.Cells
                cells.Add(EscapeCsv(If(cell.Value?.ToString(), "")))
            Next
            sb.AppendLine(String.Join(",", cells))
        Next

        System.IO.File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
    End Sub

    Private Function EscapeCsv(value As String) As String
        If value.Contains(",") Or value.Contains("""") Or value.Contains(vbCr) Or value.Contains(vbLf) Then
            Return """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

    Private Sub FormatReportGrid()
        Try
            If dgvReport.DataSource Is Nothing Then Return

            ' hide common id columns
            If dgvReport.Columns.Contains("Id") Then dgvReport.Columns("Id").Visible = False
            If dgvReport.Columns.Contains("id") Then dgvReport.Columns("id").Visible = False
            If dgvReport.Columns.Contains("ProductId") Then dgvReport.Columns("ProductId").Visible = False
            If dgvReport.Columns.Contains("Product_Id") Then dgvReport.Columns("Product_Id").Visible = False
            If dgvReport.Columns.Contains("InventoryId") Then dgvReport.Columns("InventoryId").Visible = False
            If dgvReport.Columns.Contains("ProductId") Then dgvReport.Columns("ProductId").Visible = False

            ' localize headers when possible
            If dgvReport.Columns.Contains("ReportDate") Then dgvReport.Columns("ReportDate").HeaderText = "Ngày"
            If dgvReport.Columns.Contains("TotalRevenue") Then dgvReport.Columns("TotalRevenue").HeaderText = "Doanh thu"
            If dgvReport.Columns.Contains("Sản phẩm") Then dgvReport.Columns("Sản phẩm").HeaderText = "Sản phẩm"
            If dgvReport.Columns.Contains("ProductName") Then dgvReport.Columns("ProductName").HeaderText = "Tên Sản phẩm"
            If dgvReport.Columns.Contains("Product_Code") Then dgvReport.Columns("Product_Code").HeaderText = "Mã hàng"
            If dgvReport.Columns.Contains("Quantity") Then dgvReport.Columns("Quantity").HeaderText = "Số lượng"
            If dgvReport.Columns.Contains("Tổng nhập") Then dgvReport.Columns("Tổng nhập").HeaderText = "Tổng nhập"
            If dgvReport.Columns.Contains("Tổng xuất") Then dgvReport.Columns("Tổng xuất").HeaderText = "Tổng xuất"

            ' if columns already have Vietnamese names from DataTable, leave them

            ' Remove shared partner columns when not needed (e.g., Doanh thu or Tồn kho)
            Try
                If Not (dgvReport.Columns.Contains("Nhà cung cấp") Or dgvReport.Columns.Contains("Khách hàng") Or dgvReport.Columns.Contains("Loại")) Then
                    If dgvReport.Columns.Contains("DoiTac") Then
                        dgvReport.Columns.Remove("DoiTac")
                    End If
                    If dgvReport.Columns.Contains("DoiTacPhone") Then
                        dgvReport.Columns.Remove("DoiTacPhone")
                    End If
                End If
            Catch
                ' ignore
            End Try

            ' For Import-Export reports: create shared partner columns (Đối tác / SĐT) and populate them
            Try
                If dgvReport.Columns.Contains("Loại") And (dgvReport.Columns.Contains("Nhà cung cấp") Or dgvReport.Columns.Contains("Khách hàng")) Then
                    ' Add shared columns if not exist
                    If Not dgvReport.Columns.Contains("DoiTac") Then
                        Dim col As New DataGridViewTextBoxColumn()
                        col.Name = "DoiTac"
                        col.HeaderText = "Đối tác"
                        col.ReadOnly = True
                        dgvReport.Columns.Add(col)
                    End If
                    If Not dgvReport.Columns.Contains("DoiTacPhone") Then
                        Dim colp As New DataGridViewTextBoxColumn()
                        colp.Name = "DoiTacPhone"
                        colp.HeaderText = "SĐT"
                        colp.ReadOnly = True
                        dgvReport.Columns.Add(colp)
                    End If

                    ' populate values per row
                    For Each r As DataGridViewRow In dgvReport.Rows
                        If r.IsNewRow Then Continue For
                        Try
                            Dim loai As String = If(r.Cells("Loại")?.Value?.ToString(), String.Empty)
                            Dim partner As String = String.Empty
                            Dim phone As String = String.Empty
                            If loai = "Nhập" Then
                                If dgvReport.Columns.Contains("Nhà cung cấp") Then partner = If(r.Cells("Nhà cung cấp")?.Value?.ToString(), String.Empty)
                                If dgvReport.Columns.Contains("SĐT nhà cung cấp") Then phone = If(r.Cells("SĐT nhà cung cấp")?.Value?.ToString(), String.Empty)
                            ElseIf loai = "Xuất" Then
                                If dgvReport.Columns.Contains("Khách hàng") Then partner = If(r.Cells("Khách hàng")?.Value?.ToString(), String.Empty)
                                If dgvReport.Columns.Contains("SĐT khách hàng") Then phone = If(r.Cells("SĐT khách hàng")?.Value?.ToString(), String.Empty)
                            End If

                            r.Cells("DoiTac").Value = partner
                            r.Cells("DoiTacPhone").Value = phone
                        Catch
                            ' ignore per-row errors
                        End Try
                    Next

                    ' hide the original specific columns
                    If dgvReport.Columns.Contains("Nhà cung cấp") Then dgvReport.Columns("Nhà cung cấp").Visible = False
                    If dgvReport.Columns.Contains("SĐT nhà cung cấp") Then dgvReport.Columns("SĐT nhà cung cấp").Visible = False
                    If dgvReport.Columns.Contains("Khách hàng") Then dgvReport.Columns("Khách hàng").Visible = False
                    If dgvReport.Columns.Contains("SĐT khách hàng") Then dgvReport.Columns("SĐT khách hàng").Visible = False

                    ' place the shared columns near the end or after Thành tiền
                    Try
                        Dim idx As Integer = -1
                        If dgvReport.Columns.Contains("Thành tiền") Then idx = dgvReport.Columns("Thành tiền").Index
                        If idx >= 0 Then
                            dgvReport.Columns("DoiTac").DisplayIndex = idx + 1
                            dgvReport.Columns("DoiTacPhone").DisplayIndex = idx + 2
                        End If
                    Catch
                    End Try
                End If
            Catch
                ' ignore
            End Try
        Catch
            ' ignore
        End Try
    End Sub

    Private Sub grpFilters_Enter(sender As Object, e As EventArgs) Handles grpFilters.Enter

    End Sub
End Class