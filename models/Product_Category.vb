Imports System.ComponentModel.DataAnnotations.Schema

<Table("Product_Categories")>
Public Class Product_Category

    Public Property Id As Guid
    Public Property Name As String
    Public Property Description As String
    Public Property Created_At As DateTime

End Class
