Imports System.Data.OleDb


Public Class Frm_TISI_Report

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Report As OleDbConnection
    Dim OLEDB_Comm_Report As OleDbCommand
    Dim OLEDB_Dr_Report As OleDbDataReader

    Dim OLEDB_Comm_OERE As OleDbCommand
    Dim OLEDB_Dr_OERE As OleDbDataReader

    Dim OLEDB_Comm_Name As OleDbCommand
    Dim OLEDB_Dr_Name As OleDbDataReader

    Dim OLEDB_Conn_Report_Name_C As OleDbConnection
    Dim OLEDB_Comm_Report_Name_C As OleDbCommand
    Dim OLEDB_Dr_Report_Name_C As OleDbDataReader

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim OLEDB_Conn_Import As OleDbConnection
    Dim OLEDB_Comm_Import As OleDbCommand
    Dim OLEDB_Dr_Import As OleDbDataReader

    Dim TISI_Data_Import As New List(Of IFSData)
    Dim TISI_Data_Export As New List(Of IFSData)

    Dim TISI_Data_Back_UP As New List(Of IFSData)

    Dim OLEDB_Conn_Export As OleDbConnection
    Dim OLEDB_Comm_Export As OleDbCommand
    Dim OLEDB_Dr_Export As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Dr_Update As OleDbDataReader
    Dim OLEDB_Transection_Update As OleDbTransaction

    Dim OLEDB_Conn_Data_OERE As OleDbConnection
    Dim OLEDB_Comm_Data_OERE As OleDbCommand
    Dim OLEDB_Dr_Data_OERE As OleDbDataReader

    Private Sub Btn_Import_Click(sender As Object, e As EventArgs) Handles Btn_Import.Click

    End Sub

    Private Sub Frm_TISI_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub

    Private Sub Timer_Load_DG_Tick(sender As Object, e As EventArgs) Handles Timer_Load_DG.Tick


    End Sub

    Private Sub Chk_Dated_From_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_From.CheckedChanged


    End Sub

    Private Sub Chk_Dated_To_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_To.CheckedChanged



    End Sub

    Private Sub Reset_FormTISIREPORT()


    End Sub


    Private Sub DG_Master_Header()


    End Sub


    Private Sub txt_Dated_From_ValueChanged(sender As Object, e As EventArgs) Handles txt_Dated_From.ValueChanged

    End Sub

    Private Sub txt_Dated_To_ValueChanged(sender As Object, e As EventArgs) Handles txt_Dated_To.ValueChanged

    End Sub




    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click



    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click


    End Sub

    Private Sub SEARCH_TISI_ALL()


    End Sub


    Private Sub DG_Master_Detail()


    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click

    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click

    End Sub

    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click



    End Sub

    Private Sub DG_Master_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellContentClick


    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click


    End Sub

    Private Sub Btn_Back_Click(sender As Object, e As EventArgs) Handles Btn_Back.Click



    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click


    End Sub


    Private Sub Reset_Form(RPC)


    End Sub




End Class