Imports System.ComponentModel.DataAnnotations.Schema

<Table("Inventories")>
Public Class Inventory

    Public Property Id As Guid
    Public Property Product_Id As Guid
    Public Property Quantity As Integer
    Public Property Last_Updated As DateTime

End Class