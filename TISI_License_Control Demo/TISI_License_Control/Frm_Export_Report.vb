Imports System.Data.OleDb
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Frm_Export_Report

    Dim OLEDB_Conn_Excel As OleDbConnection
    Dim OLEDB_Comm_Excel As OleDbCommand
    Dim OLEDB_Dr_Excel As OleDbDataReader

    Dim dDate_Current As DateTime
    Dim iCount_Export As Integer
    Dim iProgress_Worker As Integer

    Dim AppExcel As Object

    Private Sub Frm_Export_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click

    End Sub

    Private Sub Run_BG_Expot_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Run_BG_Expot.DoWork



    End Sub

    Private Function Get_Count_Header_Excel_RP(ByVal RP_Data_Count As String) As Integer



        Return 0

    End Function

    Private Sub Drawing_Excel_Style_Column(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)

        With AppExcel.Cells(iiStartRow, iiCol_Add)
            '.Style = "Good"
            .Interior.Color = RGB(0, 112, 192)
            .Font.Color = RGB(255, 255, 0)
            .Font.Bold = True
            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            '.Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
        End With

    End Sub

    Private Sub Drawing_Excel_Style_Column2(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)

        With AppExcel.Cells(iiStartRow, iiCol_Add)
            '.Style = "Good"
            .Interior.Color = RGB(255, 102, 102)
            .Font.Color = RGB(255, 255, 0)
            .Font.Bold = True
            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            '.Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
        End With

    End Sub

    Private Sub Drawing_Excel_Style_Row(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)

        With AppExcel.Cells(iiStartRow, iiCol_Add)
            '.Style = "Good"
            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlDot
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlDot
            .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            '.Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous
            '.Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
        End With

    End Sub


    Private Sub Call_Excel_Header_Row()



    End Sub


End Class