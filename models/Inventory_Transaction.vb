Imports System.ComponentModel.DataAnnotations.Schema

<Table("Inventory_Transactions")>
Public Class Inventory_Transaction

    Public Property Id As Guid
    Public Property Product_Id As Guid
    Public Property Transaction_Type As String
    Public Property Quantity As Integer
    Public Property Reference_Id As Guid
    Public Property Note As String
    Public Property Created_At As DateTime

End Class