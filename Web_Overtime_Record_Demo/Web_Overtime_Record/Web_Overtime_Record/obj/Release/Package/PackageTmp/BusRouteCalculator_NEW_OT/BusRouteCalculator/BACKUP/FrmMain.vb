Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Data
Imports System.Data.OleDb

Public Class FrmMain

    Dim OLEDB_Conn_SumOfDay, OLEDB_Conn_DataOf1700 As OleDbConnection
    Dim OLEDB_Comm_SumOfDay, OLEDB_Comm_DataOf1700 As OleDbCommand
    Dim OLEDB_Dr_SumOfDay, OLEDB_Dr_DataOf1700 As OleDbDataReader

    Dim sSql_SumOfDay As String = ""
    Dim sSql_DataOf1700 As String = ""

    Dim getDatePicker As String = ""
    Dim getDatePicker2 As String = ""

    Dim table_1700 As New DataTable
    Dim table_2020 As New DataTable
    Dim table_2220 As New DataTable
    Dim table_0020 As New DataTable
    Dim table_0500 As New DataTable
    Dim table_0820 As New DataTable

    Private Sub btnCal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCal.Click
        Dim AppExcel As New Excel.Application
        Dim AppWorkBook As Excel.Workbook
        Dim AppWorkSheet As Excel.Worksheet

        Dim oResizeRange As Excel.Range

        Dim iTran, iTran1 As Integer

        AppExcel = CreateObject("Excel.Application")
        AppExcel.Visible = False
        AppExcel.WindowState = Excel.XlWindowState.xlMaximized

        AppWorkBook = AppExcel.Workbooks.Add
        AppWorkSheet = AppExcel.ActiveSheet

        For r As Integer = 1 To 5
            For i As Integer = 0 To 5
                With AppWorkSheet.Cells(r, i + 1).Font
                    .Name = "Cordia New"
                    .Bold = True
                    .Size = 18
                    .Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.Blue)
                End With
            Next i
        Next r

        AppWorkSheet.Range("B1", "C1").Merge()
        AppWorkSheet.Range("B2", "C2").Merge()
        AppWorkSheet.Range("B3", "C3").Merge()
        AppWorkSheet.Range("B4", "C4").Merge()

        AppWorkSheet.Cells(1, 4).HorizontalAlignment = Excel.Constants.xlCenter

        AppWorkSheet.Cells(1, 1) = "Attn : "
        AppWorkSheet.Cells(1, 2) = "หัวหน้า รปภ."
        AppWorkSheet.Cells(1, 4) = Format(datePicker.Value, "MMMM dd,yyyy")
        AppWorkSheet.Cells(2, 1) = "CC : "
        AppWorkSheet.Cells(2, 2) = "บริษัท อรนุช ทรานสปอร์ต จำกัด"
        AppWorkSheet.Cells(3, 1) = "FR : "
        AppWorkSheet.Cells(3, 2) = "น.ส.สุภัสสรา แก้วสาคร"
        AppWorkSheet.Cells(4, 1) = "SUB : "
        AppWorkSheet.Cells(4, 2) = "เส้นทางรถในเที่ยวกลับ"

        AppWorkSheet.Cells(5, 1).ColumnWidth = 9
        AppWorkSheet.Cells(5, 2).ColumnWidth = 9.3
        AppWorkSheet.Cells(5, 3).ColumnWidth = 26
        AppWorkSheet.Cells(5, 4).ColumnWidth = 65
        AppWorkSheet.Cells(5, 5).ColumnWidth = 8.5

        AppWorkSheet.Columns(2).HorizontalAlignment = Excel.Constants.xlCenter
        AppWorkSheet.Columns(5).HorizontalAlignment = Excel.Constants.xlCenter

        oResizeRange = AppWorkSheet.Range("A5", "E5")
        oResizeRange.Interior.ColorIndex = 36
        oResizeRange.Borders.Weight = Excel.XlBorderWeight.xlThin
        oResizeRange.HorizontalAlignment = Excel.Constants.xlCenter

        AppWorkSheet.Cells(5, 1).Value = "เวลา"
        AppWorkSheet.Cells(5, 2).Value = "17.15 น."
        AppWorkSheet.Cells(5, 3).Value = "สายรถ"
        AppWorkSheet.Cells(5, 4).Value = "จุดจอดรถ"
        AppWorkSheet.Cells(5, 5).Value = "คน"

        'BUS
        With AppWorkSheet.Cells(6, 1)
            .Value = "รถบัส"
            .Font.Bold = True
            .Font.Size = 17
            .Font.Underline = True
        End With

        iTran = 1
        iTran1 = 1

        Call SetDataTable1700_In()
        'Call SetDataTable2020()
        'Call SetDataTable2220()
        'Call SetDataTable0020()
        'Call SetDataTable0500()
        'Call SetDataTable0820()
        Call GetDataOf1700()

    End Sub

    Private Sub SetDataTable1700_In()

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 17:00' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' and n3.Print_Priority between 36 and 51 "
        sSql_SumOfDay &= "Group by bus_code, n3.Print_Priority, n3.destination Order By  n3.Print_Priority DESC ,n1.bus_code DESC "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_1700.Columns.Add("Bus_Code", GetType(String))
            table_1700.Columns.Add("Print_Priority", GetType(String))
            table_1700.Columns.Add("destination", GetType(String))
            table_1700.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_1700.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub

    Private Sub SetDataTable2020()

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 20:20' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_2020.Columns.Add("Bus_Code", GetType(String))
            table_2020.Columns.Add("Print_Priority", GetType(String))
            table_2020.Columns.Add("destination", GetType(String))
            table_2020.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_2020.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub

    Private Sub SetDataTable2220()

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 22:20' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_2220.Columns.Add("Bus_Code", GetType(String))
            table_2220.Columns.Add("Print_Priority", GetType(String))
            table_2220.Columns.Add("destination", GetType(String))
            table_2220.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_2220.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub


    Private Sub SetDataTable0020()

        getDatePicker = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 00:20' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_0020.Columns.Add("Bus_Code", GetType(String))
            table_0020.Columns.Add("Print_Priority", GetType(String))
            table_0020.Columns.Add("destination", GetType(String))
            table_0020.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_0020.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub

    Private Sub SetDataTable0500()

        getDatePicker = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 05:00' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_0500.Columns.Add("Bus_Code", GetType(String))
            table_0500.Columns.Add("Print_Priority", GetType(String))
            table_0500.Columns.Add("destination", GetType(String))
            table_0500.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_0500.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub


    Private Sub SetDataTable0820()

        getDatePicker = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 08:20' then 1 else 0 end) Time1 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            table_0820.Columns.Add("Bus_Code", GetType(String))
            table_0820.Columns.Add("Print_Priority", GetType(String))
            table_0820.Columns.Add("destination", GetType(String))
            table_0820.Columns.Add("Time1", GetType(Integer))

            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                table_0820.Rows.Add(Trim(OLEDB_Dr_SumOfDay("Bus_Code")), Trim(OLEDB_Dr_SumOfDay("Print_Priority")), _
                Trim(OLEDB_Dr_SumOfDay("destination")), Trim(OLEDB_Dr_SumOfDay("Time1")))
            End While
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Sub



    Function GetSumOfDay_Main() As Integer

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")
        'tomorrow
        getDatePicker2 = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 17:00' then 1 else 0 end) Time1, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 20:20' then 1 else 0 end) Time2, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 22:20' then 1 else 0 end) Time3, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 00:00' then 1 else 0 end) Time4, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 05:00' then 1 else 0 end) Time5, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 08:20' then 1 else 0 end) Time6 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' and n3.Print_Priority not between 36 and 52 "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time1")
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time2")
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time3")
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time4")
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time5")
                GetSumOfDay_Main += OLEDB_Dr_SumOfDay("Time5")
            End While

        Else
            GetSumOfDay_Main = 0
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Function

    Function GetSumOfDay_Rangsit() As Integer

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")
        'tomorrow
        getDatePicker2 = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 17:00' then 1 else 0 end) Time1, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 20:20' then 1 else 0 end) Time2, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 22:20' then 1 else 0 end) Time3, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 00:00' then 1 else 0 end) Time4, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 05:00' then 1 else 0 end) Time5, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 08:20' then 1 else 0 end) Time6 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' and n3.Print_Priority between 36 and 51 "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time1")
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time2")
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time3")
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time4")
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time5")
                GetSumOfDay_Rangsit += OLEDB_Dr_SumOfDay("Time6")
            End While

        Else
            GetSumOfDay_Rangsit = 0
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Function

    Function GetSumOfDay_Thanyaburi() As Integer

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")
        'tomorrow
        getDatePicker2 = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 17:00' then 1 else 0 end) Time1, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 20:20' then 1 else 0 end) Time2, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 22:20' then 1 else 0 end) Time3, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 00:00' then 1 else 0 end) Time4, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 05:00' then 1 else 0 end) Time5, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 08:20' then 1 else 0 end) Time6 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' and n3.Print_Priority = 52 "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time1")
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time2")
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time3")
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time4")
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time5")
                GetSumOfDay_Thanyaburi += OLEDB_Dr_SumOfDay("Time6")
            End While

        Else
            GetSumOfDay_Thanyaburi = 0
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Function

    Function GetSumOfDay() As Integer

        getDatePicker = Format(datePicker.Value, "yyyy/MM/dd")
        'tomorrow
        getDatePicker2 = Format(datePicker.Value.AddDays(1), "yyyy/MM/dd")

        sSql_SumOfDay = "Select n1.bus_code,n3.Print_Priority,n3.destination, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 17:00' then 1 else 0 end) Time1, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 20:20' then 1 else 0 end) Time2, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "+ ' 22:20' then 1 else 0 end) Time3, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 00:00' then 1 else 0 end) Time4, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 05:00' then 1 else 0 end) Time5, "
        sSql_SumOfDay &= "sum(case when end_ot=convert(nvarchar,'" & Trim(getDatePicker2) & "',111) "
        sSql_SumOfDay &= "+ ' 08:20' then 1 else 0 end) Time6 "
        sSql_SumOfDay &= "From (Select m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code From OvertimeRecord m1 "
        sSql_SumOfDay &= "Left join Emp_SelfBook m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) And m1.Req_Bus = 1 "
        sSql_SumOfDay &= "and m2.employee_no is null group by m1.employee_no,m1.section_No,m1.work_date,m1.end_ot,m1.Bus_Code "
        sSql_SumOfDay &= "Union Select m1.employee_no,m2.section_No,m1.work_date,m1.Bus_Time "
        sSql_SumOfDay &= "end_ot,m1.Bus_Code From BusBookingTrans m1 Left Join OTFormInfo m2 on m2.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Left join Emp_SelfBook m3 on m3.employee_no=m1.employee_no "
        sSql_SumOfDay &= "Where Convert(nvarchar,work_date,111)=Convert(nvarchar, '" & Trim(getDatePicker) & "',111) "
        sSql_SumOfDay &= "and not m3.employee_No is null) n1 "
        sSql_SumOfDay &= "Left Join Department_Map n2 on n2.section_No = n1.section_no Left Join Route_Code n3 "
        sSql_SumOfDay &= "on n3.code=n1.Bus_Code Where bus_dept<>'SPX_FINAL_' "
        sSql_SumOfDay &= "Group by bus_code,n3.Print_Priority,n3.destination Order By n3.Print_Priority,n1.bus_code "

        OLEDB_Conn_SumOfDay = New OleDbConnection(StrConn_Tel)
        OLEDB_Comm_SumOfDay = New OleDbCommand(sSql_SumOfDay, OLEDB_Conn_SumOfDay)

        OLEDB_Conn_SumOfDay.Open()
        OLEDB_Dr_SumOfDay = OLEDB_Comm_SumOfDay.ExecuteReader()

        If OLEDB_Dr_SumOfDay.HasRows() Then
            'Get sum of passenger
            While (OLEDB_Dr_SumOfDay.Read())
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time1")
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time2")
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time3")
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time4")
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time5")
                GetSumOfDay += OLEDB_Dr_SumOfDay("Time6")
            End While

        Else
            GetSumOfDay = 0
        End If

        OLEDB_Conn_SumOfDay.Close()
        OLEDB_Conn_SumOfDay.Dispose()
        OLEDB_Conn_SumOfDay = Nothing
    End Function

    Private Sub GetDataOf1700()
        Dim SumBusStr_No1 As String = ""
        Dim SumBusPassenger_No1 As Integer

        Dim SumBusStr_No2 As String = ""
        Dim SumBusPassenger_No2 As Integer

        Dim SumBusStr_No3 As String = ""
        Dim SumBusPassenger_No3 As Integer

        Dim SumBusStr_No4 As String = ""
        Dim SumBusPassenger_No4 As Integer

        Dim totalNumberOfBus As Integer
        Dim sumPassengerOfDay As Integer = GetSumOfDay()

        If sumPassengerOfDay < 400 Then
            totalNumberOfBus = 8
        ElseIf sumPassengerOfDay > 400 Then
            totalNumberOfBus = 10
        End If

        'สาย Rangsit มี 3 คัน
        If (GetSumOfDay_Rangsit() <> 0) Then
            'โรงานเค
            SumBusPassenger_No1 = table_1700.Rows(0)("Time1")
            SumBusStr_No1 = table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
            table_1700.Rows(0).Delete()

            If (totalNumberOfBus <> 0 Or totalNumberOfBus < 0) Then
                'Bus 1
                While (SumBusPassenger_No1 <= 20)
                    If (table_1700 IsNot Nothing AndAlso table_1700.Rows.Count > 0) Then
                        'If กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท 
                        If Trim(table_1700.Rows(0)("bus_code")) = "W026" Or Trim(table_1700.Rows(0)("bus_code")) = "W025" Or _
                            Trim(table_1700.Rows(0)("bus_code")) = "W024" Or Trim(table_1700.Rows(0)("bus_code")) = "W303" Then

                            table_1700.Rows.Add(Trim(table_1700.Rows(0)("bus_code")), Trim(table_1700.Rows(0)("Print_Priority")), _
                        Trim(table_1700.Rows(0)("destination")), Trim(table_1700.Rows(0)("Time1")))
                            table_1700.Rows(0).Delete()

                            'If = กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท and table have 4 rows
                            If (Trim(table_1700.Rows(0)("bus_code")) = "W026" And Trim(table_1700.Rows(1)("bus_code")) = "W025" And _
                            Trim(table_1700.Rows(2)("bus_code")) = "W024" And Trim(table_1700.Rows(3)("bus_code")) = "W303" And _
                             table_1700.Rows.Count = 4) Then
                                If (Trim(SumBusStr_No1) <> "") Then
                                    totalNumberOfBus = totalNumberOfBus - 1
                                    Exit While
                                Else
                                    Exit While
                                End If
                            End If
                        Else
                            If (SumBusPassenger_No1 + table_1700.Rows(0)("Time1") <= 20) Then
                                If (table_1700.Rows(0)("Time1") <> 0) Then
                                    SumBusStr_No1 &= "+" & table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                    SumBusPassenger_No1 = SumBusPassenger_No1 + table_1700.Rows(0)("Time1")
                                    table_1700.Rows(0).Delete()
                                Else
                                    table_1700.Rows(0).Delete()
                                End If

                            Else
                                SumBusStr_No2 &= table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                SumBusPassenger_No2 = SumBusPassenger_No2 + table_1700.Rows(0)("Time1")
                                table_1700.Rows(0).Delete()
                                totalNumberOfBus = totalNumberOfBus - 1
                                Exit While
                            End If
                        End If
                    End If
                End While
            End If

            If (totalNumberOfBus <> 0 Or totalNumberOfBus < 0) Then
                'Bus 2
                While (SumBusPassenger_No2 <= 20)
                    If (table_1700 IsNot Nothing AndAlso table_1700.Rows.Count > 0) Then
                        'If กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท 
                        If Trim(table_1700.Rows(0)("bus_code")) = "W026" Or Trim(table_1700.Rows(0)("bus_code")) = "W025" Or _
                            Trim(table_1700.Rows(0)("bus_code")) = "W024" Or Trim(table_1700.Rows(0)("bus_code")) = "W303" Then

                            table_1700.Rows.Add(Trim(table_1700.Rows(0)("bus_code")), Trim(table_1700.Rows(0)("Print_Priority")), _
                        Trim(table_1700.Rows(0)("destination")), Trim(table_1700.Rows(0)("Time1")))
                            table_1700.Rows(0).Delete()

                            'If = กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท and table have 4 rows
                            If (Trim(table_1700.Rows(0)("bus_code")) = "W026" And Trim(table_1700.Rows(1)("bus_code")) = "W025" And _
                            Trim(table_1700.Rows(2)("bus_code")) = "W024" And Trim(table_1700.Rows(3)("bus_code")) = "W303" And _
                             table_1700.Rows.Count = 4) Then
                                If (Trim(SumBusStr_No2) <> "") Then
                                    totalNumberOfBus = totalNumberOfBus - 1
                                    Exit While
                                Else
                                    Exit While
                                End If
                            End If
                        Else
                            If (SumBusPassenger_No2 + table_1700.Rows(0)("Time1") <= 20) Then
                                If (table_1700.Rows(0)("Time1") <> 0) Then
                                    SumBusStr_No2 &= "+" & table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                    SumBusPassenger_No2 = SumBusPassenger_No2 + table_1700.Rows(0)("Time1")
                                    table_1700.Rows(0).Delete()
                                Else
                                    table_1700.Rows(0).Delete()
                                End If

                            Else
                                SumBusStr_No3 &= table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                SumBusPassenger_No3 = SumBusPassenger_No3 + table_1700.Rows(0)("Time1")
                                table_1700.Rows(0).Delete()
                                totalNumberOfBus = totalNumberOfBus - 1
                                Exit While
                            End If
                        End If
                    End If
                End While
            End If

            If (totalNumberOfBus <> 0 Or totalNumberOfBus < 0) Then
                'Bus 3
                While (SumBusPassenger_No3 <= 20)
                    If (table_1700 IsNot Nothing AndAlso table_1700.Rows.Count > 0) Then
                        'If กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท, ม.กรุงเทพ 
                        If Trim(table_1700.Rows(0)("bus_code")) = "W026" Or Trim(table_1700.Rows(0)("bus_code")) = "W025" Or _
                            Trim(table_1700.Rows(0)("bus_code")) = "W024" Or Trim(table_1700.Rows(0)("bus_code")) = "W303" Or _
                            Trim(table_1700.Rows(0)("bus_code")) = "W022" Then

                            table_1700.Rows.Add(Trim(table_1700.Rows(0)("bus_code")), Trim(table_1700.Rows(0)("Print_Priority")), _
                        Trim(table_1700.Rows(0)("destination")), Trim(table_1700.Rows(0)("Time1")))
                            table_1700.Rows(0).Delete()

                            'If = กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท and table have 4 rows
                            If (Trim(table_1700.Rows(0)("bus_code")) = "W026" And Trim(table_1700.Rows(1)("bus_code")) = "W025" And _
                            Trim(table_1700.Rows(2)("bus_code")) = "W024" And Trim(table_1700.Rows(3)("bus_code")) = "W303" And _
                            Trim(table_1700.Rows(0)("bus_code")) = "W022") Then
                                If (Trim(SumBusStr_No2) <> "") Then
                                    totalNumberOfBus = totalNumberOfBus - 1
                                    Exit While
                                Else
                                    Exit While
                                End If
                                'If <> กังเจียมทู้, รัตนะ, ปั๊มใหญ่, ตลาดไท and still have routes at table
                            Else
                                If Trim(table_1700.Rows(0)("bus_code")) <> "W026" And Trim(table_1700.Rows(0)("bus_code")) <> "W025" And _
                            Trim(table_1700.Rows(0)("bus_code")) <> "W024" And Trim(table_1700.Rows(0)("bus_code")) <> "W303" Then

                                    If (SumBusPassenger_No1 <= 25) Then
                                        If (table_1700.Rows(0)("Time1") <> 0) Then
                                            SumBusStr_No1 &= "+" & table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                            SumBusPassenger_No1 = SumBusPassenger_No1 + table_1700.Rows(0)("Time1")
                                            table_1700.Rows(0).Delete()
                                        Else
                                            table_1700.Rows(0).Delete()
                                        End If
                                    ElseIf (SumBusPassenger_No2 <= 25) Then
                                        If (table_1700.Rows(0)("Time1") <> 0) Then
                                            SumBusStr_No2 &= "+" & table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                            SumBusPassenger_No2 = SumBusPassenger_No2 + table_1700.Rows(0)("Time1")
                                            table_1700.Rows(0).Delete()
                                        Else
                                            table_1700.Rows(0).Delete()
                                        End If
                                    End If
                                End If
                            End If
                        Else
                            If (SumBusPassenger_No3 + table_1700.Rows(0)("Time1") <= 20) Then
                                If (table_1700.Rows(0)("Time1") <> 0) Then
                                    SumBusStr_No3 &= "+" & table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                    SumBusPassenger_No3 = SumBusPassenger_No3 + table_1700.Rows(0)("Time1")
                                    table_1700.Rows(0).Delete()
                                Else
                                    table_1700.Rows(0).Delete()
                                End If

                            Else
                                SumBusStr_No4 &= table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
                                SumBusPassenger_No4 = SumBusPassenger_No4 + table_1700.Rows(0)("Time1")
                                table_1700.Rows(0).Delete()
                                totalNumberOfBus = totalNumberOfBus - 1
                                Exit While
                            End If
                        End If
                    End If
                End While
            End If

            'If (SumBusPassenger_No1 <= 45) Then
            '    SumBusStr_No1 = table_1700.Rows(0)("destination") & "(" & table_1700.Rows(0)("Time1") & ")"
            '    table_1700.Rows(0).Delete()

            '    ''อุดมกิจ
            '    'If (SumBusPassenger_No1 + table_1700.Rows(0)("Time1") <= 45) Then
            '    '    SumBusStr_No1 &= "+" & table_1700.Rows(1)("destination") & "(" & table_1700.Rows(1)("Time1") & ")"
            '    '    SumBusPassenger_No1 = SumBusPassenger_No1 + table_1700.Rows(1)("Time1")
            '    'Else
            '    '    SumBusStr_No2 &= table_1700.Rows(1)("destination") & "(" & table_1700.Rows(1)("Time1") & ")"
            '    '    SumBusPassenger_No2 = SumBusPassenger_No2 + table_1700.Rows(1)("Time1")
            '    'End If

            '    ''วันครู
            '    'If (SumBusPassenger_No1 + table_1700.Rows(2)("Time1") <= 45) Then
            '    '    SumBusStr_No1 &= "+" & table_1700.Rows(2)("destination") & "(" & table_1700.Rows(2)("Time1") & ")"
            '    '    SumBusPassenger_No1 = SumBusPassenger_No1 + table_1700.Rows(1)("Time1")
            '    'Else
            '    '    SumBusStr_No2 &= table_1700.Rows(1)("destination") & "(" & table_1700.Rows(1)("Time1") & ")"
            '    '    SumBusPassenger_No2 = SumBusPassenger_No2 + table_1700.Rows(1)("Time1")
            '    'End If
            'End If
        End If




        'While (OLEDB_Dr_DataOf1700.Read())
        '    If (OLEDB_Dr_DataOf1700(2) <> 0) Then
        '        '----------------------------------------Bus-------------------------------------------
        '        SumBusStr1 = SumBusStr1 + Trim(OLEDB_Dr_DataOf1700(1)) + "(" & OLEDB_Dr_DataOf1700(2) & ")+"
        '        SumBusNum1 = SumBusNum1 + OLEDB_Dr_DataOf1700(2)

        '    End If
        'End While

        'MsgBox(SumBusStr1 & "  " & SumBusNum1)
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
