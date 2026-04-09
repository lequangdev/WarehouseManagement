Imports System.ComponentModel.DataAnnotations.Schema

<Table("Export_Orders")>
Public Class Export_Order

    Public Property Id As Guid
    Public Property Code As String
    Public Property Customer_id As Guid
    Public Property Export_date As DateTime
    Public Property Total_Amount As Decimal
    Public Property Created_At As DateTime

End Class