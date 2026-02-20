Imports System.Data.OleDb
Imports System.Drawing

Public Class Frm_Shop_Floor_Main

    Private Sub Frm_Shop_Floor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Shop_Floor_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub
    Private Sub InitializeTimer()
        Timer1 = New Timer()
        Timer1.Interval = 1000
        AddHandler Timer1.Tick, AddressOf Timer_Tick
    End Sub
    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
    End Sub
    Private Sub InitializeStatusStrip()

        ' ตัวซ้าย
        toolStripStatusLabelVersion.Text = ModuleVariableFixed.Version
        toolStripStatusLabelVersion.Spring = False
        toolStripStatusLabelVersion.TextAlign = ContentAlignment.MiddleLeft

        ' ตัวคั่นกลาง
        toolStripStatusLabelSpacer.Spring = True   ' ดันซ้าย–ขวา

        ' ตัวขวา
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
        toolStripStatusLabelTime.Spring = False
        toolStripStatusLabelTime.TextAlign = ContentAlignment.MiddleRight

    End Sub

    Private Sub BackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackToolStripMenuItem.Click
        ModuleFunction.HistoryBack()
        Me.Hide()
    End Sub

    Private Sub ForwardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForwardToolStripMenuItem.Click
        ModuleFunction.HistoryForward()
        Me.Hide()
    End Sub

    Private Sub SetDataUser()

        Dim folderPath As String = "\\SI_SERVER\WebData2\Employee_Image"
        Dim EmpNo As String = ModuleUserSession.EmpNo
        Dim fileName As String = String.Format("{0}.jpg", EmpNo)
        Dim fileName_non As String
        If ModuleUserSession.Prefix = "Miss" Or ModuleUserSession.Prefix = "Mrs." Then
            fileName_non = "non_image_fm.png"
        Else
            fileName_non = "non_image_m.png"
        End If

        Dim fullPath As String = IO.Path.Combine(folderPath, fileName)
        Dim fullPath_non As String = IO.Path.Combine(folderPath, fileName_non)

        If IO.File.Exists(fullPath) Then
            pb_emp.Image = Image.FromFile(fullPath)
        Else
            pb_emp.Image = Image.FromFile(fullPath_non)
        End If

        Dim lastName As String = ModuleUserSession.LastName
        Dim firstChar As String
        If Not String.IsNullOrEmpty(lastName) Then
            firstChar = lastName.Substring(0, 1).ToUpper() + "."
        End If

        lb_emp_name.Text = ModuleUserSession.Name + "  " + firstChar + " | " + ModuleUserSession.PositionName

    End Sub

    Private Sub txt_shop_order_TextChanged(sender As Object, e As EventArgs) Handles txt_shop_order.KeyPress

        ModuleModelDetail.Clear()
        ModuleWorkOrder.Clear()
        ModuleWoStatus.Clear()
        Dim so As String = txt_shop_order.Text

        Try

            If GetDataWorkOrder(so) Then

                If GetDataModelConfig(ModuleWorkOrder.MODEL_NO) Then
                    Call SetSeqMaterial()
                Else
                    Exit Sub
                End If

                If CheckDataAssyOutputByOrder(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF) Then
                    If GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF) = False Then
                        Exit Sub
                    End If
                Else
                    If InsertNewDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF) Then
                        If GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF) = False Then
                            Exit Sub
                        End If
                    End If
                End If

            Else
                Exit Sub
            End If

            If GetDataWoStatus(so) = False Then
                Exit Sub
            End If

            Call SetDataInputByWorkOrder()
            'Call DG_shopfloor_Detail()

            If txt_wo_remain.Text <> "0" Then
                txt_shop_order.Enabled = False

                If txt_seq_serial.Text = "1" Then
                    txt_serial_no.Enabled = True
                    txt_serial_no.Focus()
                    txt_serial_no.BackColor = Color.LightBlue
                End If

                If txt_seq_packet.Text = "1" Then
                    txt_packet.Enabled = True
                    txt_packet.Focus()
                    txt_packet.BackColor = Color.LightBlue
                End If

                If txt_seq_lens.Text = "1" Then
                    txt_len.Enabled = True
                    txt_len.Focus()
                    txt_len.BackColor = Color.LightBlue
                End If


            End If



        Catch ex As Exception
            Dim Alert_Test As String = "โหลดข้อมูล WorkOrder ล้มเหลว!"
            Dim f As New Universal_Noti("E", Alert_Test)
            f.ShowDialog()
        End Try
    End Sub

    Private Sub SetSeqMaterial()

        txt_seq_serial.Text = ModuleModelDetail.SEQ_SERIAL
        txt_seq_packet.Text = ModuleModelDetail.SEQ_PACKET
        txt_seq_lens.Text = ModuleModelDetail.SEQ_LEN

    End Sub

    Private Sub SetDataInputByWorkOrder()

        txt_model_no.Text = ModuleModelDetail.MODEL_NO
        txt_spec_no.Text = ModuleModelDetail.SPEC_NO
        txt_model_des.Text = ModuleModelDetail.DESCRIPTION

        If txt_seq_serial.Text = "1" Then
            txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_SERIAL
        End If

        If txt_seq_packet.Text = "1" Then
            txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_PACKET
        End If

        If txt_seq_lens.Text = "1" Then
            txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_LEN
        End If

        'lb_project.Text = "Project : " & ModuleWorkOrder.PRO_CODE.Trim() & " | Line : " & Packing_Variable.LINE_NO.Trim()
        txt_wo_size.Text = ModuleWorkOrder.ORDER_QTY

    End Sub

    Private Function InsertNewDataAssyOutput(ByVal MODEL_NO As String, ByVal WORK_ORDER As String, ByVal WORK_ORDER_REF As String) As Boolean


    End Function



    Private Function CheckDataAssyOutputByOrder(ByVal PRO_CODE As String, ByVal WORK_ORDER As String, ByVal WORK_ORDER_REF As String) As Boolean
        Return False
    End Function

    Private Function GetDataAssyOutput(ByVal PRO_CODE As String, ByVal WORK_ORDER As String, ByVal WORK_ORDER_REF As String) As Boolean
        Return False
    End Function

    Private Sub CalculateQTYOutput(out)

        txt_wo_remain.Text = ModuleWorkOrder.ORDER_QTY - out
        txt_wo_qty.Text = out

        If txt_wo_remain.Text = "0" Then
            txt_serial_no.Text = ""
            txt_packet.Text = ""
            txt_len.Text = ""
            txt_serial_no.BackColor = Color.White
            txt_packet.BackColor = Color.White
            txt_len.BackColor = Color.White
            txt_shop_order.Enabled = True
            txt_shop_order.Focus()
            txt_len.Enabled = False
            txt_packet.Enabled = False
            txt_serial_no.Enabled = False
            Call DG_shopfloor_Detail()

            txt_prefix_spec.Text = ""

            Dim Alert_Test As String = "Work Order นี้ QTY เต็มแล้ว!"
            Dim f As New Universal_Noti("W", Alert_Test)
            f.ShowDialog()

        Else
            txt_serial_no.Text = ""
            txt_packet.Text = ""
            txt_len.Text = ""
            txt_serial_no.BackColor = Color.White
            txt_packet.BackColor = Color.White
            txt_len.BackColor = Color.White
            txt_len.Enabled = False
            txt_packet.Enabled = False
            txt_serial_no.Enabled = False

            If txt_seq_serial.Text = "1" Then
                txt_serial_no.Enabled = True
                txt_serial_no.Focus()
                txt_serial_no.BackColor = Color.LightBlue
                txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_SERIAL
            End If

            If txt_seq_packet.Text = "1" Then
                txt_packet.Enabled = True
                txt_packet.Focus()
                txt_packet.BackColor = Color.LightBlue
                txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_PACKET
            End If

            If txt_seq_lens.Text = "1" Then
                txt_len.Enabled = True
                txt_len.Focus()
                txt_len.BackColor = Color.LightBlue
                txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_LEN
            End If

            Call DG_shopfloor_Detail()

        End If

    End Sub

    Private Function GetDataModelConfig(ByVal MODEL_NO As String) As Boolean

        Return False
    End Function


    Private Function GetDataWorkOrder(ByVal so As String) As Boolean

        Return False
    End Function

    Private Function GetDataWoStatus(ByVal so As String) As Boolean

        Return False
    End Function


    Dim process_seq As Integer = 1
    Private Sub txt_serial_no_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_serial_no.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)

                If Integer.Parse(ModuleModelDetail.SERIAL_LENGTH) = txt_serial_no.Text.Trim().Length Then

                    Dim serial As String = txt_serial_no.Text

                    Dim serial_prefix As String = ""

                    If txt_serial_no.Text = "" Then
                        txt_serial_no.Clear()
                        Exit Sub
                    End If

                    If Not String.IsNullOrEmpty(serial) AndAlso serial.Length > ModuleModelDetail.PREFIX_START_SERIAL Then
                        serial_prefix = Mid(serial, ModuleModelDetail.PREFIX_START_SERIAL, ModuleModelDetail.PREFIX_END_SERIAL)
                    End If


                    If serial.Length <> ModuleModelDetail.SERIAL_LENGTH Then
                        txt_serial_no.Clear()
                        Dim Alert_Test As String = "Serial ไม่ถูกต้องกรุณาตรวจสอบข้อมูล!"
                        Dim f As New Universal_Noti("W", Alert_Test)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    If cb_prefix_serial.Checked = True Then
                        If serial_prefix <> ModuleModelDetail.PREFIX_SPEC_SERIAL Then
                            txt_serial_no.Clear()
                            Dim Alert_Test As String = "Prefix Serial ไม่ตรงกับที่กำหนดไว้กรุณาตรวจสอบข้อมูล!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            Exit Sub
                        End If
                    End If

                    If CheckDupplicateSerial(serial, "SERIAL_NO") Then
                        Frm_Alert_Dupplicate_Serial.Show()
                        Frm_Alert_Dupplicate_Serial.txt_serial_type.Text = "Product"
                        Frm_Alert_Dupplicate_Serial.txt_serial_dupp.Text = serial
                        txt_serial_no.Clear()
                        Exit Sub
                    End If

                    'txt_serial_no.BackColor = Color.LightGreen
                    'process_seq = 2
                    'Call CheckNextInputSerial(process_seq)

                    txt_serial_no.BackColor = Color.LightGreen
                    process_seq = process_seq + 1
                    If process_seq = 4 Then
                        If FinishProcess() Then
                            Noti_Finish.ShowDialog()
                            GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF)
                            process_seq = 1
                            Call GetOutputByHrs()
                        Else
                            Dim Alert_Test As String = "บันทึกข้อมูลล้มเหลว!"
                            Dim f As New Universal_Noti("E", Alert_Test)
                            f.ShowDialog()
                        End If
                    Else
                        Call CheckNextInputSerial(process_seq)
                    End If

                Else
                    txt_serial_no.Clear()
                    Dim Alert_Test As String = "รูปแบบของ Serial ไม่ถูกต้อง!"
                    Dim f As New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                    Exit Sub
                End If

        End Select



    End Sub

    Private Function CheckDupplicateSerial(ByVal serial As String, ByVal colomn As String) As Boolean
        Return False
    End Function

    Private Sub CheckNextInputSerial(ByVal process_seq As Integer)
        If ModuleModelDetail.SEQ_PACKET = process_seq Then

            txt_serial_no.Enabled = False
            txt_len.Enabled = False

            txt_packet.Enabled = True
            txt_packet.Focus()
            txt_packet.BackColor = Color.LightBlue
            txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_PACKET

        ElseIf ModuleModelDetail.SEQ_LEN = process_seq Then

            txt_serial_no.Enabled = False
            txt_packet.Enabled = False

            txt_len.Enabled = True
            txt_len.Focus()
            txt_len.BackColor = Color.LightBlue
            txt_prefix_spec.Text = ModuleModelDetail.PREFIX_SPEC_LEN

        ElseIf ModuleModelDetail.SEQ_SERIAL = process_seq Then

            txt_len.Enabled = False
            txt_packet.Enabled = False

            txt_serial_no.Enabled = True
            txt_serial_no.Focus()
            txt_serial_no.BackColor = Color.LightBlue
            txt_prefix_spec.Text = ModuleModelDetail.SEQ_SERIAL

        End If
    End Sub

    Private Sub txt_len_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_len.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)

                If Integer.Parse(ModuleModelDetail.SERIAL_LENGTH_LEN) = txt_len.Text.Trim().Length Then

                    Dim serial As String = txt_len.Text
                    Dim serial_prefix As String = ""

                    If txt_len.Text = "" Then
                        txt_len.Clear()
                        Exit Sub
                    End If

                    If Not String.IsNullOrEmpty(serial) AndAlso serial.Length > ModuleModelDetail.PREFIX_START_LEN Then
                        serial_prefix = Mid(serial, ModuleModelDetail.PREFIX_START_LEN, ModuleModelDetail.PREFIX_END_LEN)
                    End If

                    If serial.Length <> ModuleModelDetail.SERIAL_LENGTH_LEN Then
                        txt_len.Clear()
                        Dim Alert_Test As String = "Serial ไม่ถูกต้องกรุณาตรวจสอบข้อมูล!"
                        Dim f As New Universal_Noti("W", Alert_Test)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    If cb_prefix_lens.Checked = True Then
                        If serial_prefix <> ModuleModelDetail.PREFIX_SPEC_LEN Then
                            txt_len.Clear()
                            Dim Alert_Test As String = "Prefix Serial ไม่ตรงกับที่กำหนดไว้กรุณาตรวจสอบข้อมูล!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            Exit Sub
                        End If
                    End If

                    If CheckDupplicateSerial(serial, "LEN_NO") Then
                        Frm_Alert_Dupplicate_Serial.Show()
                        Frm_Alert_Dupplicate_Serial.txt_serial_dupp.Text = serial
                        Frm_Alert_Dupplicate_Serial.txt_serial_type.Text = "Lens"
                        txt_len.Clear()
                        Exit Sub
                    End If

                    txt_len.BackColor = Color.LightGreen
                    process_seq = process_seq + 1
                    If process_seq = 4 Then
                        If FinishProcess() Then
                            Noti_Finish.ShowDialog()
                            GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF)
                            process_seq = 1
                            Call GetOutputByHrs()
                        Else
                            Dim Alert_Test As String = "บันทึกข้อมูลล้มเหลว!"
                            Dim f As New Universal_Noti("E", Alert_Test)
                            f.ShowDialog()
                        End If
                    Else
                        Call CheckNextInputSerial(process_seq)
                    End If
                Else
                    txt_len.Clear()
                    Dim Alert_Test As String = "รูปแบบของ Serial Lens ไม่ถูกต้อง!"
                    Dim f As New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                    Exit Sub
                End If

        End Select

    End Sub

    Private Sub txt_packet_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_packet.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)

                If Integer.Parse(ModuleModelDetail.SERIAL_LENGTH_PACKET) = txt_packet.Text.Trim().Length Then

                    Dim serial As String = txt_packet.Text
                    Dim serial_prefix As String = ""

                    If txt_packet.Text = "" Then
                        txt_packet.Clear()
                        Exit Sub
                    End If

                    If Not String.IsNullOrEmpty(serial) AndAlso serial.Length > ModuleModelDetail.PREFIX_START_PACKET Then
                        serial_prefix = Mid(serial, ModuleModelDetail.PREFIX_START_PACKET, ModuleModelDetail.PREFIX_END_PACKET)
                    End If

                    If serial.Length <> ModuleModelDetail.SERIAL_LENGTH_PACKET Then
                        txt_packet.Clear()
                        Dim Alert_Test As String = "Serial ไม่ถูกต้องกรุณาตรวจสอบข้อมูล!"
                        Dim f As New Universal_Noti("W", Alert_Test)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    If cb_prefix_packet.Checked = True Then
                        If serial_prefix <> ModuleModelDetail.PREFIX_SPEC_PACKET Then
                            txt_packet.Clear()
                            Dim Alert_Test As String = "Prefix Serial ไม่ตรงกับที่กำหนดไว้กรุณาตรวจสอบข้อมูล!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            Exit Sub
                        End If
                    End If

                    If CheckDupplicateSerial(serial, "PKG_NO") Then
                        Frm_Alert_Dupplicate_Serial.Show()
                        Frm_Alert_Dupplicate_Serial.txt_serial_dupp.Text = serial
                        Frm_Alert_Dupplicate_Serial.txt_serial_type.Text = "Packet"
                        txt_packet.Clear()
                        Exit Sub
                    End If

                    txt_packet.BackColor = Color.LightGreen
                    process_seq = process_seq + 1
                    If process_seq = 4 Then
                        If FinishProcess() Then
                            Noti_Finish.ShowDialog()
                            GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF)
                            process_seq = 1
                            Call GetOutputByHrs()
                        Else
                            Dim Alert_Test As String = "บันทึกข้อมูลล้มเหลว กรุณาตรวจสอบ Serial!"
                            Dim f As New Universal_Noti("E", Alert_Test)
                            f.ShowDialog()
                        End If

                    Else
                        Call CheckNextInputSerial(process_seq)
                    End If
                Else
                    txt_packet.Clear()
                    Dim Alert_Test As String = "รูปแบบของ Serial PKG ไม่ถูกต้อง!"
                    Dim f As New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                    Exit Sub
                End If

        End Select




    End Sub

    Private Function FinishProcess() As Boolean

        Return False
    End Function

    Private Function CheckBeforInsertData(ByVal sr As String, ByVal pkg As String, ByVal ln As String) As Boolean

        Return False

    End Function

    Private Sub DG_shopfloor_Header()


    End Sub

    Private Function CountDataRow() As Integer
        Return 0
    End Function

    Private Sub DG_shopfloor_Detail()



        If dg_shopfloor.Rows.Count > 0 Then
            dg_shopfloor.ClearSelection()
        End If

    End Sub

    Private Sub btn_ifs_Click(sender As Object, e As EventArgs) Handles btn_ifs.Click
        ModuleModelDetail.Clear()
        ModuleWorkOrder.Clear()
        ModuleWoStatus.Clear()

        txt_shop_order.Text = ""
        txt_model_no.Text = ""
        txt_wo_qty.Text = "0"
        txt_wo_size.Text = "0"
        txt_wo_remain.Text = "0"
        txt_spec_no.Text = ""
        txt_model_des.Text = ""
        txt_prefix_spec.Text = ""
        txt_serial_no.Text = ""
        txt_packet.Text = ""
        txt_len.Text = ""

        txt_serial_no.BackColor = Color.White
        txt_packet.BackColor = Color.White
        txt_len.BackColor = Color.White
        txt_shop_order.Enabled = True
        txt_shop_order.Focus()
        txt_len.Enabled = False
        txt_packet.Enabled = False
        txt_serial_no.Enabled = False
        Call DG_shopfloor_Header()
        dg_shopfloor.Rows.Clear()

    End Sub

    Private Sub btn_clear_serial_Click(sender As Object, e As EventArgs) Handles btn_clear_serial.Click
        Call GetDataAssyOutput(ModuleWorkOrder.PRO_CODE, ModuleWorkOrder.WORK_ORDER, ModuleWorkOrder.WORK_ORDER_REF)
        process_seq = 1
    End Sub

    Private Sub DateOutput_ValueChanged(sender As Object, e As EventArgs) Handles DateOutput.ValueChanged
        If cb_filter_output.Checked = True Then
            Call GetOutputByHrs()
        End If
    End Sub

    Private Sub txt_hrs_start_ValueChanged(sender As Object, e As EventArgs) Handles txt_hrs_start.ValueChanged
        If cb_filter_output.Checked = True Then
            txt_hrs_end.Minimum = txt_hrs_start.Value
            Call GetOutputByHrs()
        End If
    End Sub

    Private Sub txt_hrs_end_ValueChanged(sender As Object, e As EventArgs) Handles txt_hrs_end.ValueChanged
        If cb_filter_output.Checked = True Then
            txt_hrs_start.Maximum = txt_hrs_end.Value
            Call GetOutputByHrs()
        End If
    End Sub

    Private Sub GetOutputByHrs()

        Dim P_Date As String = ""
        Dim P_HrsS As String = 0
        Dim P_HrsN As String = 0

        If cb_filter_output.Checked = True Then
            P_Date = DateOutput.Value.ToString("yyyy-MM-dd")
            P_HrsS = txt_hrs_start.Value
            P_HrsN = txt_hrs_end.Value
        Else
            Dim DateNow As DateTime = DateTime.Now
            P_Date = DateNow.ToString("yyyy-MM-dd")
            P_HrsS = DateNow.ToString("HH")
            P_HrsN = DateNow.ToString("HH")
        End If

        Try
            txt_output_qty.Text = If(IsDBNull(Packing_Method.GetOutputByHrs(P_Date, P_HrsS, P_HrsN)), 0, Packing_Method.GetOutputByHrs(P_Date, P_HrsS, P_HrsN))
        Catch ex As Exception
            MessageBox.Show("ล้มเหลว: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub cb_filter_output_CheckedChanged(sender As Object, e As EventArgs) Handles cb_filter_output.CheckedChanged

        Dim DateNow As DateTime = DateTime.Now

        txt_hrs_start.Maximum = 24
        txt_hrs_start.Minimum = 0

        txt_hrs_end.Maximum = 24
        txt_hrs_end.Minimum = 0

        If cb_filter_output.Checked = True Then
            DateOutput.Enabled = True
            txt_hrs_start.Enabled = True
            txt_hrs_end.Enabled = True
        Else
            DateOutput.Enabled = False
            txt_hrs_start.Enabled = False
            txt_hrs_end.Enabled = False
        End If

        ' ใส่ค่าให้ DateTimePicker
        DateOutput.Value = DateNow

        ' ใส่ชั่วโมงปัจจุบันให้ TextBox (2 หลัก)
        txt_hrs_start.Value = DateNow.ToString("HH")
        txt_hrs_end.Value = DateNow.ToString("HH")

        Call GetOutputByHrs()
    End Sub
End Class