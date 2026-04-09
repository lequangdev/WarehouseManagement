Imports System.ComponentModel.DataAnnotations.Schema

<Table("Import_Order_Details")>
Public Class Import_Order_Detail

    Public Property Id As Guid
    Public Property Import_Order_Id As Guid
    Public Property Product_Id As Guid
    Public Property Quantity As Integer
    Public Property Unit_Price As Decimal
    Public Property Total_Price As Decimal

End Class