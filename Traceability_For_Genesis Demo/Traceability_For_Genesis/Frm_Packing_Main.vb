Imports System.Data.OleDb

Public Class Frm_Packing_Main
    Private Sub Frm_Packing_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Packing_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lb_project.Text = "Project : " & Packing_Variable.PRO_CODE & " | Line : " & Packing_Variable.LINE_NO

        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text
        ModuleFunction.currentForm = New Frm_Packing_Main()
        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        ' ตั้งค่า qty เป็น 0
        txt_output_qty.Text = 0

        ' เอาวันปัจจุบัน
        Dim DateNow As DateTime = DateTime.Now

        ' ใส่ค่าให้ DateTimePicker
        DateOutput.Value = DateNow

        ' ใส่ชั่วโมงปัจจุบันให้ TextBox (2 หลัก)
        txt_hrs_start.Value = DateNow.ToString("HH")
        txt_hrs_end.Value = DateNow.ToString("HH")

        If cb_filter_output.Checked = False Then
            Call GetOutputByHrs()
        End If

        Packing_Variable.Clear()
        Call InitializeTimer()
        Call InitializeStatusStrip()
        Call SetDataUser()
        Call SetInputBtnLoadPage()


        Timer1.Interval = 100
        Timer1.Start()

    End Sub

    Private Sub SetInputBtnLoadPage()
        btn_close_box.Enabled = False
        txt_change_wo.Enabled = False
        txt_change_pl.Enabled = False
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

    Private Sub txt_work_order_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_work_order.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)
                If txt_work_order.Text <> "" Then
                    Dim wo As String = txt_work_order.Text.ToUpper()

                    txt_change_wo.Enabled = True

                    Try

                        If Packing_Method.GetDataPacking(wo) Then
                            Call SetValueInputPacking()
                            If Packing_Variable.WORK_ORDER_REF <> "" Then
                                If Packing_Method.CheckUnitINWorkOrder() Then
                                    txt_work_order.Focus()
                                    txt_work_order.Enabled = False
                                    txt_pallet.Enabled = False
                                    txt_model_no.Enabled = False
                                    txt_serial_no.Enabled = False

                                    Dim Alert_Test As String = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
                                    Dim f As New Universal_Noti("S", Alert_Test)
                                    f.ShowDialog()
                                    txt_work_order.Clear()
                                    Exit Sub
                                End If
                            End If
                        Else
                            Exit Sub
                        End If

                    Catch ex As Exception
                        MessageBox.Show("โหลดข้อมูล WorkOrder ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txt_work_order.Clear()
                    End Try
                End If
        End Select
    End Sub

    Private Sub SetValueInputPacking()

        If Not String.IsNullOrEmpty(Packing_Variable.MODEL_NO) Then
            txt_model_no.Text = Packing_Variable.MODEL_NO
        End If

        'If Not String.IsNullOrEmpty(Packing_Variable.PRO_CODE) Then
        'lb_project.Text = "Project : " & Packing_Variable.PRO_CODE & " | Line : " & Packing_Variable.LINE_NO
        'End If

        txt_work_order.Enabled = False
        txt_pallet.Enabled = True
        txt_pallet.Focus()

    End Sub

    Private Sub txt_pallet_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_pallet.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)
                Dim pl As String = txt_pallet.Text.Trim()
                If pl <> "" And pl.Length = 9 Then
                    Dim mo As String = txt_model_no.Text.Trim()
                    Packing_Variable.PALLET_REF = txt_pallet.Text.Trim()
                    txt_change_pl.Enabled = True
                    btn_close_box.Enabled = True

                    If Not Packing_Method.CheckPalletLineMatch(pl, Packing_Variable.LINE_NO) Then
                        Dim Alert_Test As String = "Pallet " & pl & " ไม่ได้ถูกผลิตในรายผลิตปัจจุบัน"
                        Dim f As New Universal_Noti("W", Alert_Test)
                        f.ShowDialog()
                        txt_pallet.Clear()
                        txt_pallet.Focus()
                        Exit Sub
                    End If

                    Try

                        Dim pls As String = Packing_Method.CheckPalletStatus()

                        btn_close_box.Enabled = True
                        If pls = "CLOSE" Then
                            Dim Alert_Test As String = "Pallet " & Packing_Variable.PALLET_REF & " ถูกปิดไปแล้ว!"
                            Dim f As New Universal_Noti("I", Alert_Test)
                            f.ShowDialog()
                            btn_close_box.Enabled = False
                            txt_pallet.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.CheckRecordINFinal(pl) Then

                            If Packing_Method.CheckMatchModel(pl, mo) Then
                                Dim Alert_Test As String = "Model ไม่ตรงกัน!"
                                Dim f As New Universal_Noti("W", Alert_Test)
                                f.ShowDialog()
                                txt_pallet.Clear()
                                Exit Sub
                            End If

                            Call SetQTY()
                            Call CalculateQTYPacking()
                        Else
                            Exit Sub
                        End If

                        txt_serial_no.Enabled = True
                        txt_pallet.Enabled = False

                        Call DG_shopfloor_Detail()

                    Catch ex As Exception
                        MessageBox.Show("โหลดข้อมูล Pallet ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txt_pallet.Clear()
                    End Try

                Else
                    Dim Alert_Test As String = "เลข Pallet ไม่ถูกต้องกรุณาตรวจสอบ!"
                    Dim f As New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                End If
        End Select
    End Sub

    Private Sub SetQTY()

        txt_wo_qty.Text = Packing_Variable.Order

        If Packing_Method.CheckRecordGenesisControlBox() Then
            txt_tray_no.Text = Packing_Variable.Tray
            txt_qty_unit.Text = Packing_Variable.Unit
            txt_pallet_unit.Text = Packing_Variable.Pallet_Count
        Else

        End If

        If CInt(Packing_Variable.ORDER_QTY) <> 0 Then
            txt_wo_size.Text = Packing_Variable.ORDER_QTY
        End If

        If CInt(Packing_Variable.TRAY_SIZE) <> 0 Then
            txt_unit_size.Text = Packing_Variable.TRAY_SIZE
        End If

        If CInt(Packing_Variable.TRAY_BOX) <> 0 Then
            txt_tray_qty.Text = Packing_Variable.TRAY_BOX
        End If

        If CInt(Packing_Variable.PALLET_SIZE) <> 0 Then
            txt_pallet_size.Text = Packing_Variable.PALLET_SIZE
        End If

    End Sub

    Private Sub txt_serial_no_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_serial_no.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)
                If txt_serial_no.Text <> "" Then

                    Dim sr As String = txt_serial_no.Text
                    Packing_Variable.SERIAL_NO = sr
                    Dim wo As String = txt_work_order.Text.ToUpper().Trim()

                    Try

                        If Packing_Method.CheckSerialGenesisProcessCheck() Then
                            Dim Alert_Test As String = "ไม่พบ Serial No ในระบบ!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Not Packing_Method.CheckMatchWorkOrder(wo, sr) Then
                            Dim Alert_Test As String = "Work Order ไม่ตรงกับ Work Order ที่ระบุ!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.CheckDuplicateSerialHist() Then
                            Dim Alert_Test As String = "Serial No นี้ถูกใช้ไปแล้ว!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.Check_Process_Test_adj(sr) Then
                            Dim Alert_Test As String = "Serial : " & sr & " ยังไม่ผ่าน Optical adj (Lens Tester)!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        Dim CheckPKGTest As String = Packing_Method.Check_PKG_Test_adj(sr)
                        If CheckPKGTest <> "" Then
                            Dim f As New Universal_Noti("W", CheckPKGTest)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.Check_Alarm_Process() Then
                            Frm_Alert_Alarm_Process.Show()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.Check_Input_Fail(sr) Then
                            Dim Alert_Test As String = "Serial : " & sr & " ยังไม่ผ่าน Product Test!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.Check_Product_Test_Change_Serial(sr) Then
                            Dim Alert_Test As String = "ยังไม่ได้ยืนยันการเปลี่ยนแผ่นที่ Product Test!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        'เพิ่มใหม่

                        btn_close_box.Enabled = True
                        Dim pls As String = Packing_Method.CheckPalletStatus()

                        btn_close_box.Enabled = True
                        If pls = "CLOSE" Then
                            Dim Alert_Test As String = "Pallet " & Packing_Variable.PALLET_REF & " ถูกปิดไปแล้ว!"
                            Dim f As New Universal_Noti("I", Alert_Test)
                            f.ShowDialog()
                            btn_close_box.Enabled = False
                            txt_pallet.Clear()
                            Exit Sub
                        End If

                        If Packing_Method.CheckUnitINWorkOrder() Then

                            txt_work_order.Focus()
                            txt_work_order.Enabled = False
                            txt_pallet.Enabled = False
                            txt_model_no.Enabled = False
                            txt_serial_no.Enabled = False

                            Dim Alert_Test As String = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
                            Dim f As New Universal_Noti("I", Alert_Test)
                            f.ShowDialog()
                            Exit Sub
                        End If

                        If Packing_Method.InsertNewSerialPacking() Then
                            Dim Alert_Test As String = "Serial No นี้ถูกใช้ไปแล้ว!"
                            Dim f As New Universal_Noti("W", Alert_Test)
                            f.ShowDialog()
                            txt_serial_no.Clear()
                            Exit Sub
                        End If

                        Noti_Finish.ShowDialog()

                        Call UpdateQTYPacking()
                        txt_serial_no.Text = ""

                        Call DG_shopfloor_Detail()

                        Call GetOutputByHrs()

                    Catch ex As Exception
                        MessageBox.Show("โหลดข้อมูล Serial ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        txt_serial_no.Clear()
                    End Try
                End If
        End Select

    End Sub

    Private Sub UpdateQTYPacking()

        Dim Alert_Test As String = ""
        Dim f As  Universal_Noti

        If Packing_Method.CheckUnitINWorkOrder() Then

            txt_work_order.Focus()
            txt_work_order.Enabled = False
            txt_pallet.Enabled = False
            txt_model_no.Enabled = False
            txt_serial_no.Enabled = False

            If Not Packing_Method.StartPrintLabel(Packing_Variable.Tray, Packing_Variable.WORK_ORDER, Packing_Variable.WORK_ORDER_REF, Packing_Variable.PALLET_REF, Packing_Variable.LINE_NO) Then
                Alert_Test = "ปริ้นไม่สำเร็จ!"
                f = New Universal_Noti("E", Alert_Test)
                f.ShowDialog()
            End If

            Alert_Test = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
            f = New Universal_Noti("I", Alert_Test)
            f.ShowDialog()
            Exit Sub
        End If

        If Packing_Method.CheckUnitINPallet() Then
            Dim wo As String = txt_work_order.Text.ToUpper()
            If Packing_Method.GetDataPacking(wo) Then
                Call SetValueInputPacking()
                txt_pallet.Text = ""

                txt_wo_qty.Text = "0"
                txt_wo_size.Text = "0"
                txt_wo_remain.Text = "0"
                txt_qty_unit.Text = "0"
                txt_unit_size.Text = "0"
                txt_unit_remain.Text = "0"
                txt_tray_no.Text = "0"
                txt_tray_qty.Text = "0"
                txt_tray_remain.Text = "0"

                txt_pallet_remain.Text = "0"
                txt_pallet_unit.Text = "0"
                txt_pallet_size.Text = "0"

                'If Not Packing_Method.InsertPalletCloseInockProdKBMatIssue(Packing_Variable.WORK_ORDER, Packing_Variable.WORK_ORDER_REF, Packing_Variable.PALLET_REF) Then
                '    Alert_Test = "บันทึก OCK ไม่สำเร็จ!"
                '    f = New Universal_Noti("W", Alert_Test)
                '    f.ShowDialog()
                'End If

                If Not Packing_Method.StartPrintLabel(Packing_Variable.Tray, Packing_Variable.WORK_ORDER, Packing_Variable.WORK_ORDER_REF, Packing_Variable.PALLET_REF, Packing_Variable.LINE_NO) Then
                    Alert_Test = "ปริ้นไม่สำเร็จ!"
                    f = New Universal_Noti("E", Alert_Test)
                    f.ShowDialog()
                End If

                Alert_Test = "Pallet " & Packing_Variable.PALLET_REF & " เต็มแล้ว!"
                f = New Universal_Noti("I", Alert_Test)
                f.ShowDialog()
            Else
                Exit Sub
            End If
        Else
            Call Packing_Method.GetUpdateQTYPacking()
            txt_wo_qty.Text = Packing_Variable.Order
            txt_qty_unit.Text = Packing_Variable.Unit
            txt_tray_no.Text = Packing_Variable.Tray

            txt_pallet_unit.Text = Packing_Variable.Pallet_Count
        End If

        Call CalculateQTYPacking()

    End Sub

    Private Sub CalculateQTYPacking()

        txt_pallet_remain.Text = CInt(txt_pallet_size.Text) - CInt(txt_pallet_unit.Text)

        txt_wo_remain.Text = CInt(txt_wo_size.Text) - CInt(txt_wo_qty.Text)
        txt_unit_remain.Text = CInt(txt_unit_size.Text) - CInt(txt_qty_unit.Text)
        txt_tray_remain.Text = CInt(txt_tray_qty.Text) - CInt(txt_tray_no.Text)

    End Sub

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

    Private Sub btn_close_box_Click(sender As Object, e As EventArgs) Handles btn_close_box.Click



    End Sub

    Private Sub ClaerInputClosePallet()

        txt_wo_qty.Text = "0"
        txt_wo_size.Text = "0"
        txt_wo_remain.Text = "0"
        txt_qty_unit.Text = "0"
        txt_unit_size.Text = "0"
        txt_unit_remain.Text = "0"
        txt_tray_no.Text = "0"
        txt_tray_qty.Text = "0"
        txt_tray_remain.Text = "0"

        txt_pallet_remain.Text = "0"
        txt_pallet_unit.Text = "0"
        txt_pallet_size.Text = "0"

        txt_pallet.Enabled = True
        txt_serial_no.Enabled = False
        txt_serial_no.Text = ""
        txt_pallet.Text = ""
        txt_pallet.Focus()

    End Sub

    Private Sub txt_change_pl_Click(sender As Object, e As EventArgs) Handles txt_change_pl.Click
        If txt_work_order.Text <> "" Then
            Dim wo As String = txt_work_order.Text.ToUpper()

            Try

                If Packing_Method.GetDataPacking(wo) Then
                    Call SetValueInputPacking()
                    txt_change_pl.Enabled = False
                    btn_close_box.Enabled = False
                    Call ClaerInputClosePallet()
                    txt_pallet.Text = ""
                Else
                    Exit Sub
                End If

            Catch ex As Exception
                MessageBox.Show("โหลดข้อมูล WorkOrder ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        Else
            MessageBox.Show("กรุณากรอก Work Order!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub txt_change_wo_Click(sender As Object, e As EventArgs) Handles txt_change_wo.Click
        Packing_Variable.Clear()
        Call SetInputBtnLoadPage()
        Call ClaerInputClosePallet()

        txt_work_order.Text = ""
        txt_work_order.Enabled = True
        txt_work_order.Focus()
        txt_pallet.Text = ""
        txt_pallet.Enabled = False
        txt_model_no.Text = ""

        txt_serial_no.Enabled = False
        txt_serial_no.Text = ""

        txt_change_pl.Enabled = False
        txt_change_wo.Enabled = False
        btn_close_box.Enabled = False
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
            txt_output_qty.Text = If(IsDBNull(Packing_Method.GetOutputByHrsPacking(P_Date, P_HrsS, P_HrsN)), 0, Packing_Method.GetOutputByHrsPacking(P_Date, P_HrsS, P_HrsN))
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