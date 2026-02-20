Imports System.Data.OleDb

Public Class Frm_Create_Name_Save

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Report As OleDbConnection
    Dim OLEDB_Comm_Report As OleDbCommand
    Dim OLEDB_Dr_Report As OleDbDataReader

    Dim OLEDB_Comm_Name As OleDbCommand
    Dim OLEDB_Dr_Name As OleDbDataReader

    Dim OLEDB_Comm_OERE As OleDbCommand
    Dim OLEDB_Dr_OERE As OleDbDataReader

    Dim OLEDB_Conn_Data_Report As OleDbConnection
    Dim OLEDB_Comm_Data_Report As OleDbCommand
    Dim OLEDB_Dr_Data_Report As OleDbDataReader

    Dim OLEDB_Conn_Data_OERE As OleDbConnection
    Dim OLEDB_Comm_Data_OERE As OleDbCommand
    Dim OLEDB_Dr_Data_OERE As OleDbDataReader

    Dim OLEDB_Conn_Report_Name As OleDbConnection
    Dim OLEDB_Comm_Report_Name As OleDbCommand
    Dim OLEDB_Dr_Report_Name As OleDbDataReader

    Dim OLEDB_Conn_Report_Name_Select As OleDbConnection
    Dim OLEDB_Comm_Report_Name_Select As OleDbCommand
    Dim OLEDB_Dr_Report_Name_Select As OleDbDataReader

    Dim OLEDB_Conn_Report_Name_C As OleDbConnection
    Dim OLEDB_Comm_Report_Name_C As OleDbCommand
    Dim OLEDB_Dr_Report_Name_C As OleDbDataReader

    Dim OLEDB_Transection As OleDbTransaction

    Dim sSql_Report_Name As String
    Dim sSql_Report_Name_Select As String
    Dim sSql_Data_Report As String


    Private Sub btn_add_Click(sender As Object, e As EventArgs) Handles btn_add.Click


    End Sub

    Private Sub Reset_Form(RPC)



    End Sub

    Private Sub Frm_Create_Name_Save_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class