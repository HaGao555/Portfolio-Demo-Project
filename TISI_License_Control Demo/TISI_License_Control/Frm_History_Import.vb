Imports System.Data.OleDb

Public Class Frm_History_Import

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Private Sub Frm_History_Import_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Reset_FormHIS()



    End Sub

    Private Sub Chk_From_Date_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_From_Date.CheckedChanged


    End Sub

    Private Sub His_Im_Master_Header()



    End Sub

    Private Function Get_Count_Header_Row() As Integer



        Return 0

    End Function

    Private Sub His_Im_Master_Detail()

    End Sub

    Private Sub His_Im_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles His_Im_Master.CellClick

    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click


    End Sub
End Class