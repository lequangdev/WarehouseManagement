Imports System.ComponentModel.DataAnnotations.Schema

<Table("Customers")>
Public Class Customer
    Public Property Id As Guid
    Public Property Name As String
    Public Property Phone As String
    Public Property Email As String
    Public Property Address As String
    Public Property Created_At As DateTime
    Public Property is_deleted As Boolean

End Class