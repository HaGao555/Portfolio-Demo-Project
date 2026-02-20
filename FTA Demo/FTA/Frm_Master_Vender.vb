Imports System.Data.OleDb
Imports System.Collections.Generic

Public Class Frm_Master_Vender

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Master_Vender_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDate_Now = Get_DateNow_From_Server()

        Call Get_Format_Date()
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Dim OLEDB_Conn_Get_Format As OleDbConnection
    Dim OLEDB_Comm_Get_Format As OleDbCommand
    Dim OLEDB_Dr_Get_Format As OleDbDataReader

    Public Sub Get_Format_Date()


    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click

        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Reset_Form()

        txt_Vender_Name.Text = ""
        txt_C_Invoice_No.Text = ""
        txt_N_Invoice_No.Text = ""
        txt_C_Desc.Text = ""
        txt_N_Desc.Text = ""
        txt_C_Tariff_Code.Text = ""
        txt_N_Tariff_Code.Text = ""
        txt_C_Declaration_No.Text = ""
        txt_N_Declaration_No.Text = ""
        txt_C_Import_Date.Text = ""
        txt_N_Import_Date.Text = ""
        txt_Import_Date_Format.Text = ""

        ' Btn_Search.Enabled = True
        Btn_Edit.Enabled = False
        Btn_Save.Enabled = True
        Btn_Delete.Enabled = False
        ProgressBar_DGV_Header.Visible = False

    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub


    '<----------------------------------------- Button Function -------------------------------------------------->

    Private Sub Btn_Data_Format_Click(sender As Object, e As EventArgs) Handles Btn_Data_Format.Click

        Frm_Master_Date_Format.Dispose()
        Frm_Master_Date_Format.ShowDialog()

    End Sub

    Dim OLEDB_Comm_Update_Insert As OleDbCommand
    Dim OLEDB_Comm_Select_Update As OleDbCommand
    Dim OLEDB_Dr_Select_Update As OleDbDataReader

    Private Sub Btn_Edit_Click(sender As Object, e As EventArgs) Handles Btn_Edit.Click

        Dim Vender_Name_P As String = Trim(txt_Vender_Name.Text & "")

        Dim C_Invoice_No_P As String = Trim(txt_C_Invoice_No.Text & "")
        Dim N_Invoice_No_P As String = Trim(txt_N_Invoice_No.Text & "")
        Dim C_Desc_P As String = Trim(txt_C_Desc.Text & "")
        Dim N_Desc_P As String = Trim(txt_N_Desc.Text & "")
        Dim C_Tariff_Code_P As String = Trim(txt_C_Tariff_Code.Text & "")
        Dim N_Tariff_Code_P As String = Trim(txt_N_Tariff_Code.Text & "")
        Dim C_Declaration_No_P As String = Trim(txt_C_Declaration_No.Text & "")
        Dim N_Declaration_No_P As String = Trim(txt_N_Declaration_No.Text & "")
        Dim C_Import_Date_P As String = Trim(txt_C_Import_Date.Text & "")
        Dim N_Import_Date_P As String = Trim(txt_N_Import_Date.Text & "")
        Dim N_Import_Date_Format_P As String = Trim(txt_Import_Date_Format.Text & "")

        If MessageBox.Show("ท่านต้องการอัพเดทรายการนี้หรือไม่ ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = MsgBoxResult.Yes Then

            If VENDER_NO_V = "" Then

                MessageBox.Show("กรุณาตรวจสอบข้อมูล ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Dim Noo = VENDER_NO_V

                Dim bSuccess_Update As Boolean = True



                If bSuccess_Update = True Then

                    MessageBox.Show("อัพเดทรายการสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Call Reset_Form()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                    Call DG_Master_Detail()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

                Else

                    MessageBox.Show("อัพเดทรายการล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If

        End If



    End Sub

    Dim OLEDB_Conn_Delete As OleDbConnection
    Dim OLEDB_Comm_Delete As OleDbCommand
    Dim OLEDB_Comm_Delete_Insert As OleDbCommand
    Dim OLEDB_Comm_Delete_Select As OleDbCommand
    Dim OLEDB_Dr_Select_Delete As OleDbDataReader
    Dim OLEDB_Delete_Trans As OleDbTransaction

    Private Sub Btn_Delete_Click(sender As Object, e As EventArgs) Handles Btn_Delete.Click

        Dim Vender_Name_P As String = Trim(txt_Vender_Name.Text & "")

        Dim C_Invoice_No_P As String = Trim(txt_C_Invoice_No.Text & "")
        Dim N_Invoice_No_P As String = Trim(txt_N_Invoice_No.Text & "")
        Dim C_Desc_P As String = Trim(txt_C_Desc.Text & "")
        Dim N_Desc_P As String = Trim(txt_N_Desc.Text & "")
        Dim C_Tariff_Code_P As String = Trim(txt_C_Tariff_Code.Text & "")
        Dim N_Tariff_Code_P As String = Trim(txt_N_Tariff_Code.Text & "")
        Dim C_Declaration_No_P As String = Trim(txt_C_Declaration_No.Text & "")
        Dim N_Declaration_No_P As String = Trim(txt_N_Declaration_No.Text & "")
        Dim C_Import_Date_P As String = Trim(txt_C_Import_Date.Text & "")
        Dim N_Import_Date_P As String = Trim(txt_N_Import_Date.Text & "")
        Dim N_Import_Date_Format_P As String = Trim(txt_Import_Date_Format.Text & "")

        If MessageBox.Show("ท่านต้องการลบรายการนี้หรือไม่ ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = MsgBoxResult.Yes Then

            If VENDER_NO_V = "" Then

                MessageBox.Show("กรุณาตรวจสอบข้อมูล ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Dim Noo = VENDER_NO_V

                Dim bSuccess_Update As Boolean = True



                If bSuccess_Update = True Then

                    MessageBox.Show("ลบรายการสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    Call Reset_Form()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                    Call DG_Master_Detail()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

                Else

                    MessageBox.Show("ลบรายการล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If

        End If

    End Sub

    Dim OLEDB_Conn_Insert As OleDbConnection
    Dim OLEDB_Comm_Insert As OleDbCommand
    Dim OLEDB_Insert_Trans As OleDbTransaction

    Private Sub Btn_Save_Click(sender As Object, e As EventArgs) Handles Btn_Save.Click


    End Sub

    '<----------------------------------------- Data Table -------------------------------------------------->

    Private Sub DG_Master_Header()

        DG_Master.Columns.Clear()
        DG_Master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DG_Master.Columns.Add("VENDER_NO", "VENDER_NO")
        DG_Master.Columns("VENDER_NO").FillWeight = 150
        DG_Master.Columns("VENDER_NO").Visible = False

        DG_Master.Columns.Add("VENDER_NAME", "Vender")
        DG_Master.Columns("VENDER_NAME").FillWeight = 150

        '<----------------------------------------------->

        DG_Master.Columns.Add("COLUM_INVOICE_NO", "COLUM_INVOICE_NO")
        DG_Master.Columns("COLUM_INVOICE_NO").FillWeight = 150
        DG_Master.Columns("COLUM_INVOICE_NO").Visible = False

        DG_Master.Columns.Add("COLUM_INVOICE_NO_NAME", "COLUM_INVOICE_NO_NAME")
        DG_Master.Columns("COLUM_INVOICE_NO_NAME").FillWeight = 150
        DG_Master.Columns("COLUM_INVOICE_NO_NAME").Visible = False

        DG_Master.Columns.Add("COLUM_DESC_EN", "COLUM_DESC_EN")
        DG_Master.Columns("COLUM_DESC_EN").FillWeight = 150
        DG_Master.Columns("COLUM_DESC_EN").Visible = False

        DG_Master.Columns.Add("COLUM_DESC_EN_NAME", "COLUM_DESC_EN_NAME")
        DG_Master.Columns("COLUM_DESC_EN_NAME").FillWeight = 150
        DG_Master.Columns("COLUM_DESC_EN_NAME").Visible = False

        DG_Master.Columns.Add("COLUM_TARIFF_CODE", "COLUM_TARIFF_CODE")
        DG_Master.Columns("COLUM_TARIFF_CODE").FillWeight = 150
        DG_Master.Columns("COLUM_TARIFF_CODE").Visible = False

        DG_Master.Columns.Add("COLUM_TARIFF_CODE_NAME", "COLUM_TARIFF_CODE_NAME")
        DG_Master.Columns("COLUM_TARIFF_CODE_NAME").FillWeight = 150
        DG_Master.Columns("COLUM_TARIFF_CODE_NAME").Visible = False

        DG_Master.Columns.Add("COLUM_DECLARATION_NO", "COLUM_DECLARATION_NO")
        DG_Master.Columns("COLUM_DECLARATION_NO").FillWeight = 150
        DG_Master.Columns("COLUM_DECLARATION_NO").Visible = False

        DG_Master.Columns.Add("COLUM_DECLARATION_NO_NAME", "COLUM_DECLARATION_NO_NAME")
        DG_Master.Columns("COLUM_DECLARATION_NO_NAME").FillWeight = 150
        DG_Master.Columns("COLUM_DECLARATION_NO_NAME").Visible = False

        DG_Master.Columns.Add("COLUM_IMPORT_DATE", "COLUM_IMPORT_DATE")
        DG_Master.Columns("COLUM_IMPORT_DATE").FillWeight = 150
        DG_Master.Columns("COLUM_IMPORT_DATE").Visible = False

        DG_Master.Columns.Add("COLUM_IMPORT_DATE_NAME", "COLUM_IMPORT_DATE_NAME")
        DG_Master.Columns("COLUM_IMPORT_DATE_NAME").FillWeight = 150
        DG_Master.Columns("COLUM_IMPORT_DATE_NAME").Visible = False

        DG_Master.Columns.Add("COLUM_IMPORT_DATE_FORMAT", "COLUM_IMPORT_DATE_FORMAT")
        DG_Master.Columns("COLUM_IMPORT_DATE_FORMAT").FillWeight = 150
        DG_Master.Columns("COLUM_IMPORT_DATE_FORMAT").Visible = False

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



        Return iCount_Header_Row

    End Function

    Private Sub DG_Master_Detail()



    End Sub


    Dim VENDER_NO_V As String = ""
    Private Sub DG_Master_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellContentClick

        Dim iRow_index As Integer = e.RowIndex

        If iRow_index > -1 Then

            ' Btn_Search.Enabled = False
            Btn_Save.Enabled = False
            Btn_Edit.Enabled = True
            Btn_Delete.Enabled = True

            VENDER_NO_V = Trim(DG_Master.Rows(iRow_index).Cells("VENDER_NO").Value & "")
            txt_Vender_Name.Text = Trim(DG_Master.Rows(iRow_index).Cells("VENDER_NAME").Value & "")
            txt_C_Invoice_No.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_INVOICE_NO").Value & "")
            txt_N_Invoice_No.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_INVOICE_NO_NAME").Value & "")
            txt_C_Desc.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_DESC_EN").Value & "")
            txt_N_Desc.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_DESC_EN_NAME").Value & "")
            txt_C_Tariff_Code.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_TARIFF_CODE").Value & "")
            txt_N_Tariff_Code.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_TARIFF_CODE_NAME").Value & "")
            txt_C_Declaration_No.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_DECLARATION_NO").Value & "")
            txt_N_Declaration_No.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_DECLARATION_NO_NAME").Value & "")
            txt_C_Import_Date.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_IMPORT_DATE").Value & "")
            txt_N_Import_Date.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_IMPORT_DATE_NAME").Value & "")
            txt_Import_Date_Format.Text = Trim(DG_Master.Rows(iRow_index).Cells("COLUM_IMPORT_DATE_FORMAT").Value & "")

        End If

    End Sub

    '<---------------------------------------------------- Event -------------------------------------------------------->

    Private Sub txt_C_Invoice_No_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_C_Invoice_No.KeyPress
        ' ตรวจสอบว่าตัวอักษรเป็น A-Z หรือ a-z หรือไม่
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "A"c OrElse e.KeyChar > "Z"c) AndAlso (e.KeyChar < "a"c OrElse e.KeyChar > "z"c) Then
            e.Handled = True ' ถ้าไม่ใช่ A-Z หรือ a-z ให้ยกเลิกการกรอก
        End If
    End Sub

    Private Sub txt_C_Invoice_No_TextChanged(sender As Object, e As EventArgs) Handles txt_C_Invoice_No.TextChanged
        ' ทำให้เป็นตัวพิมพ์ใหญ่เสมอ
        txt_C_Invoice_No.Text = txt_C_Invoice_No.Text.ToUpper()
        ' ย้ายตำแหน่งเคอร์เซอร์ไปที่ตัวอักษรสุดท้ายเพื่อป้องกันปัญหาการแปลงเป็นตัวพิมพ์ใหญ่
        txt_C_Invoice_No.SelectionStart = txt_C_Invoice_No.Text.Length
    End Sub

    Private Sub txt_C_Desc_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_C_Desc.KeyPress
        ' ตรวจสอบว่าตัวอักษรเป็น A-Z หรือ a-z หรือไม่
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "A"c OrElse e.KeyChar > "Z"c) AndAlso (e.KeyChar < "a"c OrElse e.KeyChar > "z"c) Then
            e.Handled = True ' ถ้าไม่ใช่ A-Z หรือ a-z ให้ยกเลิกการกรอก
        End If
    End Sub

    Private Sub txt_C_Desc_TextChanged(sender As Object, e As EventArgs) Handles txt_C_Desc.TextChanged
        ' ทำให้เป็นตัวพิมพ์ใหญ่เสมอ
        txt_C_Desc.Text = txt_C_Desc.Text.ToUpper()
        ' ย้ายตำแหน่งเคอร์เซอร์ไปที่ตัวอักษรสุดท้ายเพื่อป้องกันปัญหาการแปลงเป็นตัวพิมพ์ใหญ่
        txt_C_Desc.SelectionStart = txt_C_Desc.Text.Length
    End Sub

    Private Sub txt_C_Tariff_Code_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_C_Tariff_Code.KeyPress
        ' ตรวจสอบว่าตัวอักษรเป็น A-Z หรือ a-z หรือไม่
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "A"c OrElse e.KeyChar > "Z"c) AndAlso (e.KeyChar < "a"c OrElse e.KeyChar > "z"c) Then
            e.Handled = True ' ถ้าไม่ใช่ A-Z หรือ a-z ให้ยกเลิกการกรอก
        End If
    End Sub

    Private Sub txt_C_Tariff_Code_TextChanged(sender As Object, e As EventArgs) Handles txt_C_Tariff_Code.TextChanged
        ' ทำให้เป็นตัวพิมพ์ใหญ่เสมอ
        txt_C_Tariff_Code.Text = txt_C_Tariff_Code.Text.ToUpper()
        ' ย้ายตำแหน่งเคอร์เซอร์ไปที่ตัวอักษรสุดท้ายเพื่อป้องกันปัญหาการแปลงเป็นตัวพิมพ์ใหญ่
        txt_C_Tariff_Code.SelectionStart = txt_C_Tariff_Code.Text.Length
    End Sub

    Private Sub txt_C_Declaration_No_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_C_Declaration_No.KeyPress
        ' ตรวจสอบว่าตัวอักษรเป็น A-Z หรือ a-z หรือไม่
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "A"c OrElse e.KeyChar > "Z"c) AndAlso (e.KeyChar < "a"c OrElse e.KeyChar > "z"c) Then
            e.Handled = True ' ถ้าไม่ใช่ A-Z หรือ a-z ให้ยกเลิกการกรอก
        End If
    End Sub

    Private Sub txt_C_Declaration_No_TextChanged(sender As Object, e As EventArgs) Handles txt_C_Declaration_No.TextChanged
        ' ทำให้เป็นตัวพิมพ์ใหญ่เสมอ
        txt_C_Declaration_No.Text = txt_C_Declaration_No.Text.ToUpper()
        ' ย้ายตำแหน่งเคอร์เซอร์ไปที่ตัวอักษรสุดท้ายเพื่อป้องกันปัญหาการแปลงเป็นตัวพิมพ์ใหญ่
        txt_C_Declaration_No.SelectionStart = txt_C_Declaration_No.Text.Length
    End Sub

    Private Sub txt_C_Import_Date_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_C_Import_Date.KeyPress
        ' ตรวจสอบว่าตัวอักษรเป็น A-Z หรือ a-z หรือไม่
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "A"c OrElse e.KeyChar > "Z"c) AndAlso (e.KeyChar < "a"c OrElse e.KeyChar > "z"c) Then
            e.Handled = True ' ถ้าไม่ใช่ A-Z หรือ a-z ให้ยกเลิกการกรอก
        End If
    End Sub

    Private Sub txt_C_Import_Date_TextChanged(sender As Object, e As EventArgs) Handles txt_C_Import_Date.TextChanged
        ' ทำให้เป็นตัวพิมพ์ใหญ่เสมอ
        txt_C_Import_Date.Text = txt_C_Import_Date.Text.ToUpper()
        ' ย้ายตำแหน่งเคอร์เซอร์ไปที่ตัวอักษรสุดท้ายเพื่อป้องกันปัญหาการแปลงเป็นตัวพิมพ์ใหญ่
        txt_C_Import_Date.SelectionStart = txt_C_Import_Date.Text.Length
    End Sub





End Class













