Imports System.Data.OleDb
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Frm_Export_FTA

    Dim OLEDB_Conn_Excel As OleDbConnection
    Dim OLEDB_Comm_Excel As OleDbCommand
    Dim OLEDB_Dr_Excel As OleDbDataReader

    Dim dDate_Current As DateTime
    Dim iCount_Export As Integer
    Dim iCount_Export_S2 As Integer
    Dim iProgress_Worker As Integer

    Dim AppExcel As Object

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Export_FTA_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDateEmpty = Create_DateEmpty()

        lbl_Percen.Text = ""
        lbl_Remain.Text = ""
        lbl_Result.Text = ""

        Control.CheckForIllegalCrossThreadCalls = False

    End Sub

    '<----------------------------------------- Save Function -------------------------------------------------->

    Dim OLEDB_Conn_Save As OleDbConnection
    Dim OLEDB_Save_Trans As OleDbTransaction

    Dim OLEDB_Comm_Save_Report_FTA As OleDbCommand
    Dim OLEDB_Comm_Save_Material As OleDbCommand
    Dim OLEDB_Comm_Save_Bom As OleDbCommand

    Dim OLEDB_Comm_Get_MR As OleDbCommand
    Dim OLEDB_Dr_Get_MR As OleDbDataReader

    Private Sub Save_Data()

        Dim Report_Name As String = PARENT_PART_NO_P & "_" & LAST_APPROVE_DATE_P.ToString("ddMMyyyy")
        Dim Date_Now As DateTime = Get_DateNow_From_Server()

    End Sub

    '<----------------------------------------- Export Function -------------------------------------------------->

    Private Sub Export_Report()

        dDate_Current = Now()
        Btn_Export.Enabled = False
        Run_BG_Expot.RunWorkerAsync()

    End Sub

    Private Sub Run_BG_Expot_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles Run_BG_Expot.DoWork

        Call Call_Excel_Header_Row()

    End Sub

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

        iCount_Export = IFS_M_JOIN_UOM.Count
        iCount_Export_S2 = Data_IFS_B.Count

        Dim iPercen_Result As Integer = 0
        Dim iRemain_Qty As Integer = 0
        Dim iTime_PerQty As Integer = 0
        Dim dTimeRemaining As DateTime = Now()
        Dim dTimeNowUpdate As DateTime = Now()

        Dim iRound_TimeRemaining As Integer = 0

        iProgress_Worker = 0
        ProgressBar_Excel.Minimum = 0
        ProgressBar_Excel.Maximum = iCount_Export + iCount_Export_S2
        ProgressBar_Excel.Value = 0

        AppExcel = New Excel.Application
        AppExcel = CreateObject("Excel.Application")
        AppExcel.Workbooks.Add()

        Dim Sheet1 As Excel.Worksheet = AppExcel.Sheets(1)
        Sheet1.Name = "Material Sheet"

        'AppExcel.Visible = True

        Dim xRow As Integer = 0
        Dim xCol As Integer = 0


        xRow = xRow + 1
        xCol = 1

        Sheet1.Cells(xRow, xCol) = "Material Sheet"
        Sheet1.Cells(xRow, xCol).Font.Size = 16
        Sheet1.Cells(xRow, xCol).Font.Bold = True

        If IFS_M_JOIN_UOM.Count > 0 Then

            xRow = xRow + 1
            xCol = 1

            Sheet1.Cells(xRow, xCol) = "   No.   "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "PARENT PART NO"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "   LAST APPROVE DATE   "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "   PART NO   "
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "COMPANY MATERIAL NAME"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "HARMONIZE CODE"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "COUNTRY OF ORIGIN"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "UNIT MEAS"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "UNIT MEAS TH"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "INVOICE PRICE USD"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Sheet1.Cells(xRow, xCol) = "QTY PER ASSEMBLY"
            Call Drawing_Excel_Style_Column(xRow, xCol)
            Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol = xCol + 1

            Dim iRow_Number As Integer = 0

            Dim LAST_APPROVE_DATE As DateTime

            For Each row As IFS_M In IFS_M_JOIN_UOM

                xRow = xRow + 1
                xCol = 1

                Sheet1.Cells(xRow, xCol) = xRow - 2
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.PARENT_PART_NO & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                LAST_APPROVE_DATE = row.LAST_APPROVE_DATE
                If LAST_APPROVE_DATE = dDateEmpty Then
                    Sheet1.Cells(xRow, xCol) = ""
                Else
                    Sheet1.Cells(xRow, xCol) = LAST_APPROVE_DATE
                End If
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.PART_NO & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.COMPANY_MATERIAL_NAME & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.HARMONIZE_CODE & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.COUNTRY_OF_ORIGIN & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.UNIT_MEAS & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.UNIT_MEAS_TH & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.INVOICE_PRICE_USD & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                Sheet1.Cells(xRow, xCol) = Trim(row.QTY_PER_ASSEMBLY & "")
                Call Drawing_Excel_Style_Row(xRow, xCol)
                Sheet1.Cells(xRow, xCol).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet1.Cells(xRow, xCol).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol = xCol + 1

                iProgress_Worker = iProgress_Worker + 1
                lbl_Result.Text = iProgress_Worker & " / " & iCount_Export + iCount_Export_S2

                ProgressBar_Excel.Value = ProgressBar_Excel.Value + 1

                iPercen_Result = Calculator_To_PerCen(iCount_Export + iCount_Export_S2, iProgress_Worker)

                If iProgress_Worker > 1 Then

                    If iRound_TimeRemaining >= 40 Then

                        dTimeNowUpdate = Now()
                        iTime_PerQty = Calculator_Time_To_Second(dTimeRemaining, dTimeNowUpdate)

                        If iProgress_Worker <= iCount_Export + iCount_Export_S2 Then
                            iRemain_Qty = (iCount_Export + iCount_Export_S2) - iProgress_Worker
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


            Next

            Sheet1.Range(Sheet1.Cells(2, 1), Sheet1.Cells(xRow, 11)).Columns.AutoFit()
            Sheet1.Range(Sheet1.Cells(2, 1), Sheet1.Cells(xRow, 11)).Borders(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous
            Sheet1.Range(Sheet1.Cells(2, 1), Sheet1.Cells(xRow, 11)).Borders(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous
            Sheet1.Range(Sheet1.Cells(2, 1), Sheet1.Cells(xRow, 11)).Borders(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous
            Sheet1.Range(Sheet1.Cells(2, 1), Sheet1.Cells(xRow, 11)).Borders(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous

        Else

        End If

        Dim Sheet2 As Excel.Worksheet = AppExcel.Sheets.Add(After:=AppExcel.Sheets(AppExcel.Sheets.Count))
        Sheet2.Name = "Sum BOM"

        Dim xRow2 As Integer = 1
        Dim xCol2 As Integer = 1

        With Sheet2.Cells(xRow2, xCol2)
            .Value = "Sum BOM" ' Set cell value
            .Font.Size = 16    ' Set font size
            .Font.Bold = True   ' Set font to bold
        End With

        If Data_IFS_B.Count > 0 Then

            xRow2 = xRow2 + 1
            xCol2 = 1

            Sheet2.Cells(xRow2, xCol2) = "SESSION_ID"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "   REQUEST DATE   "
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "   LAST APPROVE DATE   "
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "   CONTRACT   "
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "PARENT PART NO"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "PARENT DESC"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "COUNTRY OF ORIGIN"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "COO FACTORY LICENSE"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "INVOICE CURRENCY"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "QTY PER ASSEMBLY"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "INVOICE PRICE"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "INVOICE PRICE USD"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "MAT COST"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "HS CODE 4DIGIT MATCH"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "HS CODE 4DIGIT UNMATCH"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim iRow_Number As Integer = 0

            Dim LAST_APPROVE_DATE As DateTime
            Dim REQUEST_DATE As DateTime

            Dim Start_Row_B As Integer
            Dim End_Row_B As Integer

            Start_Row_B = xRow2 + 1

            For Each row As IFS_B In Data_IFS_B

                xRow2 = xRow2 + 1
                xCol2 = 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.SESSION_ID & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                REQUEST_DATE = row.REQUEST_DATE
                If REQUEST_DATE = dDateEmpty Then
                    Sheet2.Cells(xRow2, xCol2) = ""
                Else
                    Sheet2.Cells(xRow2, xCol2) = REQUEST_DATE
                End If
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                LAST_APPROVE_DATE = row.LAST_APPROVE_DATE
                If LAST_APPROVE_DATE = dDateEmpty Then
                    Sheet2.Cells(xRow2, xCol2) = ""
                Else
                    Sheet2.Cells(xRow2, xCol2) = LAST_APPROVE_DATE
                End If
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.CONTRACT & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.PARENT_PART_NO & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.PARENT_DESC & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.COUNTRY_OF_ORIGIN & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.COO_FACTORY_LICENSE & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.INVOICE_CURRENCY & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.QTY_PER_ASSEMBLY & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.INVOICE_PRICE & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.INVOICE_PRICE_USD & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.MAT_COST & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.HS_CODE_4DIGIT_MATCH & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, xCol2) = Trim(row.HS_CODE_4DIGIT_UNMATCH & "")
                Call Drawing_Excel_Style_Row(xRow2, xCol2)
                Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
                Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
                xCol2 = xCol2 + 1

                Sheet2.Cells(xRow2, 14).NumberFormat = "0.00%" ' Format for HS_CODE_4DIGIT_MATCH
                Sheet2.Cells(xRow2, 15).NumberFormat = "0.00%" ' Format for HS_CODE_4DIGIT_UNMATCH

                Sheet2.Columns(14).AutoFit()
                Sheet2.Columns(15).AutoFit()

                iProgress_Worker = iProgress_Worker + 1
                lbl_Result.Text = iProgress_Worker & " / " & iCount_Export + iCount_Export_S2

                ProgressBar_Excel.Value = ProgressBar_Excel.Value + 1

                iPercen_Result = Calculator_To_PerCen(iCount_Export + iCount_Export_S2, iProgress_Worker)

                If iProgress_Worker > 1 Then

                    If iRound_TimeRemaining >= 40 Then

                        dTimeNowUpdate = Now()
                        iTime_PerQty = Calculator_Time_To_Second(dTimeRemaining, dTimeNowUpdate)

                        If iProgress_Worker <= iCount_Export + iCount_Export_S2 Then
                            iRemain_Qty = (iCount_Export + iCount_Export_S2) - iProgress_Worker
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


            Next

            End_Row_B = xRow2

            Dim Transportation_Cost_P_D As Decimal
            Dim Profit_Unit_P_D As Decimal
            Dim FOB_Price_P_D As Decimal

            If Exchange_Rate_Text = "THB" Then

                Transportation_Cost_P_D = Convert.ToDecimal(Transportation_Cost_P / Exchange_Rate_V)
                Profit_Unit_P_D = Convert.ToDecimal(Profit_Unit_P / Exchange_Rate_V)
                FOB_Price_P_D = Convert.ToDecimal(FOB_Price_P / Exchange_Rate_V)

            Else

                Transportation_Cost_P_D = Transportation_Cost_P
                Profit_Unit_P_D = Profit_Unit_P
                FOB_Price_P_D = FOB_Price_P

            End If

            xRow2 = xRow2 + 5
            xCol2 = 1

            Sheet2.Cells(xRow2, xCol2) = "Product Cost per unit"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "No."
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Description"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Currency"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "% of FOB"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Note"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.0 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1

            Sheet2.Cells(xRow2, xCol2) = "6.0"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Total material cost"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Sum_Mat_Cost As Decimal = Data_IFS_B.Sum(Function(data_B) Convert.ToDecimal(data_B.MAT_COST))
            Sheet2.Cells(xRow2, xCol2) = "=SUM(M" & Start_Row_B & ":M" & End_Row_B & ")" 'Sum_Mat_Cost
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_Mat_Cost As Decimal = Sum_Mat_Cost / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 6 & "" 'Percent_Mat_Cost
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Sum Of Mat Cost"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.1 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.1"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Total local material cost"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Sum_TH As Decimal = Data_IFS_B.Where(Function(data_B) data_B.COUNTRY_OF_ORIGIN = "TH") _
                                  .Sum(Function(data_B) Convert.ToDecimal(If(data_B.MAT_COST, 0D)))
            Sheet2.Cells(xRow2, xCol2) = "=SUMIF(H" & Start_Row_B & ":H" & End_Row_B & ",""th"", M" & Start_Row_B & ":M" & End_Row_B & ")"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_TH As Decimal = Sum_TH / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 5 & "" 'Percent_TH
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Sum TH"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter


            '<----------------------------------------- 6.2 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.2"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Total import material cost"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Sum_0_1 As Decimal = Sum_Mat_Cost - Sum_TH
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 - 2 & "-D" & xRow2 - 1 & ""  'Sum_0_1
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_0_1 As Decimal = Sum_0_1 / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 4 & "" 'Percent_0_1
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " 6.2=6.0-6.1"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.3 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.3"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Total other manufacturing cost"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Sum_All As Decimal = Convert.ToDecimal(FOB_Price_P_D) - (Sum_TH + Sum_0_1 + Profit_Unit_P_D + Transportation_Cost_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 + 3 & "-(D" & xRow2 - 2 & "+D" & xRow2 - 1 & "+D" & xRow2 + 1 & "+D" & xRow2 + 2 & ")" 'Sum_All
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_All As Decimal = Sum_All / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 3 & "" 'Percent_All
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " 6.3=6.6-(6.1+6.2+6.4+6.5)"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.4 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.4"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Profit/unit"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = Profit_Unit_P_D
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_PF As Decimal = Profit_Unit_P_D / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 2 & "" 'Percent_PF
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Input by BP (3-6%)"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.5 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.5"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "Transportation cost/unit (from factory to port of export)"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = Transportation_Cost_P_D
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_TP As Decimal = Transportation_Cost_P_D / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 + 1 & ""  'Percent_TP
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Input by BP"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- 6.6 --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 1
            Sheet2.Cells(xRow2, xCol2) = "6.6"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "FOB price "
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "USD"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = FOB_Price_P_D
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Dim Percent_FOB As Decimal = FOB_Price_P_D / Convert.ToDecimal(FOB_Price_P_D)
            Sheet2.Cells(xRow2, xCol2) = "=D" & xRow2 & "/D" & xRow2 & ""  'Percent_FOB
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignRight
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            Sheet2.Cells(xRow2, xCol2).NumberFormat = "0.00%"
            Sheet2.Columns(xCol2).AutoFit()
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = " Input by BP"
            Call Drawing_Excel_Style_Row(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter

            '<----------------------------------------- FX RATE --------------------------------------------->

            xCol2 = 1
            xRow2 = xRow2 + 3
            Sheet2.Cells(xRow2, xCol2) = "FX Rate"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = "1 USD"
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Cells(xRow2, xCol2) = Exchange_Rate_V
            Call Drawing_Excel_Style_Column(xRow2, xCol2)
            Sheet2.Cells(xRow2, xCol2).HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter
            Sheet2.Cells(xRow2, xCol2).VerticalAlignment = Excel.XlVAlign.xlVAlignCenter
            xCol2 = xCol2 + 1

            Sheet2.Range(Sheet2.Cells(2, 1), Sheet2.Cells(xRow2, 15)).Columns.AutoFit()

        Else

        End If

        AppExcel.DisplayAlerts = False
        AppExcel.ActiveWindow.WindowState = Excel.XlWindowState.xlMaximized
        AppExcel.Visible = True

        lbl_Percen.Text = "100%"
        lbl_Remain.Text = "Time remaining : Completed "
        ProgressBar_Excel.Value = iCount_Export + iCount_Export_S2
        MessageBox.Show("Exported Successfully. Start at : " & dDate_Current.ToString("HH:mm") & " End at : " & Now.ToString("HH:mm"), "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Close()

    End Sub







    '<----------------------------------------- Button Function -------------------------------------------------->

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click

        If Data_IFS_B.Count <= 0 Then
            MessageBox.Show("ระบบไม่พบข้อมูล ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        ElseIf IFS_M_JOIN_UOM.Count <= 0 Then
            MessageBox.Show("ระบบไม่พบข้อมูล ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else

            If Import_Status = "NEW" Then
                Call Save_Data()
            Else
                Call Export_Report()
            End If

        End If
    End Sub


End Class