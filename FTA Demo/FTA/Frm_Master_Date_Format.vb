Imports System.Data.OleDb

Public Class Frm_Master_Date_Format

    Dim dDate_Now As DateTime

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Master_Date_Format_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ToolTip1.SetToolTip(txt_Format_Date, "y(ปี)ตัวเล็ก, M(เดือน)ตัวใหญ่, d(วัน)ตัวเล็ก")

        dDate_Now = Get_DateNow_From_Server()

        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Reset_Form()

        txt_Format_Date.Text = ""

        Btn_Edit.Enabled = False
        Btn_Save.Enabled = True
        Btn_Delete.Enabled = False
        ProgressBar_DGV_Header.Visible = False

    End Sub

    '<----------------------------------------- Button Event -------------------------------------------------->

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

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

    Private Sub Btn_Edit_Click(sender As Object, e As EventArgs) Handles Btn_Edit.Click

        Dim Format_P As String = Trim(txt_Format_Date.Text & "")

        If txt_Format_Date.Text = "" Then

            MessageBox.Show("กรุณากรอก Date Format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Else

            Dim Noo = FORMAT_NO_V

            Dim bSuccess_Update As Boolean = True

            If bSuccess_Update = True Then

                MessageBox.Show("บันทึกสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Frm_Master_Vender.Get_Format_Date()

                Call Reset_Form()
                Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                Call DG_Master_Detail()
                Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

            Else

                MessageBox.Show("บันทึกล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        End If

    End Sub

    Dim OLEDB_Conn_Delete As OleDbConnection
    Dim OLEDB_Comm_Delete As OleDbCommand
    Dim OLEDB_Delete_Trans As OleDbTransaction

    Private Sub Btn_Delete_Click(sender As Object, e As EventArgs) Handles Btn_Delete.Click

        Dim Format_P As String = Trim(txt_Format_Date.Text & "")

    End Sub

    Dim OLEDB_Conn_Insert As OleDbConnection
    Dim OLEDB_Comm_Insert As OleDbCommand
    Dim OLEDB_Insert_Trans As OleDbTransaction

    Private Sub Btn_Save_Click(sender As Object, e As EventArgs) Handles Btn_Save.Click

        Dim Format_P As String = Trim(txt_Format_Date.Text & "")

    End Sub

    '<----------------------------------------- Data Table -------------------------------------------------->

    Private Sub DG_Master_Header()

        DG_Master.Columns.Clear()
        DG_Master.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        DG_Master.Columns.Add("FORMAT_NO", "FORMAT_NO")
        DG_Master.Columns("FORMAT_NO").FillWeight = 150
        DG_Master.Columns("FORMAT_NO").Visible = False

        DG_Master.Columns.Add("FORMAT", "FORMAT")
        DG_Master.Columns("FORMAT").FillWeight = 150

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

    Dim FORMAT_NO_V As String = ""
    Private Sub DG_Master_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellContentClick

        Dim iRow_index As Integer = e.RowIndex

        If iRow_index > -1 Then

            ' Btn_Search.Enabled = False
            Btn_Save.Enabled = False
            Btn_Edit.Enabled = True
            Btn_Delete.Enabled = True

            FORMAT_NO_V = Trim(DG_Master.Rows(iRow_index).Cells("FORMAT_NO").Value & "")
            txt_Format_Date.Text = Trim(DG_Master.Rows(iRow_index).Cells("FORMAT").Value & "")


        End If

    End Sub


End Class