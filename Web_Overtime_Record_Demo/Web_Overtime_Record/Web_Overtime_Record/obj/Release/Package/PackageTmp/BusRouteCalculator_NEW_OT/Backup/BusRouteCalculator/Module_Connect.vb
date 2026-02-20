Imports System.Data
Imports System.Data.OleDb
Public Module Module_Connect
    Dim OLEDB_Conn2 As OleDbConnection = Nothing
    Dim OLEDB_Comm2 As OleDbCommand
    Dim OLEDB_Trans As OleDbTransaction
    Dim UpdateStatus As String
    Dim SqlTemp As String
    Dim OLEDB_Ds As DataSet
    Dim OLEDB_Da As OleDbDataAdapter
    Dim OLEDB_Dr As OleDbDataReader



    Public Function OLEDB_Query(ByVal ConnectionString As String, ByVal ParamArray Sql() As String) As String
        UpdateStatus = ""
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnectionString)
            OLEDB_Conn2.Open()
            OLEDB_Trans = OLEDB_Conn2.BeginTransaction()
        Catch ex As Exception
            UpdateStatus = ex.Message
            Return UpdateStatus
        End Try

        Try
            For Each SqlTemp In Sql
                OLEDB_Comm2 = New OleDbCommand(SqlTemp, OLEDB_Conn2, OLEDB_Trans)
                OLEDB_Comm2.ExecuteNonQuery()
            Next
            OLEDB_Trans.Commit()
        Catch ex As Exception
            OLEDB_Trans.Rollback()
            UpdateStatus = ex.Message
            If InStr(UpdateStatus, "PRIMARY KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  Key is duplicate !"
            ElseIf InStr(UpdateStatus, "COLUMN FOREIGN KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No Key !"
            ElseIf InStr(UpdateStatus, "DELETE statement conflicted with COLUMN REFERENCE constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No delete data !"
            End If
        Finally
            OLEDB_Conn2.Close()
            OLEDB_Conn2.Dispose()
            OLEDB_Conn2 = Nothing
        End Try
        Return UpdateStatus
    End Function


    Public Function OLEDB_Query(ByVal ConnectionString As String, ByVal Sql As ArrayList) As String
        UpdateStatus = ""
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnectionString)
            OLEDB_Conn2.Open()
            OLEDB_Trans = OLEDB_Conn2.BeginTransaction()
        Catch ex As Exception
            UpdateStatus = ex.Message
            Return UpdateStatus
        End Try

        Try
            For Each SqlTemp In Sql
                OLEDB_Comm2 = New OleDbCommand(SqlTemp, OLEDB_Conn2, OLEDB_Trans)
                OLEDB_Comm2.ExecuteNonQuery()
            Next
            OLEDB_Trans.Commit()
        Catch ex As Exception
            OLEDB_Trans.Rollback()
            UpdateStatus = ex.Message
            If InStr(UpdateStatus, "PRIMARY KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  Key is duplicate !"
            ElseIf InStr(UpdateStatus, "COLUMN FOREIGN KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No Key !"
            ElseIf InStr(UpdateStatus, "DELETE statement conflicted with COLUMN REFERENCE constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No delete data !"
            End If
        Finally
            OLEDB_Conn2.Close()
            OLEDB_Conn2.Dispose()
            OLEDB_Conn2 = Nothing
        End Try
        Return UpdateStatus
    End Function

    Public Function OLEDB_Get_Ds(ByVal ConnString As String, ByVal Sql As String, ByVal DataSetName As String) As DataSet
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnString)
            OLEDB_Conn2.Open()

            OLEDB_Ds = New DataSet
            OLEDB_Da = New OleDbDataAdapter(Sql, OLEDB_Conn2)
            OLEDB_Da.Fill(OLEDB_Ds, DataSetName)

            OLEDB_Conn2.Close()
            OLEDB_Conn2.Dispose()
            OLEDB_Conn2 = Nothing

            Return OLEDB_Ds

        Catch ex As Exception
            UpdateStatus = ex.Message
        End Try
    End Function


    Public Function OLEDB_Get_Dr(ByVal ConnString As String, ByVal Sql As String) As OleDbDataReader
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnString)
            OLEDB_Conn2.Open()

            OLEDB_Comm2 = New OleDbCommand(Sql, OLEDB_Conn2)
            OLEDB_Dr = OLEDB_Comm2.ExecuteReader()

            Return OLEDB_Dr

        Catch ex As Exception
            UpdateStatus = ex.Message
        End Try
    End Function
    Public Function OLEDB_Update(ByVal ConnectionString As String, ByVal ParamArray Sql() As String) As String
        UpdateStatus = ""
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnectionString)
            OLEDB_Conn2.Open()
            OLEDB_Trans = OLEDB_Conn2.BeginTransaction()
        Catch ex As Exception
            UpdateStatus = ex.Message
            Return UpdateStatus
        End Try

        Try
            For Each SqlTemp In Sql
                OLEDB_Comm2 = New OleDbCommand(SqlTemp, OLEDB_Conn2, OLEDB_Trans)
                OLEDB_Comm2.ExecuteNonQuery()
            Next
            OLEDB_Trans.Commit()
        Catch ex As Exception
            OLEDB_Trans.Rollback()
            UpdateStatus = ex.Message
            If InStr(UpdateStatus, "PRIMARY KEY constraint") <> 0 Then
                UpdateStatus = Err.Number & ":Key is duplicate !"
            ElseIf InStr(UpdateStatus, "COLUMN FOREIGN KEY constraint") <> 0 Then
                UpdateStatus = Err.Number & ":No Key !"
            ElseIf InStr(UpdateStatus, "DELETE statement conflicted with COLUMN REFERENCE constraint") <> 0 Then
                UpdateStatus = Err.Number & ":No delete data !"
            End If
        Finally
            OLEDB_Conn2.Close()
            OLEDB_Conn2.Dispose()
            OLEDB_Conn2 = Nothing
        End Try
        Return UpdateStatus
    End Function

    Public Function OLEDB_Update(ByVal ConnectionString As String, ByVal Sql As ArrayList) As String
        UpdateStatus = ""
        Try
            OLEDB_Conn2 = New OleDbConnection(ConnectionString)
            OLEDB_Conn2.Open()
            OLEDB_Trans = OLEDB_Conn2.BeginTransaction()
        Catch ex As Exception
            UpdateStatus = ex.Message
            Return UpdateStatus
        End Try

        Try
            For Each SqlTemp In Sql
                OLEDB_Comm2 = New OleDbCommand(SqlTemp, OLEDB_Conn2, OLEDB_Trans)
                OLEDB_Comm2.ExecuteNonQuery()
            Next
            OLEDB_Trans.Commit()
        Catch ex As Exception
            OLEDB_Trans.Rollback()
            UpdateStatus = ex.Message
            If InStr(UpdateStatus, "PRIMARY KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  Key is duplicate !"
            ElseIf InStr(UpdateStatus, "COLUMN FOREIGN KEY constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No Key !"
            ElseIf InStr(UpdateStatus, "DELETE statement conflicted with COLUMN REFERENCE constraint") <> 0 Then
                UpdateStatus = "Error Message  :  No delete data !"
            End If
        Finally
            OLEDB_Conn2.Close()
            OLEDB_Conn2.Dispose()
            OLEDB_Conn2 = Nothing
        End Try
        Return UpdateStatus
    End Function
End Module
