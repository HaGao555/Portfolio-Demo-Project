Imports System.Data.OleDb

Public Class Frm_Master_UOM

    Dim dDate_Now As DateTime

    Dim Current_No As String

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    Dim OLEDB_Conn1 As OleDbConnection
    Dim OLEDB_Comm1 As OleDbCommand
    Dim OLEDB_Dr1 As OleDbDataReader

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Master_UOM_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        dDate_Now = Get_DateNow_From_Server()
        Call Get_No_UOM()
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    '<----------------------------------------- Button Function -------------------------------------------------->

    Private Sub Btn_Export_Click(sender As Object, e As EventArgs) Handles Btn_Export.Click

        Frm_Export_UOM.Dispose()
        Frm_Export_UOM.ShowDialog()

    End Sub

    Dim OLEDB_Com_Get_UOM As OleDbCommand
    Dim OLEDB_Dr_Get_UOM As OleDbDataReader

    Private Sub Btn_Delete_Click(sender As Object, e As EventArgs) Handles Btn_Delete.Click
        If MessageBox.Show("ท่านต้องการลบรายการนี้หรือไม่ ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = MsgBoxResult.Yes Then

            If txt_No.Text = "" Then

                MessageBox.Show("กรุณาตรวจสอบ No. ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Dim Noo = Trim(txt_No.Text & "")

                Dim bSuccess_Update As Boolean = True



                If bSuccess_Update = True Then

                    MessageBox.Show("ลบสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Call Get_No_UOM()
                    Call Reset_Form()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                    Call DG_Master_Detail()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

                Else

                    MessageBox.Show("ลบล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If

        End If
    End Sub

    Private Sub Btn_Edit_Click(sender As Object, e As EventArgs) Handles Btn_Edit.Click

        If MessageBox.Show("ท่านต้องการแก้ไขรายการนี้หรือไม่ ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = MsgBoxResult.Yes Then

            If txt_UOM_TH.Text = "" Then

                MessageBox.Show("กรุณากรอก ช่อง UOM TH", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ElseIf txt_UOM_EN.Text = "" Then

                MessageBox.Show("กรุณากรอก ช่อง UOM EN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Dim Noo = Trim(txt_No.Text & "")
                Dim IFS_UOM_TH As String = Trim(txt_UOM_TH.Text & "")
                Dim IFS_UOM_EN As String = Trim(txt_UOM_EN.Text & "")


                Dim bSuccess_Update As Boolean = True



                If bSuccess_Update = True Then

                    MessageBox.Show("แก้ไขสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Call Get_No_UOM()
                    Call Reset_Form()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                    Call DG_Master_Detail()
                    Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

                Else

                    MessageBox.Show("แก้ไขล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

            End If

        End If


    End Sub

    Private Sub Btn_Search_Click(sender As Object, e As EventArgs) Handles Btn_Search.Click

        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Private Sub Btn_Reset_Click(sender As Object, e As EventArgs) Handles Btn_Reset.Click

        dDate_Now = Get_DateNow_From_Server()
        Call Get_No_UOM()
        Call Reset_Form()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

    End Sub

    Dim OLEDB_Conn_Save_UOM As OleDbConnection
    Dim OLEDB_Comm_Save_UOM As OleDbCommand
    Dim OLEDB_Save_UOM_Trans As OleDbTransaction

    Private Sub Btn_Save_Click(sender As Object, e As EventArgs) Handles Btn_Save.Click

        Get_No_UOM()
        txt_No.Text = (Convert.ToInt32(Current_No) + 1).ToString()

        Dim Noo = Trim(txt_No.Text & "")
        Dim IFS_UOM_TH = Trim(txt_UOM_TH.Text & "")
        Dim IFS_UOM_EN = Trim(txt_UOM_EN.Text & "")


        If txt_UOM_TH.Text = "" Then

            MessageBox.Show("กรุณากรอก ช่อง UOM TH", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        ElseIf txt_UOM_EN.Text = "" Then

            MessageBox.Show("กรุณากรอก ช่อง UOM EN", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Else

            Dim bSuccess_Update As Boolean = True


            If bSuccess_Update = True Then

                MessageBox.Show("บันทึกสำเร็จ", "Information!", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Call Get_No_UOM()
                Call Reset_Form()
                Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
                Call DG_Master_Detail()
                Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default

            Else

                MessageBox.Show("บันทึกล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If

        End If

    End Sub

    Private Sub Reset_Form()

        txt_UOM_TH.Text = ""
        txt_UOM_EN.Text = ""
        txt_No.Text = (Convert.ToInt32(Current_No) + 1).ToString()

        ' Btn_Search.Enabled = True
        Btn_Edit.Enabled = False
        Btn_Save.Enabled = True
        ProgressBar_DGV_Header.Visible = False

    End Sub

    '<----------------------------------------- Load No -------------------------------------------------->

    Dim OLEDB_Con_Get_No As OleDbConnection
    Dim OLEDB_Com_Get_No As OleDbCommand
    Dim OLEDB_Dr_Get_No As OleDbDataReader

    Private Sub Get_No_UOM()



    End Sub

    '<----------------------------------------- Data Table -------------------------------------------------->

    Private Sub DG_Master_Header()

        DG_Master.Columns.Clear()

        DG_Master.Columns.Add("No", "No.")
        DG_Master.Columns("No").Width = 50

        DG_Master.Columns.Add("IFS_UOM_TH", "UOM TH")
        DG_Master.Columns("IFS_UOM_TH").Width = 100

        DG_Master.Columns.Add("IFS_UOM_EN", "UOM EN")
        DG_Master.Columns("IFS_UOM_EN").Width = 110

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

    Private Sub DG_Master_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DG_Master.CellClick

        Dim iRow_index As Integer = e.RowIndex

        If iRow_index > -1 Then

            ' Btn_Search.Enabled = False
            Btn_Save.Enabled = False
            Btn_Edit.Enabled = True

            txt_No.Text = Trim(DG_Master.Rows(iRow_index).Cells("No").Value & "")
            txt_UOM_TH.Text = Trim(DG_Master.Rows(iRow_index).Cells("IFS_UOM_TH").Value & "")
            txt_UOM_EN.Text = Trim(DG_Master.Rows(iRow_index).Cells("IFS_UOM_EN").Value & "")

        End If

    End Sub


End Class






