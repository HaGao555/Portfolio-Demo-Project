Imports System.Data.OleDb
Imports System.Collections.Generic

Public Class Frm_FTA_Calculate

    Dim dDate_Now As DateTime

    Dim Current_No As String

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_FTA_Calculate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDate_Now = Get_DateNow_From_Server()
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    '<----------------------------------------- Input Event -------------------------------------------------->

    Private Sub txt_Profit_Unit_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Profit_Unit.KeyPress
        ' Allow only digits, one decimal point, and control keys (like backspace)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso (e.KeyChar <> "."c OrElse txt_Profit_Unit.Text.Contains(".")) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txt_Transportation_Cost_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Transportation_Cost.KeyPress
        ' Allow only digits, one decimal point, and control keys (like backspace)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso (e.KeyChar <> "."c OrElse txt_Transportation_Cost.Text.Contains(".")) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txt_FOB_Price_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_FOB_Price.KeyPress
        ' Allow only digits, one decimal point, and control keys (like backspace)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso (e.KeyChar <> "."c OrElse txt_FOB_Price.Text.Contains(".")) Then
            e.Handled = True
        End If
    End Sub

    '<----------------------------------------- Button Function -------------------------------------------------->

    Private Sub Bth_IFS_Click(sender As Object, e As EventArgs) Handles Bth_IFS.Click

        If Trim(txt_PARENT_PART_NO.Text & "") <> "" Then

            PARENT_PART_NO_IFS = Trim(txt_PARENT_PART_NO.Text & "")

            Frm_IFS_Data_Detail.Dispose()
            Frm_IFS_Data_Detail.ShowDialog()

        Else

            MessageBox.Show("กรุณากรอก Parent Part No ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If


    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
    End Sub

    Private Sub Btn_Reload_Click(sender As Object, e As EventArgs) Handles Btn_Reload.Click

        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click
        Call Reset_Form()
    End Sub

    Private Sub Chk_USD_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_USD.CheckedChanged

        If Chk_USD.Checked = True Then
            Chk_USD.Checked = True
            Chk_THB.Checked = False
        Else
            Chk_THB.Checked = True
            Chk_USD.Checked = False
        End If

    End Sub
    Private Sub Chk_THB_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_THB.CheckedChanged

        If Chk_THB.Checked = True Then
            Chk_USD.Checked = False
            Chk_THB.Checked = True
        Else
            Chk_THB.Checked = False
            Chk_USD.Checked = True
        End If

    End Sub

    Private Sub Chk_LAST_APPROVE_DATE_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_LAST_APPROVE_DATE.CheckedChanged

        If Chk_LAST_APPROVE_DATE.Checked = True Then
            txt_LAST_APPROVE_DATE.Enabled = True
        Else
            txt_LAST_APPROVE_DATE.Enabled = False
        End If

    End Sub

    Private Sub Reset_Form()

        txt_PARENT_PART_NO.Text = ""
        txt_LAST_APPROVE_DATE.Text = dDate_Now
        txt_Profit_Unit.Text = ""
        txt_Transportation_Cost.Text = ""
        txt_FOB_Price.Text = ""
        txt_LAST_APPROVE_DATE.Enabled = False
        Chk_LAST_APPROVE_DATE.Checked = False

        Chk_THB.Checked = True
        Chk_USD.Checked = False

        ProgressBar_DGV_Header.Visible = False

    End Sub

    Dim OLEDB_Conn_Get_FTA As OleDbConnection
    Dim OLEDB_Comm_Get_FTA As OleDbCommand
    Dim OLEDB_Dr_Get_FTA As OleDbDataReader

    Dim OLEDB_Comm_Get_UOM As OleDbCommand
    Dim OLEDB_Dr_Get_UOM As OleDbDataReader

    Dim OLEDB_Conn_Get_IFS As OleDbConnection
    Dim OLEDB_Comm_Get_IFS_M As OleDbCommand
    Dim OLEDB_Dr_Get_IFS_M As OleDbDataReader
    Dim OLEDB_Comm_Get_IFS_B As OleDbCommand
    Dim OLEDB_Dr_Get_IFS_B As OleDbDataReader
    Dim OLEDB_Comm_Get_IFS_EX As OleDbCommand
    Dim OLEDB_Dr_Get_IFS_EX As OleDbDataReader

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click

        Import_Status = "NEW"

        Dim Parent_Part_No As String = Trim(txt_PARENT_PART_NO.Text & "")
        Dim Last_Approve_Date As DateTime = txt_LAST_APPROVE_DATE.Value

        LAST_APPROVE_DATE_P = txt_LAST_APPROVE_DATE.Value
        PARENT_PART_NO_P = Trim(txt_PARENT_PART_NO.Text & "")
        Profit_Unit_P = Trim(txt_Profit_Unit.Text & "")
        Transportation_Cost_P = Trim(txt_Transportation_Cost.Text & "")
        FOB_Price_P = Trim(txt_FOB_Price.Text & "")

        If Chk_THB.Checked = True Then
            Exchange_Rate_Text = "THB"
        Else
            Exchange_Rate_Text = "USD"
        End If


    End Sub


    '<----------------------------------------- Data Table -------------------------------------------------->

    Private Sub DG_Master_Header()

        DG_Master.Columns.Clear()
        DG_Master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Dim ExportColumn As New DataGridViewImageColumn()
        ExportColumn.Name = "Export"
        ExportColumn.HeaderText = "Export"
        ExportColumn.Image = ImageList1.Images(0)
        ExportColumn.FillWeight = 50
        DG_Master.Columns.Add(ExportColumn)

        Dim EditColumn As New DataGridViewImageColumn()
        EditColumn.Name = "Edit"
        EditColumn.HeaderText = "Edit"
        EditColumn.Image = ImageList1.Images(2)
        EditColumn.FillWeight = 50
        DG_Master.Columns.Add(EditColumn)

        Dim DeleteColumn As New DataGridViewImageColumn()
        DeleteColumn.Name = "Delete"
        DeleteColumn.HeaderText = "Delete"
        DeleteColumn.Image = ImageList1.Images(1)
        DeleteColumn.FillWeight = 50
        DG_Master.Columns.Add(DeleteColumn)

        DG_Master.Columns.Add("Report_No", "Report No")
        DG_Master.Columns("Report_No").FillWeight = 100
        DG_Master.Columns("Report_No").Visible = False

        DG_Master.Columns.Add("Report_Date", "Report Date")
        DG_Master.Columns("Report_Date").FillWeight = 100

        DG_Master.Columns.Add("Report_Name", "Report Name")
        DG_Master.Columns("Report_Name").FillWeight = 200

        DG_Master.Columns.Add("PARENT_PART_NO", "Parent Part No")
        DG_Master.Columns("PARENT_PART_NO").FillWeight = 100

        DG_Master.Columns.Add("LAST_APPROVE_DATE", "Last Approve Date")
        DG_Master.Columns("LAST_APPROVE_DATE").FillWeight = 100

        DG_Master.Columns.Add("PROFIT_UNIT", "Profit Unit")
        DG_Master.Columns("PROFIT_UNIT").FillWeight = 100

        DG_Master.Columns.Add("TRANSPORTATION_COST", "Transportation Cost / Unit")
        DG_Master.Columns("TRANSPORTATION_COST").FillWeight = 100

        DG_Master.Columns.Add("FOB_PRICE", "FOB Price")
        DG_Master.Columns("FOB_PRICE").FillWeight = 100

        DG_Master.Columns.Add("Exchange_Rate_Type", "Exchange Rate Type")
        DG_Master.Columns("Exchange_Rate_Type").FillWeight = 100

        DG_Master.ColumnHeadersHeight = 30
        DG_Master.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter

        ' กำหนดธีมสี Misty Rose
        DG_Master.BackgroundColor = Color.MistyRose
        DG_Master.GridColor = Color.LightCoral

        ' ปรับแต่งสไตล์ Header
        DG_Master.EnableHeadersVisualStyles = False
        DG_Master.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 102, 102) ' สีชมพูเข้ม
        DG_Master.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        DG_Master.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        DG_Master.ColumnHeadersDefaultCellStyle.Padding = New Padding(4)

        ' ใช้เส้นขอบที่ชัดเจน
        DG_Master.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        DG_Master.CellBorderStyle = DataGridViewCellBorderStyle.Single
        DG_Master.GridColor = Color.LightCoral

        ' ตั้งค่าการแสดงผลของ Cell
        DG_Master.DefaultCellStyle.BackColor = Color.MistyRose
        DG_Master.DefaultCellStyle.ForeColor = Color.Black
        DG_Master.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 153, 153) ' สีชมพูอ่อนเมื่อเลือก
        DG_Master.DefaultCellStyle.SelectionForeColor = Color.White
        DG_Master.DefaultCellStyle.Font = New Font("Segoe UI", 10)

        ' ตั้งค่าสีของแถว Alternating
        DG_Master.AlternatingRowsDefaultCellStyle.BackColor = Color.LavenderBlush

        ' ลบข้อมูลในแถว
        DG_Master.Rows.Clear()

    End Sub

    Private Function Get_Count_Header_Row() As Integer

        Dim iCount_Header_Row As Integer = 0
        Dim sSql_Count_HeaderRow As String = ""
        Dim sSql_Count_HeaderRow_Search As String = ""
        Dim sSql_Count_All As String = ""

        sSql_Count_HeaderRow = " SELECT COUNT(*) as count_row FROM Report_FTA "

        sSql_Count_HeaderRow_Search &= " WHERE 1=1 "

        If txt_PARENT_PART_NO.Text <> "" Then
            sSql_Count_HeaderRow_Search &= " AND PARENT_PART_NO like '%" & Trim(txt_PARENT_PART_NO.Text) & "%' "
        End If

        If Chk_LAST_APPROVE_DATE.Checked = True Then
            sSql_Count_HeaderRow_Search &= " AND LAST_APPROVE_DATE like '%" & txt_LAST_APPROVE_DATE.Value.ToString("yyyy-MM-dd") & "%' "
        End If

        If txt_Profit_Unit.Text <> "" Then
            sSql_Count_HeaderRow_Search &= " AND PROFIT_UNIT like '%" & Trim(txt_Profit_Unit.Text) & "%' "
        End If

        If txt_FOB_Price.Text <> "" Then
            sSql_Count_HeaderRow_Search &= " AND FOB_PRICE like '%" & Trim(txt_FOB_Price.Text) & "%' "
        End If

        If txt_Transportation_Cost.Text <> "" Then
            sSql_Count_HeaderRow_Search &= " AND TRANSPORTATION_COST like '%" & Trim(txt_Transportation_Cost.Text) & "%' "
        End If

        sSql_Count_All = sSql_Count_HeaderRow + sSql_Count_HeaderRow_Search

        sSql_Export_Master_UOM_Excel_Count = sSql_Count_All

        Return iCount_Header_Row

    End Function


    Private Sub DG_Master_Detail()



    End Sub

    Dim OLEDB_Conn_Delete As OleDbConnection
    Dim OLEDB_Delete_Trans As OleDbTransaction
    Dim OLEDB_Comm_Delete_Report As OleDbCommand
    Dim OLEDB_Comm_Delete_MT As OleDbCommand
    Dim OLEDB_Comm_Delete_SB As OleDbCommand
    Private Sub DG_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellClick

        Dim iRow_index As Integer = e.RowIndex

        If e.ColumnIndex = DG_Master.Columns("Delete").Index AndAlso e.RowIndex >= 0 Then

            Dim result As DialogResult = MessageBox.Show("คุณต้องการลบรายการนี้หรือไม่ ? ", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then

                Dim Report_No_P As String = Trim(DG_Master.Rows(iRow_index).Cells("Report_No").Value & "")
                Dim bSuccess_Update As Boolean = True

                Dim sSql_Delete_Report As String = " DELETE FROM Report_FTA WHERE Report_No = '" & Report_No_P & "' "
                Dim sSql_Delete_MT As String = " DELETE FROM Material_FTA WHERE Report_No = '" & Report_No_P & "' "
                Dim sSql_Delete_SB As String = " DELETE FROM SUM_BOM_FTA WHERE Report_No = '" & Report_No_P & "' "

                If bSuccess_Update = True Then

                    MessageBox.Show("ลบรายการสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                    Call DG_Master_Detail()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

                Else

                    MessageBox.Show("ลบรายการล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If

        ElseIf e.ColumnIndex = DG_Master.Columns("Edit").Index AndAlso e.RowIndex >= 0 Then

            Report_No_E = Trim(DG_Master.Rows(iRow_index).Cells("Report_No").Value & "")
            Report_Date_E = Trim(DG_Master.Rows(iRow_index).Cells("Report_Date").Value & "")
            Report_Name_E = Trim(DG_Master.Rows(iRow_index).Cells("Report_Name").Value & "")
            PARENT_PART_NO_E = Trim(DG_Master.Rows(iRow_index).Cells("PARENT_PART_NO").Value & "")
            LAST_APPROVE_DATE_E = Trim(DG_Master.Rows(iRow_index).Cells("LAST_APPROVE_DATE").Value & "")
            PROFIT_UNIT_E = Trim(DG_Master.Rows(iRow_index).Cells("PROFIT_UNIT").Value & "")
            TRANSPORTATION_COST_E = Trim(DG_Master.Rows(iRow_index).Cells("TRANSPORTATION_COST").Value & "")
            FOB_PRICE_E = Trim(DG_Master.Rows(iRow_index).Cells("FOB_PRICE").Value & "")
            Exchange_Rate_Type_E = Trim(DG_Master.Rows(iRow_index).Cells("Exchange_Rate_Type").Value & "")

            Frm_Edit_Report.Dispose()
            Frm_Edit_Report.ShowDialog()

        ElseIf e.ColumnIndex = DG_Master.Columns("Export").Index AndAlso e.RowIndex >= 0 Then

            Import_Status = "GET"

            Dim Parent_Part_No As String = Trim(DG_Master.Rows(iRow_index).Cells("PARENT_PART_NO").Value & "")
            Dim Last_Approve_Date As DateTime = Trim(DG_Master.Rows(iRow_index).Cells("LAST_APPROVE_DATE").Value & "")

            LAST_APPROVE_DATE_P = Trim(DG_Master.Rows(iRow_index).Cells("LAST_APPROVE_DATE").Value & "")
            PARENT_PART_NO_P = Trim(DG_Master.Rows(iRow_index).Cells("PARENT_PART_NO").Value & "")
            Profit_Unit_P = Trim(DG_Master.Rows(iRow_index).Cells("PROFIT_UNIT").Value & "")
            Transportation_Cost_P = Trim(DG_Master.Rows(iRow_index).Cells("TRANSPORTATION_COST").Value & "")
            FOB_Price_P = Trim(DG_Master.Rows(iRow_index).Cells("FOB_PRICE").Value & "")
            Exchange_Rate_Text = Trim(DG_Master.Rows(iRow_index).Cells("Exchange_Rate_Type").Value & "")

            Dim Report_No_P As String = Trim(DG_Master.Rows(iRow_index).Cells("Report_No").Value & "")

            If Import_Status = "GET" Then

                If OLEDB_Dr_Get_IFS_M.HasRows Then

                        While OLEDB_Dr_Get_IFS_M.Read

                            Dim data As New IFS_M()
                            data.PARENT_PART_NO = Trim(OLEDB_Dr_Get_IFS_M("PARENT_PART_NO") & "")

                            If IsDBNull(OLEDB_Dr_Get_IFS_M("LAST_APPROVE_DATE")) Then
                                data.LAST_APPROVE_DATE = Nothing
                            Else
                                data.LAST_APPROVE_DATE = DateTime.Parse(OLEDB_Dr_Get_IFS_M("LAST_APPROVE_DATE").ToString())
                            End If

                            data.PART_NO = Trim(OLEDB_Dr_Get_IFS_M("PART_NO") & "")
                            data.COMPANY_MATERIAL_NAME = Trim(OLEDB_Dr_Get_IFS_M("COMPANY_MATERIAL_NAME") & "")
                            data.HARMONIZE_CODE = Trim(OLEDB_Dr_Get_IFS_M("HARMONIZE_CODE") & "")
                            data.COUNTRY_OF_ORIGIN = Trim(OLEDB_Dr_Get_IFS_M("COUNTRY_OF_ORIGIN") & "")
                            data.UNIT_MEAS = Trim(OLEDB_Dr_Get_IFS_M("UNIT_MEAS") & "")
                            data.UNIT_MEAS_TH = ""

                            If IsDBNull(OLEDB_Dr_Get_IFS_M("INVOICE_PRICE_USD")) Then
                                data.INVOICE_PRICE_USD = 0D
                            Else
                                data.INVOICE_PRICE_USD = Convert.ToDecimal(OLEDB_Dr_Get_IFS_M("INVOICE_PRICE_USD"))
                            End If

                            If IsDBNull(OLEDB_Dr_Get_IFS_M("QTY_PER_ASSEMBLY")) Then
                                data.QTY_PER_ASSEMBLY = 0D
                            Else
                                data.QTY_PER_ASSEMBLY = Convert.ToDecimal(OLEDB_Dr_Get_IFS_M("QTY_PER_ASSEMBLY"))
                            End If

                            Data_IFS_M.Add(data)

                        End While

                    End If

                    IFS_M_JOIN_UOM.Clear()



                If OLEDB_Dr_Get_IFS_B.HasRows Then

                        While OLEDB_Dr_Get_IFS_B.Read

                            Dim data As New IFS_B()

                            data.SESSION_ID = Trim(OLEDB_Dr_Get_IFS_B("SESSION_ID") & "")

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("REQUEST_DATE")) Then
                                data.REQUEST_DATE = Nothing
                            Else
                                data.REQUEST_DATE = DateTime.Parse(OLEDB_Dr_Get_IFS_B("REQUEST_DATE").ToString())
                            End If

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("LAST_APPROVE_DATE")) Then
                                data.LAST_APPROVE_DATE = Nothing
                            Else
                                data.LAST_APPROVE_DATE = DateTime.Parse(OLEDB_Dr_Get_IFS_B("LAST_APPROVE_DATE").ToString())
                            End If

                            data.CONTRACT = Trim(OLEDB_Dr_Get_IFS_B("CONTRACT") & "")
                            data.PARENT_PART_NO = Trim(OLEDB_Dr_Get_IFS_B("PARENT_PART_NO") & "")
                            data.PARENT_DESC = Trim(OLEDB_Dr_Get_IFS_B("PARENT_DESC") & "")
                            data.COUNTRY_OF_ORIGIN = Trim(OLEDB_Dr_Get_IFS_B("COUNTRY_OF_ORIGIN") & "")
                            data.COO_FACTORY_LICENSE = Trim(OLEDB_Dr_Get_IFS_B("COO_FACTORY_LICENSE") & "")
                            data.INVOICE_CURRENCY = Trim(OLEDB_Dr_Get_IFS_B("INVOICE_CURRENCY") & "")

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("QTY_PER_ASSEMBLY")) Then
                                data.QTY_PER_ASSEMBLY = 0D
                            Else
                                data.QTY_PER_ASSEMBLY = Convert.ToDecimal(OLEDB_Dr_Get_IFS_B("QTY_PER_ASSEMBLY"))
                            End If

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("INVOICE_PRICE")) Then
                                data.INVOICE_PRICE = 0D
                            Else
                                data.INVOICE_PRICE = Convert.ToDecimal(OLEDB_Dr_Get_IFS_B("INVOICE_PRICE"))
                            End If

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("INVOICE_PRICE_USD")) Then
                                data.INVOICE_PRICE_USD = 0D
                            Else
                                data.INVOICE_PRICE_USD = Convert.ToDecimal(OLEDB_Dr_Get_IFS_B("INVOICE_PRICE_USD"))
                            End If

                            If IsDBNull(OLEDB_Dr_Get_IFS_B("MAT_COST")) Then
                                data.MAT_COST = 0D
                            Else
                                data.MAT_COST = Convert.ToDecimal(OLEDB_Dr_Get_IFS_B("MAT_COST"))
                            End If

                            data.HS_CODE_4DIGIT_MATCH = Trim(OLEDB_Dr_Get_IFS_B("HS_CODE_4DIGIT_MATCH") & "")
                            data.HS_CODE_4DIGIT_UNMATCH = Trim(OLEDB_Dr_Get_IFS_B("HS_CODE_4DIGIT_UNMATCH") & "")

                            Data_IFS_B.Add(data)

                        End While

                    End If

                    OLEDB_Dr_Get_FTA.Close()
                    OLEDB_Conn_Get_FTA.Close()
                    OLEDB_Conn_Get_FTA.Dispose()
                    OLEDB_Conn_Get_FTA = Nothing

                    OLEDB_Dr_Get_IFS_M.Close()
                    OLEDB_Dr_Get_IFS_B.Close()
                    OLEDB_Conn_Get_IFS.Close()
                    OLEDB_Conn_Get_IFS.Dispose()
                    OLEDB_Conn_Get_IFS = Nothing

                    Frm_Export_FTA.Dispose()
                    Frm_Export_FTA.ShowDialog()

                    'End If

                    'End If

                End If

        End If



    End Sub


End Class