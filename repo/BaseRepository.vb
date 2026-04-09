Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Reflection
Imports Dapper
Imports MySql.Data.MySqlClient

Public Class BaseRepository

    Private connStr As String =
    "Server=localhost;Port=3307;Database=qlkh_vb;Uid=root;Pwd=12345678;CharSet=utf8;"

    Private Function GetTableName(Of T)() As String

        Dim attr = GetType(T).GetCustomAttributes(GetType(TableAttribute), False).FirstOrDefault()

        If attr IsNot Nothing Then
            Return CType(attr, TableAttribute).Name
        End If

        Return GetType(T).Name.ToLower()

    End Function

    '================ INSERT =================
    Public Sub Insert(Of T)(entity As T)

        Dim tableName = GetTableName(Of T)()

        Dim props = GetType(T).GetProperties()

        Dim columns = String.Join(",", props.Select(Function(p) p.Name))
        Dim values = String.Join(",", props.Select(Function(p) "@" & p.Name))

        Dim sql = $"INSERT INTO {tableName} ({columns}) VALUES ({values})"

        Using conn As New MySqlConnection(connStr)
            conn.Execute(sql, entity)
        End Using

    End Sub


    '================ UPDATE =================

    Public Sub Update(Of T)(entity As T, id As Guid)

        Dim tableName = GetTableName(Of T)()

        Dim props = GetType(T).GetProperties().
            Where(Function(p) p.Name.ToLower() <> "id")

        Dim setClause = String.Join(",", props.Select(Function(p) $"{p.Name}=@{p.Name}"))

        Dim sql = $"UPDATE {tableName} SET {setClause} WHERE id=@id"

        Using conn As New MySqlConnection(connStr)
            conn.Execute(sql, entity)
        End Using

    End Sub


    '================ DELETE =================

    Public Sub Delete(Of T)(id As Guid)

        Dim tableName = GetTableName(Of T)()

        ' If the entity has a soft-delete column (Is_Deleted or is_deleted) perform soft delete
        Dim props = GetType(T).GetProperties()
        Dim delProp = props.FirstOrDefault(Function(p) p.Name = "Is_Deleted" Or p.Name = "is_deleted")

        If delProp IsNot Nothing Then
            Dim colName = delProp.Name
            Dim sql = $"UPDATE {tableName} SET {colName} = 1 WHERE id=@id"
            Using conn As New MySqlConnection(connStr)
                conn.Execute(sql, New With {.id = id})
            End Using
        Else
            Dim sql = $"DELETE FROM {tableName} WHERE id=@id"
            Using conn As New MySqlConnection(connStr)
                conn.Execute(sql, New With {.id = id})
            End Using
        End If

    End Sub


    '================ GET BY ID =================

    Public Function GetById(Of T)(id As Guid) As T

        Dim tableName = GetTableName(Of T)()


        Dim sql = $"SELECT * FROM {tableName} WHERE id=@id"

        Using conn As New MySqlConnection(connStr)
            Return conn.QueryFirstOrDefault(Of T)(sql, New With {.id = id})
        End Using

    End Function


    '================ GET ALL =================


    Public Function GetAll(Of T)() As List(Of T)

        Dim tableName = GetTableName(Of T)()

        Dim props = GetType(T).GetProperties()
        Dim delProp = props.FirstOrDefault(Function(p) p.Name = "Is_Deleted" Or p.Name = "is_deleted")

        Dim sql As String
        If delProp IsNot Nothing Then
            sql = $"SELECT * FROM {tableName} WHERE {delProp.Name} = 0"
        Else
            sql = $"SELECT * FROM {tableName}"
        End If

        Using conn As New MySqlConnection(connStr)
            Return conn.Query(Of T)(sql).ToList()
        End Using

    End Function

    Public Function Search(Of T)(filters As Dictionary(Of String, String)) As List(Of T)

        Dim tableName = GetTableName(Of T)()

        Dim whereClauses As New List(Of String)

        For Each key In filters.Keys
            whereClauses.Add($"{key} LIKE @{key}")
        Next

        Dim whereSql As String = ""

        If whereClauses.Count > 0 Then
            whereSql = "WHERE " & String.Join(" AND ", whereClauses)
        End If

        ' add soft-delete filter if present on model
        Dim props = GetType(T).GetProperties()
        Dim delProp = props.FirstOrDefault(Function(p) p.Name = "Is_Deleted" Or p.Name = "is_deleted")

        If delProp IsNot Nothing Then
            If String.IsNullOrWhiteSpace(whereSql) Then
                whereSql = "WHERE " & delProp.Name & " = 0"
            Else
                whereSql &= " AND " & delProp.Name & " = 0"
            End If
        End If

        Dim sql = $"SELECT * FROM {tableName} {whereSql}"

        Dim parameters As New DynamicParameters()

        For Each item In filters
            parameters.Add("@" & item.Key, "%" & item.Value & "%")
        Next

        Using conn As New MySqlConnection(connStr)
            Return conn.Query(Of T)(sql, parameters).ToList()
        End Using

    End Function
    '================ LOGIN ================='
    Public Function Login(username As String, password As String) As User

        Dim sql = "SELECT * FROM users WHERE username=@username AND password=@password LIMIT 1"

        Using conn As New MySqlConnection(connStr)
            Return conn.QueryFirstOrDefault(Of User)(sql, New With {
                .username = username,
                .password = password
            })
        End Using

    End Function
End Class