Imports System.Data.OleDb

Public Class Frm_Import_IFS_Data

    Dim OLEDB_Conn_DupC As OleDbConnection
    Dim OLEDB_Comm_DupC As OleDbCommand
    Dim OLEDB_DupC As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn_IFS_Import As OleDbConnection
    Dim OLEDB_Comm_IFS_Import As OleDbCommand
    Dim OLEDB_Dr_IFS_Import As OleDbDataReader
    Dim iProgress_Worker As Integer

    Dim TISI_Data_Import As New List(Of IFSData)
    Dim TISI_Data_Export As New List(Of IFSData)
    Private Sub Frm_Import_IFS_Data_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub

    Private Sub Chk_From_Date_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_From_Date.CheckedChanged


    End Sub


    Private Sub Btn_Import_Click(sender As Object, e As EventArgs) Handles Btn_Import.Click



    End Sub


    Private Sub Start_Import_IFS_Data()




    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

    End Sub


End Class