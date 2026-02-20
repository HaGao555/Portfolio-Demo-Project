Imports System.Data.OleDb

Public Class Frm_Summary_Report

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    Dim Status_Load_Table As String = "L"

    Private Sub Frm_Summary_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub btn_Reload_Click(sender As Object, e As EventArgs) Handles btn_Reload.Click


    End Sub

    Private Sub Chk_Dated_From_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_From.CheckedChanged


    End Sub

    Private Sub Chk_Dated_To_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_Dated_To.CheckedChanged


    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click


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


    Dim OLEDB_Conn_IFS_Import As OleDbConnection
    Dim OLEDB_Comm_IFS_Import As OleDbCommand
    Dim OLEDB_Dr_IFS_Import As OleDbDataReader

    Private Function Calculate_IFS_Onhend(Dated_S As DateTime, Part_S As String) As Decimal


        Return 0


    End Function





    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

    End Sub

    Private Function Get_Lastdate_M(ByVal LDM As DateTime) As String

        Return ""
    End Function

    Private Sub Btn_Export_Excel_Click(sender As Object, e As EventArgs) Handles Btn_Export_Excel.Click


    End Sub


End Class