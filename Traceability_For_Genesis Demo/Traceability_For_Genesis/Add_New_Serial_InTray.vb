
Imports System.Data.OleDb

Public Class Add_New_Serial_InTray

    Private TrayNo As String = ""
    Private PalletNo As String = ""

    Public Sub New(Tray, pln)
        InitializeComponent()
        TrayNo = Tray
        PalletNo = pln
    End Sub

    Private Sub Add_New_Serial_InTray_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txt_tray_no.Text = TrayNo
        txt_work_order.Focus()
        Call ClearInput()
    End Sub

    Private Sub ClearInput()
        txt_work_order.Text = ""
        txt_pallet.Text = ""
        txt_serial_no.Text = ""
    End Sub

    'Private Sub txt_serial_no_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_serial_no.KeyPress

    '    Select Case e.KeyChar
    '        Case ChrW(13)
    '            If txt_serial_no.Text <> "" Then

    '                Dim sr As String = txt_serial_no.Text
    '                Packing_Variable.SERIAL_NO = sr
    '                Dim wo As String = txt_work_order.Text.ToUpper()

    '                Try

    '                    If Packing_Method.CheckSerialGenesisProcessCheck() Then
    '                        Dim Alert_Test As String = "ไม่พบ Serial No ในระบบ!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Not Packing_Method.CheckMatchWorkOrder(wo, sr) Then
    '                        Dim Alert_Test As String = "Work Order ไม่ตรงกับ Work Order ที่ระบุ!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.CheckDuplicateSerialHist() Then
    '                        Dim Alert_Test As String = "Serial No นี้ถูกใช้ไปแล้ว!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.Check_Process_Test_adj(sr) Then
    '                        Dim Alert_Test As String = "Serial : " & sr & " ยังไม่ผ่าน Optical adj (Lens Tester)!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    Dim CheckPKGTest As String = Packing_Method.Check_PKG_Test_adj(sr)
    '                    If CheckPKGTest <> "" Then
    '                        Dim f As New Universal_Noti("W", CheckPKGTest)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.Check_Alarm_Process() Then
    '                        Frm_Alert_Alarm_Process.Show()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.Check_Input_Fail(sr) Then
    '                        Dim Alert_Test As String = "Serial : " & sr & " ยังไม่ผ่าน Product Test!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.Check_Product_Test_Change_Serial(sr) Then
    '                        Dim Alert_Test As String = "ยังไม่ได้ยืนยันการเปลี่ยนแผ่นที่ Product Test!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    If Packing_Method.CheckUnitINWorkOrder() Then

    '                        Dim Alert_Test As String = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
    '                        Dim f As New Universal_Noti("I", Alert_Test)
    '                        f.ShowDialog()
    '                        Exit Sub
    '                    End If

    '                    Dim ty As String = txt_tray_no.Text
    '                    Packing_Variable.Tray = ty

    '                    If Packing_Method.InsertNewSerialPacking() Then
    '                        Dim Alert_Test As String = "Serial No นี้ถูกใช้ไปแล้ว!"
    '                        Dim f As New Universal_Noti("W", Alert_Test)
    '                        f.ShowDialog()
    '                        txt_serial_no.Clear()
    '                        Exit Sub
    '                    End If

    '                    Call UpdateQTYPacking()
    '                    txt_serial_no.Text = ""

    '                    Noti_Finish.ShowDialog()

    '                Catch ex As Exception
    '                    MessageBox.Show("โหลดข้อมูล Serial ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '                    txt_serial_no.Clear()
    '                End Try
    '            End If
    '    End Select

    'End Sub

    Private Sub UpdateQTYPacking()

        Dim Alert_Test As String = ""
        Dim f As Universal_Noti

        If Packing_Method.CheckUnitINWorkOrder() Then

            txt_work_order.Focus()
            txt_work_order.Enabled = False
            txt_pallet.Enabled = False
            txt_serial_no.Enabled = False

            Alert_Test = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
            f = New Universal_Noti("I", Alert_Test)
            f.ShowDialog()
            Exit Sub
        End If

        If Packing_Method.CheckUnitINPallet() Then
            Dim wo As String = txt_work_order.Text.ToUpper()
            If Packing_Method.GetDataPacking(wo) Then

                txt_pallet.Text = ""

                If Not Packing_Method.InsertPalletCloseInockProdKBMatIssue(Packing_Variable.WORK_ORDER, Packing_Variable.WORK_ORDER_REF, Packing_Variable.PALLET_REF) Then
                    Alert_Test = "บันทึก OCK ไม่สำเร็จ!"
                    f = New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                End If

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
        End If

    End Sub


    Private Sub txt_work_order_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_work_order.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)
                If txt_work_order.Text <> "" Then
                    Dim wo As String = txt_work_order.Text.ToUpper()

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

                                txt_pallet.Text = PalletNo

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

        txt_work_order.Enabled = False
        txt_pallet.Enabled = True
        txt_pallet.Focus()

    End Sub

    Private Sub txt_pallet_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_pallet.KeyPress

        Select Case e.KeyChar
            Case ChrW(13)
                If txt_pallet.Text <> "" And txt_pallet.TextLength = 9 Then

                    Dim pl As String = txt_pallet.Text
                    Dim mo As String = txt_model_no.Text
                    Packing_Variable.PALLET_REF = txt_pallet.Text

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

                        If pls = "CLOSE" Then
                            Dim Alert_Test As String = "Pallet " & Packing_Variable.PALLET_REF & " ถูกปิดไปแล้ว!"
                            Dim f As New Universal_Noti("I", Alert_Test)
                            f.ShowDialog()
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
                        Else
                            Exit Sub
                        End If

                        txt_serial_no.Enabled = True
                        txt_pallet.Enabled = False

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

    Private Sub btn_insert_serial_Click(sender As Object, e As EventArgs) Handles btn_insert_serial.Click

        Dim result As DialogResult = MessageBox.Show("คุณต้องการบันทึกนี้หรือไม่ ? ", "ยืนยันการบันทึก", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result <> DialogResult.Yes Then
            Exit Sub
        End If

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

                If Packing_Method.CheckUnitINWorkOrder() Then

                    Dim Alert_Test As String = "Work Order " & Packing_Variable.WORK_ORDER & " เต็มแล้ว กรุณาเปลี่ยน Work Order!"
                    Dim f As New Universal_Noti("I", Alert_Test)
                    f.ShowDialog()
                    Exit Sub
                End If

                Dim ty As String = txt_tray_no.Text
                Packing_Variable.Tray = ty

                If Packing_Method.InsertNewSerialPacking() Then
                    Dim Alert_Test As String = "Serial No นี้ถูกใช้ไปแล้ว!"
                    Dim f As New Universal_Noti("W", Alert_Test)
                    f.ShowDialog()
                    txt_serial_no.Clear()
                    Exit Sub
                End If

                Call UpdateQTYPacking()
                txt_serial_no.Text = ""

                Call Print_Add_New_Serial()

                Noti_Finish.ShowDialog()

            Catch ex As Exception
                MessageBox.Show("โหลดข้อมูล Serial ล้มเหลว!", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txt_serial_no.Clear()
            End Try
        End If
    End Sub

    Private Sub txt_serial_no_TextChanged(sender As Object, e As EventArgs) Handles txt_serial_no.TextChanged
        If txt_serial_no.Text.Trim() <> "" Then
            btn_insert_serial.Enabled = True
        End If
    End Sub

    Private Sub Print_Add_New_Serial()

        Dim Alert_Test As String = ""
        Dim f As Universal_Noti

        Dim qty_tray As Integer = Packing_Method.GetTotalTray()

        If qty_tray = Packing_Variable.TRAY_SIZE Then
            If Not Packing_Method.StartPrintLabel(Packing_Variable.Tray, Packing_Variable.WORK_ORDER, Packing_Variable.WORK_ORDER_REF, Packing_Variable.PALLET_REF, Packing_Variable.LINE_NO) Then
                Alert_Test = "ปริ้นไม่สำเร็จ!"
                f = New Universal_Noti("E", Alert_Test)
                f.ShowDialog()
            End If
        End If

    End Sub


End Class