Imports System.Data.OleDb

Public Class Frm_Edit_Report

    Dim OLEDB_Conn_Update As OleDbConnection
    Dim OLEDB_Comm_Update As OleDbCommand
    Dim OLEDB_Update_Trans As OleDbTransaction

    '<----------------------------------------- Load Page -------------------------------------------------->

    Private Sub Frm_Edit_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txt_Report_Date.Value = Report_Date_E
        txt_LAST_APPROVE_DATE.Value = LAST_APPROVE_DATE_E
        txt_PARENT_PART_NO.Text = PARENT_PART_NO_E
        txt_Profit_Unit.Text = PROFIT_UNIT_E
        txt_Transportation_Cost.Text = TRANSPORTATION_COST_E
        txt_FOB_Price.Text = FOB_PRICE_E
        txt_Report_Name.Text = Report_Name_E

        If Exchange_Rate_Type_E = "THB" Then
            Chk_THB.Checked = True
            Chk_USD.Checked = False
        Else
            Chk_THB.Checked = False
            Chk_USD.Checked = True
        End If

    End Sub

    '<----------------------------------------- Input Event -------------------------------------------------->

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

    '<----------------------------------------- Update Report -------------------------------------------------->

    Private Sub Btn_Edit_Click(sender As Object, e As EventArgs) Handles Btn_Edit.Click

        If MessageBox.Show("ท่านต้องการแก้ไขรายการนี้หรือไม่ ?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = MsgBoxResult.Yes Then

            If txt_Report_Name.Text = "" Then

                MessageBox.Show("กรุณากรอก Report Name", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ElseIf txt_Profit_Unit.Text = "" Then

                MessageBox.Show("กรุณากรอก Profit / Unit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ElseIf txt_Transportation_Cost.Text = "" Then

                MessageBox.Show("กรุณากรอก Transportation Cost / Unit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            ElseIf txt_FOB_Price.Text = "" Then

                MessageBox.Show("กรุณากรอก FOB Price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Else

                Dim Report_Name_P As String = Trim(txt_Report_Name.Text & "")
                Dim Profit_Unit_P As String = Trim(txt_Profit_Unit.Text & "")
                Dim Transportation_Cost_P As String = Trim(txt_Transportation_Cost.Text & "")
                Dim FOB_Price_P As String = Trim(txt_FOB_Price.Text & "")
                Dim Report_No_P As String = Report_No_E
                Dim FX_Rate_P As String = ""

                If Chk_THB.Checked = True Then
                    FX_Rate_P = "THB"
                Else
                    FX_Rate_P = "USD"
                End If


                Dim bSuccess_Update As Boolean = True


                If bSuccess_Update = True Then
                    Frm_FTA_Calculate.Btn_Reload.PerformClick()
                    If MessageBox.Show("แก้รายการสำเร็จ", "Question", MessageBoxButtons.OK, MessageBoxIcon.Information) = MsgBoxResult.Ok Then
                        Me.Close()
                    End If

                Else

                    MessageBox.Show("แก้รายการไขล้มเหลว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                End If

                End If

            End If





    End Sub






End Class