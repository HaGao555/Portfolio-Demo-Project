Imports System.Data.OleDb

Public Class Frm_Double_Export_Report

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim Status_Load_Table As String = "L"

    Private Sub Frm_Double_Export_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click



    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click



    End Sub

    Private Sub Reset_Form_Double()



    End Sub

    Private Sub Chk_Date_Import_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Date_Import.CheckedChanged



    End Sub

    Private Sub Chk_Dated_From_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_From.CheckedChanged



    End Sub

    Private Sub Chk_Dated_To_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_To.CheckedChanged



    End Sub

    Private Sub DG_Master_RowPostPaint(sender As Object, e As DataGridViewRowPostPaintEventArgs) Handles DG_Master.RowPostPaint

    End Sub

    Private Sub DG_Master_Header()



    End Sub

    Private Function Get_Count_Header_Row() As Integer

        Return 0

    End Function


    Private Sub DG_Master_Detail()



    End Sub

    Dim Row_F As Integer = 0

    Private Sub DG_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellClick



    End Sub


    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click



    End Sub

    Private Sub Btn_Recycle_Bin_Click(sender As Object, e As EventArgs) Handles Btn_Recycle_Bin.Click


    End Sub

    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click

    End Sub


End Class