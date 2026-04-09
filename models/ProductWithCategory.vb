' DTO để hiển thị danh sách sản phẩm kèm tên nhóm (không map bảng)
Public Class ProductWithCategory
    Public Property Id As Guid
    Public Property Product_Code As String
    Public Property Name As String
    Public Property Category_Id As Guid
    Public Property CategoryName As String
    Public Property Unit As String
    Public Property Created_At As DateTime
    Public Property Is_Deleted As Boolean
End Class
