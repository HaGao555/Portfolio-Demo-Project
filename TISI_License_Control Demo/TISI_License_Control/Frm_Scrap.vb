Imports System.Data.OleDb

Public Class Frm_Scrap

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim Primary_Parameter As Integer

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click



    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click



    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click


    End Sub

    Private Sub txt_Balance_KeyPress(sender As Object, e As KeyPressEventArgs)

    End Sub

    Private Sub PARENT_QTY_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_PARENT_QTY.KeyPress

    End Sub

    Private Sub txt_Qty_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_QUANTITY.KeyPress

    End Sub

    Private Sub Frm_Scrap_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Timer_Load_DG_Tick(sender As Object, e As EventArgs) Handles Timer_Load_DG.Tick



    End Sub

    Private Sub Get_Value_Input()




    End Sub

    Private Sub Chk_Report_Tisi_Date_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Report_Tisi_Date.CheckedChanged


    End Sub

    Private Sub Chk_Dated_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated.CheckedChanged



    End Sub

    Private Sub Chk_Tisi_Submit_Date_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Tisi_Submit_Date.CheckedChanged



    End Sub

    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click

    End Sub

    Private Sub Reset_Value_GetNow()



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

    Private Sub DG_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellClick


    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click

    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click


    End Sub

    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click


    End Sub


End Class