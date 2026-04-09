Imports System.ComponentModel.DataAnnotations.Schema

<Table("users")>
Public Class User

    Public Property id As Guid
    Public Property username As String
    Public Property password As String
    Public Property full_name As String
    Public Property role As String
    Public Property created_at As DateTime

End Class
