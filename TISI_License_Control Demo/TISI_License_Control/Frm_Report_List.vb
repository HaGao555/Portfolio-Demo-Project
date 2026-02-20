Imports System.Data.OleDb

Public Class Frm_Report_List

    Dim OLEDB_Conn2 As OleDbConnection
    Dim OLEDB_Comm2 As OleDbCommand
    Dim OLEDB_Dr2 As OleDbDataReader

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn_Report As OleDbConnection
    Dim OLEDB_Comm_Report As OleDbCommand
    Dim OLEDB_Dr_Report As OleDbDataReader

    Dim OLEDB_Comm_Name As OleDbCommand
    Dim OLEDB_Dr_Name As OleDbDataReader

    Dim OLEDB_Comm_OERE As OleDbCommand
    Dim OLEDB_Dr_OERE As OleDbDataReader

    Dim TISI_Data_Report As New List(Of IFSData)

    Private Sub Frm_Report_List_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click



    End Sub


    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

    End Sub

    Private Sub Chk_Im_Date_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Im_Date.CheckedChanged



    End Sub

    Private Sub Reset_Form()



    End Sub

    Private Sub DG_Master_Header()



    End Sub

    Private Function Get_Count_Header_Row() As Integer

        Return 0

    End Function

    Private Sub DG_Master_Detail()


    End Sub

    Private Sub Im_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellClick

    End Sub


End Class