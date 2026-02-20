Imports System.Data.OleDb


Public Class Frm_IFS_Data

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim OLEDB_Conn_Import As OleDbConnection
    Dim OLEDB_Comm_Import As OleDbCommand
    Dim OLEDB_Dr_Import As OleDbDataReader

    Dim TISI_Data_Import As New List(Of IFSData)
    Dim TISI_Data_Export As New List(Of IFSData)

    Dim OLEDB_Conn_Export As OleDbConnection
    Dim OLEDB_Comm_Export As OleDbCommand
    Dim OLEDB_Dr_Export As OleDbDataReader

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim Status_Load_Table As String = "L"

    Private Sub Btn_Import_Click(sender As Object, e As EventArgs) Handles Btn_Import.Click

    End Sub

    Private Sub Frm_IFS_Data_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Get_Value_Input()

    End Sub

    Public Sub LoadData()

    End Sub


    Private Sub Reset_Form_Frm_IFS_Data()

    End Sub



    Private Sub DG_Master_Header()



    End Sub

    Private Function Get_Count_Header_Row() As Integer



        Return 0

    End Function


    Private Sub DG_Master_Detail()


    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click



    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click

    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click



    End Sub
    Private Sub Chk_Dated_From_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_From.CheckedChanged


    End Sub

    Private Sub Chk_Dated_To_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_To.CheckedChanged


    End Sub



    Private Sub Btn_Calculate_Click(sender As Object, e As EventArgs) Handles Btn_Calculate.Click

    End Sub

    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click


    End Sub

    Private Sub Update_Data_Import(Update_Import As IFSData)





    End Sub

    Private Sub txt_Dated_From_ValueChanged(sender As Object, e As EventArgs) Handles txt_Dated_From.ValueChanged

    End Sub

    Private Sub txt_Dated_To_ValueChanged(sender As Object, e As EventArgs) Handles txt_Dated_To.ValueChanged


    End Sub

    Dim Row_F As Integer = 0

    Private Sub DG_Master_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellContentClick



    End Sub



End Class