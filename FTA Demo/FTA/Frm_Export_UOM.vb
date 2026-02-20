Imports System.Data.OleDb
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Frm_Export_UOM

    Dim OLEDB_Conn_Excel As OleDbConnection
    Dim OLEDB_Comm_Excel As OleDbCommand
    Dim OLEDB_Dr_Excel As OleDbDataReader

    Dim dDate_Current As DateTime
    Dim iCount_Export As Integer
    Dim iProgress_Worker As Integer

    Dim AppExcel As Object

    Private Sub Frm_Export_UOM_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDateEmpty = Create_DateEmpty()

        lbl_Percen.Text = ""
        lbl_Remain.Text = ""
        lbl_Result.Text = ""

        Control.CheckForIllegalCrossThreadCalls = False

    End Sub

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click

        dDate_Current = Now()

        Btn_Export.Enabled = False

        Run_BG_Expot.RunWorkerAsync()

    End Sub

    Private Sub Run_BG_Expot_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Run_BG_Expot.DoWork

        Call Call_Excel_Header_Row()

    End Sub

    Private Function Get_Count_Header_Excel(ByVal sSql_Excel_Search As String) As Integer

        Dim iCount_Excel_Row As Integer = 0


        Return iCount_Excel_Row

    End Function

    Private Sub Drawing_Excel_Style_Column(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)

        With AppExcel.Cells(iiStartRow, iiCol_Add)
            ' ตั้งค่า Interior (พื้นหลัง) เป็น Misty Rose
            .Interior.Color = RGB(255, 228, 225) ' Misty Rose color
            .Font.Color = RGB(0, 0, 0) ' สีตัวอักษรเป็นสีแดงเข้มเพื่อความคมชัด
            .Font.Bold = True
            .VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            ' ตั้งค่าเส้นขอบแบบ Continuous
            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            .Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
        End With

    End Sub

    Private Sub Drawing_Excel_Style_Row(ByVal iiStartRow As Integer, ByVal iiCol_Add As Integer)

        With AppExcel.Cells(iiStartRow, iiCol_Add)
            ' ตั้งค่า Interior (พื้นหลัง) เป็น Misty Rose
            .Interior.Color = RGB(255, 255, 255) ' Misty Rose color
            .Font.Color = RGB(0, 0, 0) ' สีตัวอักษรเป็นสีแดงเข้มเพื่อความคมชัด
            .HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft

            ' ตั้งค่าเส้นขอบแบบ Dot
            .Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlDot
            .Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlDot
        End With

    End Sub


    Private Sub Call_Excel_Header_Row()

        iCount_Export = Get_Count_Header_Excel(sSql_Export_Master_UOM_Excel_Count)

        ' -- Variable for Progress Report UI ( Start ) --
        Dim iPercen_Result As Integer = 0
        Dim iRemain_Qty As Integer = 0
        Dim iTime_PerQty As Integer = 0
        Dim dTimeRemaining As DateTime = Now()
        Dim dTimeNowUpdate As DateTime = Now()
        'lbl_Start.Text = dTimeRemaining.ToString("dd/MM/yyyy HH:mm:ss")
        Dim iRound_TimeRemaining As Integer = 0

        iProgress_Worker = 0
        ProgressBar_Excel.Minimum = 0
        ProgressBar_Excel.Maximum = iCount_Export
        ProgressBar_Excel.Value = 0

        ' -- Variable for Progress Report UI ( End ) --

        AppExcel = New Excel.Application
        AppExcel = CreateObject("Excel.Application")
        AppExcel.Workbooks.Add()
        AppExcel.Sheets(1).Name = "Master Unit Meas"

        Dim xRow As Integer = 0
        Dim xCol As Integer = 0

        xRow = xRow + 1
        xCol = 1

        AppExcel.Cells(xRow, xCol) = "Master Unit Meas"
        AppExcel.Cells(xRow, xCol).Font.Size = 16
        AppExcel.Cells(xRow, xCol).Font.Bold = True



        If OLEDB_Dr_Excel.HasRows Then

            ' Header Start

            xRow = xRow + 1
            xCol = 1

            AppExcel.Cells(xRow, xCol) = "  No.  "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            AppExcel.Cells(xRow, xCol) = "  หน่วยที่ใช้ในระบบ  "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            AppExcel.Cells(xRow, xCol) = "  IFS UOM  "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Dim iRow_Number As Integer = 0

            While OLEDB_Dr_Excel.Read

                xRow = xRow + 1
                xCol = 1

                AppExcel.Cells(xRow, xCol) = Trim(OLEDB_Dr_Excel("No") & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                AppExcel.Cells(xRow, xCol) = Trim(OLEDB_Dr_Excel("IFS_UOM_TH") & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                AppExcel.Cells(xRow, xCol) = Trim(OLEDB_Dr_Excel("IFS_UOM_EN") & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                AppExcel.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                AppExcel.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                ' -- Progress Report UI --

                iProgress_Worker = iProgress_Worker + 1
                lbl_Result.Text = iProgress_Worker & " / " & iCount_Export


                ProgressBar_Excel.Value = ProgressBar_Excel.Value + 1

                iPercen_Result = Calculator_To_PerCen(iCount_Export, iProgress_Worker)


                If iProgress_Worker > 1 Then

                    If iRound_TimeRemaining >= 40 Then

                        dTimeNowUpdate = Now()
                        iTime_PerQty = Calculator_Time_To_Second(dTimeRemaining, dTimeNowUpdate)

                        If iProgress_Worker <= iCount_Export Then
                            iRemain_Qty = iCount_Export - iProgress_Worker
                        Else
                            iRemain_Qty = 0
                        End If


                        iRemain_Qty = IIf(iRemain_Qty <= iRound_TimeRemaining, 1, Math.Round(iRemain_Qty / iRound_TimeRemaining))

                        iTime_PerQty = iTime_PerQty * iRemain_Qty

                        dTimeRemaining = dTimeNowUpdate

                        lbl_Remain.Text = "Time remaining : About " & Get_Time_Format(iTime_PerQty) & " "

                        iRound_TimeRemaining = 0

                    End If

                Else
                    lbl_Remain.Text = "Time remaining : ... "
                End If

                lbl_Percen.Text = iPercen_Result & "%"

                iRound_TimeRemaining = iRound_TimeRemaining + 1

                ' -- Progress Report UI --

            End While

            ' Detial End

            'AppExcel.range(AppExcel.Cells(1, 1), AppExcel.Cells(xRow, 25)).NumberFormat = "@"
            AppExcel.range(AppExcel.Cells(2, 1), AppExcel.Cells(xRow, 3)).Columns.AutoFit()
            AppExcel.range(AppExcel.Cells(2, 1), AppExcel.Cells(xRow, 3)).Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            AppExcel.range(AppExcel.Cells(2, 1), AppExcel.Cells(xRow, 3)).Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
            AppExcel.range(AppExcel.Cells(2, 1), AppExcel.Cells(xRow, 3)).Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            AppExcel.range(AppExcel.Cells(2, 1), AppExcel.Cells(xRow, 3)).Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous

        Else

        End If

        OLEDB_Dr_Excel.Close()
        OLEDB_Conn_Excel.Close()
        OLEDB_Conn_Excel.Dispose()
        OLEDB_Conn_Excel = Nothing

        AppExcel.DisplayAlerts = False
        'AppExcel.Sheets(1).SaveAs(sMyFile)
        'AppExcel.Workbooks.Close()
        AppExcel.ActiveWindow.WindowState = Excel.XlWindowState.xlMaximized
        AppExcel.Visible = True

        lbl_Percen.Text = "100%"
        lbl_Remain.Text = "Time remaining : Completed "
        'lbl_End.Text = Now().ToString("yyyy-MM-dd HH:mm:ss")
        ProgressBar_Excel.Value = iCount_Export
        'MsgBox("Data Exported Successfully.")
        MessageBox.Show("Exported Successfully. Start at : " & dDate_Current.ToString("HH:mm") & " End at : " & Now.ToString("HH:mm"), "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Close()

    End Sub






End Class