Imports System.ComponentModel.DataAnnotations.Schema

<Table("Import_Orders")>
Public Class Import_Order

    Public Property Id As Guid
    Public Property Code As String
    Public Property Supplier_Id As Guid
    Public Property Import_Date As DateTime
    Public Property Total_Amount As Decimal
    Public Property Created_At As DateTime

End Class