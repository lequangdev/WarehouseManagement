Imports System.ComponentModel.DataAnnotations.Schema

<Table("Suppliers")>
Public Class Supplier

    Public Property Id As Guid
    Public Property Name As String
    Public Property Address As String
    Public Property Phone As String
    Public Property Email As String
    Public Property Created_At As DateTime
    Public Property Is_Deleted As Boolean

End Class