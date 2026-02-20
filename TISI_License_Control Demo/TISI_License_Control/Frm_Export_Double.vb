Imports System.Data.OleDb
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Frm_Export_Double

    Dim OLEDB_Conn_Excel As OleDbConnection
    Dim OLEDB_Comm_Excel As OleDbCommand
    Dim OLEDB_Dr_Excel As OleDbDataReader

    Dim dDate_Current As DateTime
    Dim iCount_Export As Integer
    Dim iProgress_Worker As Integer

    Dim AppExcel As Object
    Private Sub Frm_Export_Double_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click


    End Sub

    Private Sub Run_BG_Expot_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Run_BG_Expot.DoWork



    End Sub

    Private Function Get_Count_Header_Excel(ByVal sSql_Export_Excel_Double_Count As String) As Integer

        Return 0

    End Function

    Private Sub Drawing_Excel_Style_Column(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)



    End Sub

    Private Sub Drawing_Excel_Style_Row(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)


    End Sub

    Public Shared Function GetFrmDoubleExportReport() As Frm_Double_Export_Report
        Return Application.OpenForms.OfType(Of Frm_Double_Export_Report)().FirstOrDefault()
    End Function


    Private Sub Call_Excel_Header_Row()

    End Sub







End Class