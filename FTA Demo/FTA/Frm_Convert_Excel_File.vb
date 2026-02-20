Imports System.Data.OleDb
Imports OfficeOpenXml
Imports System.IO
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Collections.Generic

Public Class Frm_Convert_Excel_File

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Convert_Excel_File_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ToolTip1.SetToolTip(Btn_Upload_File, "Upload File Excel")

        Call Get_Vender()


    End Sub

    Function ColumnLetterToNumber(columnLetter As String) As Integer
        Dim columnNumber As Integer = 0
        For i As Integer = 0 To columnLetter.Length - 1
            columnNumber *= 26
            columnNumber += Asc(columnLetter(i)) - Asc("A"c) + 1
        Next
        Return columnNumber
    End Function

    Dim OLEDB_Conn_Get_Vender As OleDbConnection
    Dim OLEDB_Comm_Get_Vender As OleDbCommand
    Dim OLEDB_Dr_Get_Vender As OleDbDataReader

    Public Sub Get_Vender()

    End Sub

    Private Sub Btn_Upload_File_Click(sender As Object, e As EventArgs) Handles Btn_Upload_File.Click

    End Sub

    Function RemoveInvisibleCharacters(input As String) As String

    End Function









End Class