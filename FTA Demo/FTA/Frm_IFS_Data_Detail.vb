Imports System.Data.OleDb

Public Class Frm_IFS_Data_Detail

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load -------------------------------------------------->

    Private Sub Frm_IFS_Data_Detail_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDate_Now = Get_DateNow_From_Server()
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Reset_Form()

        txt_LAST_APPROVE_DATE.Text = dDate_Now

        txt_LAST_APPROVE_DATE.Enabled = False
        Chk_LAST_APPROVE_DATE.Checked = False

        ProgressBar_DGV_Header.Visible = False

    End Sub

    Private Sub Chk_LAST_APPROVE_DATE_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_LAST_APPROVE_DATE.CheckedChanged

        If Chk_LAST_APPROVE_DATE.Checked = True Then
            txt_LAST_APPROVE_DATE.Enabled = True
        Else
            txt_LAST_APPROVE_DATE.Enabled = False
        End If

    End Sub

    '<----------------------------------------- Data Table -------------------------------------------------->

    Private Sub DG_Master_Header()

        DG_Master.Columns.Clear()

        DG_Master.Columns.Add("SESSION_ID", "SESSION ID")
        DG_Master.Columns("SESSION_ID").Width = 100

        DG_Master.Columns.Add("PARENT_PART_NO", "PARENT PART NO")
        DG_Master.Columns("PARENT_PART_NO").Width = 110

        DG_Master.Columns.Add("LAST_APPROVE_DATE", "LAST APPROVE DATE")
        DG_Master.Columns("LAST_APPROVE_DATE").Width = 150

        DG_Master.Columns.Add("REQUEST_DATE", "REQUEST DATE")
        DG_Master.Columns("REQUEST_DATE").Width = 150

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

        Dim Last_Approve_Date_P As DateTime = txt_LAST_APPROVE_DATE.Value

        Dim iCount_Header_Row As Integer = 0

        Return iCount_Header_Row

    End Function


    Private Sub DG_Master_Detail()

        Dim Last_Approve_Date_P As DateTime = txt_LAST_APPROVE_DATE.Value


        ProgressBar_DGV_Header.Minimum = 0
            ProgressBar_DGV_Header.Maximum = 0
            ProgressBar_DGV_Header.Value = 0
            ProgressBar_DGV_Header.Visible = True

            Call DG_Master_Header()
            DG_Master.Rows.Clear()

            Dim iCount_Header As Integer = 0
            Dim sSql_Header_Row As String = ""
            Dim sSql_Header_Row_Search As String = ""
            Dim sSql_Header_Row_OrderBy As String = ""
            Dim sSql_Header_Row_ALL As String = ""


    End Sub

    Private Sub DG_Master_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellContentClick

        Dim iRow_index As Integer = e.RowIndex

        If e.ColumnIndex AndAlso e.RowIndex >= 0 Then

            Frm_FTA_Calculate.txt_LAST_APPROVE_DATE.Value = Convert.ToDateTime(Trim(DG_Master.Rows(iRow_index).Cells("LAST_APPROVE_DATE").Value & ""))
            Frm_FTA_Calculate.Chk_LAST_APPROVE_DATE.Checked = True
            Me.Close()

        End If

    End Sub


End Class


