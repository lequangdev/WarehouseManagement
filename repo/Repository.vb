Imports Dapper
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Repository
    Inherits BaseRepository

    Private connString As String =
        "Server=localhost;Port=3307;Database=qlkh_vb;Uid=root;Pwd=12345678;CharSet=utf8;"

    ''' <summary>Báo cáo doanh thu chi tiết: Import_Order_Details + Products; trả về DataTable và tổng doanh thu cho chân trang.</summary>
    Public Function GetRevenueDetailReport(fromDate As DateTime, toDate As DateTime) As RevenueDetailReportResult
        Dim prm = New With {.from = fromDate, .to = toDate}
        Dim sqlDetails = "SELECT io.Export_Date AS Ngay, p.Product_Code AS MaSP, p.Name AS TenSP, p.Unit AS DonVi, d.Quantity AS SoLuong, d.Total_Price AS TongGia " &
            "FROM Export_Order_Details d INNER JOIN Export_Orders io ON d.Export_Order_Id = io.Id INNER JOIN Products p ON d.Product_Id = p.Id " &
            "WHERE io.Export_Date BETWEEN @from AND @to ORDER BY io.Export_Date"
        Dim sqlTotal = "SELECT IFNULL(SUM(Total_Amount),0) FROM Export_Orders WHERE Export_Date BETWEEN @from AND @to"

        Dim dt As New DataTable()
        dt.Columns.Add("Ngày", GetType(DateTime))
        dt.Columns.Add("Mã sản phẩm", GetType(String))
        dt.Columns.Add("Tên sản phẩm", GetType(String))
        dt.Columns.Add("Số lượng", GetType(Integer))
        dt.Columns.Add("Đơn vị", GetType(String))
        dt.Columns.Add("Tổng giá", GetType(Decimal))

        Using conn As New MySqlConnection(connString)
            Dim list = conn.Query(sqlDetails, prm).ToList()
            For Each r In list
                Dim dr = dt.NewRow()
                dr("Ngày") = CType(r.Ngay, DateTime)
                dr("Mã sản phẩm") = If(r.MaSP?.ToString(), "")
                dr("Tên sản phẩm") = If(r.TenSP?.ToString(), "")
                dr("Số lượng") = CInt(r.SoLuong)
                dr("Đơn vị") = If(r.DonVi?.ToString(), "")
                dr("Tổng giá") = CDec(r.TongGia)
                dt.Rows.Add(dr)
            Next
            Dim totalRevenue As Decimal = Convert.ToDecimal(conn.ExecuteScalar(sqlTotal, prm))
            Return New RevenueDetailReportResult With {.Details = dt, .TotalRevenue = totalRevenue}
        End Using
    End Function

    ''' <summary>Báo cáo tồn kho: Inventories JOIN Products — Mã hàng, Tên hàng, Số lượng, Đơn vị, Cập nhật lần cuối.</summary>
    Public Function GetInventory() As DataTable
        Dim sql As String = "SELECT p.Product_Code AS MaHang, p.Name AS TenHang, i.Quantity AS SoLuong, p.Unit AS DonVi, i.Last_Updated AS CapNhatLanCuoi " &
            "FROM Inventories i LEFT JOIN Products p ON i.Product_Id = p.Id ORDER BY p.Product_Code"

        Using conn As New MySqlConnection(connString)
            Dim list = conn.Query(sql).ToList()
            Dim dt As New DataTable()
            dt.Columns.Add("Mã hàng", GetType(String))
            dt.Columns.Add("Tên hàng", GetType(String))
            dt.Columns.Add("Số lượng", GetType(Integer))
            dt.Columns.Add("Đơn vị", GetType(String))
            dt.Columns.Add("Cập nhật lần cuối", GetType(DateTime))

            For Each row In list
                Dim dr = dt.NewRow()
                dr("Mã hàng") = If(row.MaHang?.ToString(), "")
                dr("Tên hàng") = If(row.TenHang Is Nothing, "(Không tên)", CStr(row.TenHang))
                dr("Số lượng") = If(row.SoLuong Is Nothing, 0, CInt(row.SoLuong))
                dr("Đơn vị") = If(row.DonVi?.ToString(), "")
                dr("Cập nhật lần cuối") = If(row.CapNhatLanCuoi Is Nothing, DateTime.MinValue, CType(row.CapNhatLanCuoi, DateTime))
                dt.Rows.Add(dr)
            Next

            Return dt
        End Using
    End Function

    Public Function GetImportExportByDateRange(fromDate As DateTime, toDate As DateTime) As DataTable
        Dim sql As String = "SELECT d.Date AS ReportDate, IFNULL(i.total,0) AS TotalImport, IFNULL(e.total,0) AS TotalExport " &
                            "FROM (SELECT DISTINCT DATE(Import_Date) AS Date FROM Import_Orders WHERE Import_Date BETWEEN @from AND @to " &
                            "UNION SELECT DISTINCT DATE(Export_date) FROM Export_Orders WHERE Export_date BETWEEN @from AND @to) d " &
                            "LEFT JOIN (SELECT DATE(Import_Date) AS dt, SUM(Total_Amount) AS total FROM Import_Orders WHERE Import_Date BETWEEN @from AND @to GROUP BY DATE(Import_Date)) i ON d.Date = i.dt " &
                            "LEFT JOIN (SELECT DATE(Export_date) AS dt, SUM(Total_Amount) AS total FROM Export_Orders WHERE Export_date BETWEEN @from AND @to GROUP BY DATE(Export_date)) e ON d.Date = e.dt " &
                            "ORDER BY d.Date"

        Using conn As New MySqlConnection(connString)
            Dim list = conn.Query(sql, New With {.from = fromDate, .to = toDate}).ToList()
            Dim dt As New DataTable()
            dt.Columns.Add("Ngày", GetType(Date))
            dt.Columns.Add("Tổng nhập", GetType(Decimal))
            dt.Columns.Add("Tổng xuất", GetType(Decimal))

            For Each row In list
                Dim dr = dt.NewRow()
                dr("Ngày") = CType(row.ReportDate, DateTime)
                dr("Tổng nhập") = CType(row.TotalImport, Decimal)
                dr("Tổng xuất") = CType(row.TotalExport, Decimal)
                dt.Rows.Add(dr)
            Next

            Return dt
        End Using
    End Function

    ''' <summary>Lấy danh sách sản phẩm kèm tên nhóm hàng (JOIN Product_Categories).</summary>
    Public Function GetProductsWithCategoryName() As List(Of ProductWithCategory)
        Dim sql As String = "SELECT p.Id, p.Product_Code, p.Name, p.Category_Id, c.Name AS CategoryName, p.Unit, p.Created_At, p.Is_Deleted " &
            "FROM Products p LEFT JOIN Product_Categories c ON p.Category_Id = c.Id " &
            "WHERE p.Is_Deleted = 0"
        Using conn As New MySqlConnection(connString)
            Return conn.Query(Of ProductWithCategory)(sql).ToList()
        End Using
    End Function

    ''' <summary>Tìm sản phẩm theo mã/tên, trả về kèm tên nhóm hàng.</summary>
    Public Function SearchProductsWithCategoryName(key As String) As List(Of ProductWithCategory)
        If String.IsNullOrWhiteSpace(key) Then Return GetProductsWithCategoryName()
        Dim sql As String = "SELECT p.Id, p.Product_Code, p.Name, p.Category_Id, c.Name AS CategoryName, p.Unit, p.Created_At, p.Is_Deleted " &
            "FROM Products p LEFT JOIN Product_Categories c ON p.Category_Id = c.Id " &
            "WHERE p.Is_Deleted = 0 AND (p.Name LIKE @key OR p.Product_Code LIKE @key)"
        Dim param = "%" & key.Trim() & "%"
        Using conn As New MySqlConnection(connString)
            Return conn.Query(Of ProductWithCategory)(sql, New With {.key = param}).ToList()
        End Using
    End Function

    ''' <summary>Báo cáo nhập-xuất: chi tiết từ Import_Order_Details, Export_Order_Details + Product; tổng nhập/xuất đưa ra chân trang.</summary>
    Public Function GetImportExportDetailReport(fromDate As DateTime, toDate As DateTime) As ImportExportDetailReportResult
        Dim prm = New With {.from = fromDate, .to = toDate}

        Dim sqlImport = "SELECT io.Import_Date AS Ngay, 'Nhập' AS Loai, p.Product_Code AS MaSP, p.Name AS TenSP, p.Unit AS DonVi, d.Quantity AS SoLuong, d.Total_Price AS ThanhTien, s.Name AS SupplierName, s.Phone AS SupplierPhone " &
            "FROM Import_Order_Details d INNER JOIN Import_Orders io ON d.Import_Order_Id = io.Id INNER JOIN Products p ON d.Product_Id = p.Id LEFT JOIN Suppliers s ON io.Supplier_Id = s.Id " &
            "WHERE io.Import_Date BETWEEN @from AND @to ORDER BY io.Import_Date"
        Dim sqlExport = "SELECT eo.Export_date AS Ngay, 'Xuất' AS Loai, p.Product_Code AS MaSP, p.Name AS TenSP, p.Unit AS DonVi, d.Quantity AS SoLuong, d.Total_Price AS ThanhTien, c.Name AS CustomerName, c.Phone AS CustomerPhone " &
            "FROM Export_Order_Details d INNER JOIN Export_Orders eo ON d.Export_Order_Id = eo.Id INNER JOIN Products p ON d.Product_Id = p.Id LEFT JOIN Customers c ON eo.Customer_Id = c.Id " &
            "WHERE eo.Export_date BETWEEN @from AND @to ORDER BY eo.Export_date"
        Dim sqlTotalImport = "SELECT IFNULL(SUM(Total_Amount),0) FROM Import_Orders WHERE Import_Date BETWEEN @from AND @to"
        Dim sqlTotalExport = "SELECT IFNULL(SUM(Total_Amount),0) FROM Export_Orders WHERE Export_date BETWEEN @from AND @to"

        Dim dt As New DataTable()
        dt.Columns.Add("Ngày", GetType(DateTime))
        dt.Columns.Add("Loại", GetType(String))
        dt.Columns.Add("Mã SP", GetType(String))
        dt.Columns.Add("Tên SP", GetType(String))
        dt.Columns.Add("Số lượng", GetType(Integer))
        dt.Columns.Add("Đơn vị", GetType(String))
        dt.Columns.Add("Thành tiền", GetType(Decimal))
        ' thêm cột nhà cung cấp / khách hàng
        dt.Columns.Add("Nhà cung cấp", GetType(String))
        dt.Columns.Add("SĐT nhà cung cấp", GetType(String))
        dt.Columns.Add("Khách hàng", GetType(String))
        dt.Columns.Add("SĐT khách hàng", GetType(String))

        Using conn As New MySqlConnection(connString)
            Dim listImp = conn.Query(sqlImport, prm).ToList()
            For Each r In listImp
                Dim dr = dt.NewRow()
                dr("Ngày") = CType(r.Ngay, DateTime)
                dr("Loại") = "Nhập"
                dr("Mã SP") = If(r.MaSP?.ToString(), "")
                dr("Tên SP") = If(r.TenSP?.ToString(), "")
                dr("Số lượng") = CInt(r.SoLuong)
                dr("Đơn vị") = If(r.DonVi?.ToString(), "")
                dr("Thành tiền") = CDec(r.ThanhTien)
                dr("Nhà cung cấp") = If(r.SupplierName Is Nothing, "", CStr(r.SupplierName))
                dr("SĐT nhà cung cấp") = If(r.SupplierPhone Is Nothing, "", CStr(r.SupplierPhone))
                dr("Khách hàng") = ""
                dr("SĐT khách hàng") = ""
                dt.Rows.Add(dr)
            Next
            Dim listExp = conn.Query(sqlExport, prm).ToList()
            For Each r In listExp
                Dim dr = dt.NewRow()
                dr("Ngày") = CType(r.Ngay, DateTime)
                dr("Loại") = "Xuất"
                dr("Mã SP") = If(r.MaSP?.ToString(), "")
                dr("Tên SP") = If(r.TenSP?.ToString(), "")
                dr("Số lượng") = CInt(r.SoLuong)
                dr("Đơn vị") = If(r.DonVi?.ToString(), "")
                dr("Thành tiền") = CDec(r.ThanhTien)
                dr("Nhà cung cấp") = ""
                dr("SĐT nhà cung cấp") = ""
                dr("Khách hàng") = If(r.CustomerName Is Nothing, "", CStr(r.CustomerName))
                dr("SĐT khách hàng") = If(r.CustomerPhone Is Nothing, "", CStr(r.CustomerPhone))
                dt.Rows.Add(dr)
            Next
            ' Sắp theo ngày
            dt.DefaultView.Sort = "Ngày"
            dt = dt.DefaultView.ToTable()

            Dim totalImport As Decimal = Convert.ToDecimal(conn.ExecuteScalar(sqlTotalImport, prm))
            Dim totalExport As Decimal = Convert.ToDecimal(conn.ExecuteScalar(sqlTotalExport, prm))

            Return New ImportExportDetailReportResult With {.Details = dt, .TotalImport = totalImport, .TotalExport = totalExport}
        End Using
    End Function

End Class

''' <summary>Kết quả báo cáo nhập-xuất: DataTable chi tiết + tổng nhập/xuất cho chân trang.</summary>
Public Class ImportExportDetailReportResult
    Public Property Details As DataTable
    Public Property TotalImport As Decimal
    Public Property TotalExport As Decimal
End Class

''' <summary>Kết quả báo cáo doanh thu chi tiết: DataTable (ngày, mã SP, tên SP, số lượng, tổng giá) + tổng doanh thu chân trang.</summary>
Public Class RevenueDetailReportResult
    Public Property Details As DataTable
    Public Property TotalRevenue As Decimal
End Class
