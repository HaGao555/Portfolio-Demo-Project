Imports System.Data.OleDb
Public Class Frm_Boxed_Packing

    Private Sub Frm_Boxed_Packing_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Boxed_Packing_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lb_project.Text = "Project : " & Packing_Variable.PRO_CODE

        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text
        ModuleFunction.currentForm = New Frm_Boxed_Packing()
        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        Call InitializeTimer()
        Call InitializeStatusStrip()
        Call SetDataUser()
        Call ClearInput()

        Call DG_pallet_list_Header()
        Call DG_serial_list_Header()
        Call DG_serial_tray_Header()
        Call DG_serial_pack_Header()

        Timer1.Interval = 100
        Timer1.Start()
    End Sub

    Private Sub ClearInput()
        txt_main_pallet.Text = ""
        txt_main_pallet.Focus()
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

    Private Sub DG_pallet_list_Header()


    End Sub

    Private Sub DG_serial_list_Header()



    End Sub

    Private Sub DG_serial_tray_Header()

    End Sub

    Private Sub DG_serial_pack_Header()


    End Sub

    Private Sub btn_mix_pallet_Click(sender As Object, e As EventArgs) Handles btn_mix_pallet.Click
        Dim pln As String = txt_main_pallet.Text.Trim()
        Dim pls As String = txt_pallet_size.Text.Trim()
        Dim f As New Frm_Mix_Pallet(pln, pls)
        f.ShowDialog()
    End Sub

    Private Sub ChangePalletClearInput()
        txt_main_pallet.Text = ""
        txt_serial.Text = ""
        txt_tray.Text = ""
        txt_pallet_pack.Text = ""

        txt_serial.Enabled = False
        txt_tray.Enabled = False
        txt_pallet_pack.Enabled = False

        dg_pallet_list.Rows.Clear()
        dg_serial_list.Rows.Clear()
        dg_serial_tray.Rows.Clear()
        dg_serial_pack.Rows.Clear()

        txt_pallet_size.Text = 0
        txt_pallet_total.Text = 0

        btn_change_pallet.Enabled = False
        btn_mix_pallet.Enabled = False

        btn_change_tray.Enabled = False

        txt_main_pallet.Enabled = True
        txt_main_pallet.Focus()
    End Sub

    Private Sub btn_change_pallet_Click(sender As Object, e As EventArgs) Handles btn_change_pallet.Click
        Call ChangePalletClearInput()
    End Sub

    Public Sub UpdateInputPalletSizeTotal(ByVal SumMaxSizePallet As Integer, ByVal TotalPallet As Integer)
        txt_pallet_size.Text = SumMaxSizePallet
        txt_pallet_total.Text = TotalPallet
        Call ConditionMixPallet(SumMaxSizePallet, TotalPallet)
    End Sub

    Private Sub ConditionMixPallet(ByVal SumMaxSizePallet As Integer, ByVal TotalPallet As Integer)
        If TotalPallet < SumMaxSizePallet Then
            btn_mix_pallet.Enabled = True
        Else
            btn_mix_pallet.Enabled = False
        End If
    End Sub

    Private Sub btn_set_main_pallet_Click(sender As Object, e As EventArgs) Handles btn_set_main_pallet.Click

        Dim main_pallet As String = txt_main_pallet.Text.Trim()

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Try

            'เช็ค input main pallet
            If main_pallet = "" Then
                Alert_Text = "กรุณาระบุ Main Pallet!"
                f = New Universal_Noti("W", Alert_Text)
                f.ShowDialog()
                txt_main_pallet.Focus()
                Exit Sub
            End If

            'If Not Module_Boxed_Packing.CheckPalletCloseOnPacking(main_pallet) Then
            '    Alert_Text = "Pallet : " & main_pallet & " ยังไม่ถูกปิด!"
            '    f = New Universal_Noti("W", Alert_Text)
            '    f.ShowDialog()
            '    Exit Sub
            'End If

            If Not Module_Boxed_Packing.CheckUseRefPallet(main_pallet) Then
                Alert_Text = "Pallet : " & main_pallet & "ถูกใช้ Mix ไปแล้ว!"
                f = New Universal_Noti("W", Alert_Text)
                f.ShowDialog()
                Exit Sub
            End If

            If Not Module_Boxed_Packing.CheckPalletInProcessPack(main_pallet) Then
                Alert_Text = "ไม่พบ Pallet : " & main_pallet & " กรุณาตรวจสอบ!"
                f = New Universal_Noti("W", Alert_Text)
                f.ShowDialog()
                Exit Sub
            End If

            Dim TotalPallet As Integer = 0
            'รับค่า pallet size
            Dim MaxSizePallet As Integer = Module_Boxed_Packing.GetPalletSize(main_pallet)
            txt_pallet_size.Text = MaxSizePallet
            Dim SumMaxSizePallet As Integer = Module_Boxed_Packing.GetPalletSize(main_pallet)

            'เช็คว่ามี Record ของ Pallet Main เป้าหมายหรือยัง
            If Not Module_Boxed_Packing.CheckBoxedPackPallet(main_pallet) Then
                'บันทึก Pallet Main เป้าหมาย
                Call Module_Boxed_Packing.InsertNewMainPallet(main_pallet)
                'เช็คว่ามี Record ของ Pallet Main เป้าหมายหรือยัง
                If Not Module_Boxed_Packing.CheckPackingBoxControl(main_pallet) Then
                    'บันทึก Pallet Main เป้าหมาย และ ref TotalPallet กลับมา
                    Call Module_Boxed_Packing.InsertNewPackingBoxControl(main_pallet, TotalPallet) ' *** Ref TotalPallet
                    SumMaxSizePallet = SumMaxPallet(main_pallet)
                    'เงื่อนไขเปิด/ปิด ปุ่ม Mix
                    'Call UpdateInputPalletSizeTotal(MaxSizePallet, TotalPallet)
                End If
            Else
                Call Module_Boxed_Packing.UpdateSizePallet(main_pallet)
            End If

            Call SetDataOnGridTable(main_pallet)
            Call UpdateInputPalletSizeTotal(SumMaxSizePallet, TotalPallet)
            Call UpdatePalletTotalQTY()
            btn_change_pallet.Enabled = True
            txt_main_pallet.Enabled = False

            txt_pallet_pack.Enabled = True
            txt_tray.Enabled = False
            txt_pallet_pack.Focus()

            Call CheckStatusForClosePallet(main_pallet)

            If Not Module_Boxed_Packing.CheckPalletCloseOnPacking(main_pallet) Then
                btn_mix_pallet.Enabled = False
            Else
                btn_mix_pallet.Enabled = True
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Public Sub SetDataOnGridTable(ByVal pln As String)

        Call DG_pallet_list_Detail(pln)
        Call DG_serial_list_Detail(pln)

    End Sub

    Private Sub DG_pallet_list_Detail(ByVal pln As String)


        If dg_pallet_list.Rows.Count > 0 Then
            dg_pallet_list.ClearSelection()
        End If

    End Sub

    Private Function pallet_list_CountDataRow(ByVal pln As String) As Integer

        Return 0

    End Function

    Private Sub dg_pallet_list_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg_pallet_list.CellClick


    End Sub

    Private Sub DG_serial_list_Detail(ByVal pln As String)


        If dg_serial_list.Rows.Count > 0 Then
            dg_serial_list.ClearSelection()
        End If

    End Sub

    Private Function serial_list_CountDataRow(ByVal pln As String) As Integer

        Return 0

    End Function

    Private Sub btn_change_tray_Click(sender As Object, e As EventArgs) Handles btn_change_tray.Click

        Call ClearInputSerialInTray()

    End Sub

    Private Sub ClearInputSerialInTray()
        dg_serial_tray.Rows.Clear()
        dg_serial_pack.Rows.Clear()

        txt_pallet_pack.Text = ""
        txt_tray.Text = ""
        txt_serial.Text = ""

        txt_pallet_pack.Enabled = True
        txt_tray.Enabled = False
        btn_change_tray.Enabled = False
        txt_serial.Enabled = False

        txt_pallet_pack.Focus()

    End Sub

    Private Sub SetInputSerialInTray()
        txt_pallet_pack.Enabled = False
        txt_tray.Enabled = False
        btn_change_tray.Enabled = True
        txt_serial.Enabled = True
        txt_serial.Focus()
    End Sub

    Private Sub txt_pallet_pack_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_pallet_pack.KeyPress

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Select Case e.KeyChar
            Case ChrW(13)

                Try
                    Dim MainPallet As String = txt_main_pallet.Text.Trim()
                    Dim BarCode As String = txt_pallet_pack.Text.Trim()

                    Dim parts() As String

                    If BarCode.Contains("%O") Then
                        parts = BarCode.Split(New String() {"%O"}, StringSplitOptions.None)
                    ElseIf BarCode.Contains("_"c) Then
                        parts = BarCode.Split("_"c)
                    Else
                        Call ClearInputSerialInTray()
                        Alert_Text = "รูปแบบ Barcode ไม่ถูกต้อง!"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    If parts.Length = 2 Then
                        txt_pallet_pack.Text = parts(0)
                        txt_tray.Text = parts(1)
                    Else
                        Call ClearInputSerialInTray()
                        Alert_Text = "รูปแบบ Barcode ไม่ถูกต้อง!"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    Call SetInputSerialInTray()

                    If BarCode <> "" Then
                        Call GetSerialListInTrayPrePacking(BarCode, MainPallet)
                    Else
                        Call ClearInputSerialInTray()
                        Alert_Text = "กรุณาระบุ Pallet หรือ Tray ให้ครบ!"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If

                Catch ex As Exception
                    Alert_Text = ex.ToString()
                    f = New Universal_Noti("E", Alert_Text)
                    f.ShowDialog()
                End Try

        End Select

    End Sub

    Private Sub txt_tray_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_tray.KeyPress

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Select Case e.KeyChar
            Case ChrW(13)

                Try

                    Dim MainPallet As String = txt_main_pallet.Text.Trim()
                    Dim BarCode As String = txt_tray.Text.Trim()

                    Dim parts As String() = BarCode.Split("_"c)

                    If parts.Length = 2 Then
                        txt_pallet_pack.Text = parts(0)
                        txt_tray.Text = parts(1)
                    Else
                        Call ClearInputSerialInTray()
                        Alert_Text = "รูปแบบ Barcode ไม่ถูกต้อง!"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If

                    Call SetInputSerialInTray()

                    If BarCode <> "" Then
                        Call GetSerialListInTrayPrePacking(BarCode, MainPallet)
                    Else
                        Call ClearInputSerialInTray()
                        Alert_Text = "กรุณาระบุ Pallet หรือ Tray ให้ครบ!"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If

                Catch ex As Exception

                    Alert_Text = ex.ToString()
                    f = New Universal_Noti("E", Alert_Text)
                    f.ShowDialog()

                End Try

        End Select
    End Sub

    Private Sub GetSerialListInTrayPrePacking(ByVal BarCode As String, ByVal MainPallet As String)

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Dim parts() As String

        If BarCode.Contains("%O") Then
            parts = BarCode.Split(New String() {"%O"}, StringSplitOptions.None)
        ElseIf BarCode.Contains("_"c) Then
            parts = BarCode.Split("_"c)
        Else
            Call ClearInputSerialInTray()
            Alert_Text = "รูปแบบ Barcode ไม่ถูกต้อง!"
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Exit Sub
        End If

        If Not Module_Boxed_Packing.CheckPalletInShopfloor(parts(0)) Then
            Alert_Text = "ไม่พบ Pallet : " & parts(0) & " ในระบบ! "
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Call ClearInputSerialInTray()
            Exit Sub
        End If

        If Not Module_Boxed_Packing.CheckPalletTrayInShopfloor(parts(0), parts(1)) Then
            Alert_Text = "Pallet : " & parts(0) & " Tray : " & parts(1) & " ยังไม่มีในระบบ! "
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Call ClearInputSerialInTray()
            Exit Sub
        End If

        If Not Module_Boxed_Packing.CheckPalletUseInMain(parts(0), parts(1), MainPallet) Then
            Alert_Text = "Pallet : " & parts(0) & " ไม่อยู่ใน Pallet : " & MainPallet
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Call ClearInputSerialInTray()
            Exit Sub
        End If

        Call SetDataOnGridTable2(parts(0), parts(1))

    End Sub

    Public Sub SetDataOnGridTable2(ByVal pl As String, ByVal ty As String)

        Try
            Call DG_serial_tray_Detail(pl, ty)
            Call DG_serial_pack_Detail(pl, ty)
        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub DG_serial_tray_Detail(ByVal pl As String, ByVal ty As String)


        If dg_serial_tray.Rows.Count > 0 Then
            dg_serial_tray.ClearSelection()
        End If

    End Sub

    Private Function serial_tray_CountDataRow(ByVal pl As String, ByVal ty As String) As Integer

        Return 0

    End Function

    Private Sub DG_serial_pack_Detail(ByVal pl As String, ByVal ty As String)



        If dg_serial_pack.Rows.Count > 0 Then
            dg_serial_pack.ClearSelection()
        End If

    End Sub

    Private Function serial_pack_CountDataRow(ByVal pl As String, ByVal ty As String) As Integer

        Return 0

    End Function

    Private Sub ClearInputSerial()
        txt_serial.Text = ""
        txt_serial.Focus()
    End Sub

    Private Sub txt_serial_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_serial.KeyPress
        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Select Case e.KeyChar
            Case ChrW(13)

                Try

                    Dim sr As String = txt_serial.Text.Trim()
                    Dim pl As String = txt_pallet_pack.Text.Trim()
                    Dim ty As String = txt_tray.Text.Trim()
                    Dim mpl As String = txt_main_pallet.Text.Trim()

                    Call Module_Boxed_Packing.UpdateSizePallet(mpl)

                    If Not Module_Boxed_Packing.CheckSeiralInPalletTray(pl, ty, sr) Then
                        Alert_Text = "ไม่พบ Serial : " & sr & " ใน Pallet : " & pl & " Tray : " & ty
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Call ClearInputSerial()
                        Exit Sub
                    End If

                    If Not Module_Boxed_Packing.CheckUseSeiralInPalletTray(pl, ty, sr) Then
                        Alert_Text = "Serial : " & sr & " ถูกบรรจุลงกล่องแล้ว "
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Call ClearInputSerial()
                        Exit Sub
                    End If



                    Call Module_Boxed_Packing.UpdateSerialPackedBox(pl, ty, sr, mpl)
                    Call SetDataOnGridTable(mpl)
                    Call SetDataOnGridTable2(pl, ty)
                    Call ClearInputSerial()
                    Call CheckTotalTray()
                    Call UpdatePalletTotalQTY()
                    Call CheckStatusForClosePallet(mpl)

                Catch ex As Exception
                    Alert_Text = ex.ToString()
                    f = New Universal_Noti("E", Alert_Text)
                    f.ShowDialog()
                End Try

        End Select
    End Sub

    Public Sub CheckStatusForClosePallet(ByVal mpl As String)

        If Module_Boxed_Packing.CheckTotalFullQTYPallet(mpl) Then
            btn_confirm_close_pallet.Enabled = True
            txt_serial.Enabled = False
            btn_change_tray.Enabled = False

            If Not Module_Boxed_Packing.CheckPalletCloseOnPacking(mpl) Then
                btn_mix_pallet.Enabled = False
            Else
                btn_mix_pallet.Enabled = True
            End If

            txt_pallet_pack.Enabled = False
            txt_main_pallet.Enabled = False

            If Module_Boxed_Packing.CheckStatusClosePallet(mpl) Then
                lb_pallet_status.Text = "สถานะ Pallet : บรรจุเต็มแล้ว "
            Else
                lb_pallet_status.Text = "สถานะ Pallet : ถูกปิดแล้ว "
                btn_mix_pallet.Enabled = False
                btn_confirm_close_pallet.Enabled = False
            End If

        Else

            If Module_Boxed_Packing.CheckStatusClosePallet(mpl) Then
                lb_pallet_status.Text = "สถานะ Pallet : - "
                'Call ClearInputSerialInTray()
            Else
                lb_pallet_status.Text = "สถานะ Pallet : ถูกปิดแล้ว "
                btn_mix_pallet.Enabled = False
                btn_confirm_close_pallet.Enabled = False
            End If

        End If

    End Sub

    Private Sub UpdatePalletTotalQTY()

        Try

            Dim mpl As String = txt_main_pallet.Text.Trim()
            Dim TotalPack As Integer = Module_Boxed_Packing.GetPalletTotalPackQTY(mpl)
            Dim TotalPallet As Integer = Module_Boxed_Packing.GetPalletTotalPalletQTY(mpl)

            txt_pallet_total.Text = TotalPack
            txt_pallet_size.Text = TotalPallet

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub CheckTotalTray()

        Try

            Dim Alert_Text As String = ""
            Dim f As Universal_Noti

            Dim mpl As String = txt_main_pallet.Text.Trim()
            Dim pl As String = txt_pallet_pack.Text.Trim()
            Dim ty As String = txt_tray.Text.Trim()

            If Not Module_Boxed_Packing.CheckTotalPalletQTY(pl, ty) Then
                Call ClearInputSerialInTray()
            End If

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub btn_confirm_close_pallet_Click(sender As Object, e As EventArgs) Handles btn_confirm_close_pallet.Click

        Dim pln As String = txt_main_pallet.Text.Trim()
        Dim f As New Frm_Confirm_Close_Pallet(pln)
        f.ShowDialog()

    End Sub

    Private Sub txt_main_pallet_TextChanged(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txt_main_pallet.KeyPress

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Select Case e.KeyChar
            Case ChrW(13)

                Dim fullText As String = txt_main_pallet.Text
                Dim mainPallet As String = fullText

                If fullText.Contains("%") Then
                    mainPallet = fullText.Split("%"c)(0)
                End If

                txt_main_pallet.Text = mainPallet
                btn_set_main_pallet.Focus()

        End Select

    End Sub

End Class