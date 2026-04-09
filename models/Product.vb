Imports System.ComponentModel.DataAnnotations.Schema

<Table("Products")>
Public Class Product

    Public Property Id As Guid
    Public Property Product_Code As String
    Public Property Name As String
    Public Property Category_Id As Guid
    Public Property Unit As String
    Public Property Created_At As DateTime
    Public Property Is_Deleted As Boolean

End Class