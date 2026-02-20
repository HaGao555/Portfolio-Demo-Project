Imports System.Data.OleDb

Public Class Frm_Confirm_Close_Pallet

    Private Main_Pallet As String
    Private Confirm_Status() As Boolean
    Dim Pallet_List() As String

    Public Sub New(pln As String)
        InitializeComponent()
        Main_Pallet = pln
    End Sub

    Private Sub Frm_Confirm_Close_Pallet_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Try

            Call SetConfirmInput()

        Catch ex As Exception
            Alert_Text = ex.ToString()
            f = New Universal_Noti("E", Alert_Text)
            f.ShowDialog()
        End Try

    End Sub

    Private Sub SetConfirmInput()

        Try

            Pallet_List = Module_Boxed_Packing.GetListPalletRef(Main_Pallet)

            If Pallet_List.Count > 0 Then

                ' สร้าง Label
                Dim lb_Guide_Tag_Text As New Label()
                lb_Guide_Tag_Text.Name = "lb_Guide_Tag_" & (Pallet_List.Count)
                lb_Guide_Tag_Text.Text = "Tag Label"
                lb_Guide_Tag_Text.AutoSize = True
                lb_Guide_Tag_Text.Font = New Font(lb_Guide_Tag_Text.Font.FontFamily, 16, FontStyle.Bold)
                lb_Guide_Tag_Text.ForeColor = Color.Red
                tbl_confirm_close.Controls.Add(lb_Guide_Tag_Text, 1, 0)

                ' สร้าง Label
                Dim lb_Guide_Pallet_Text As New Label()
                lb_Guide_Pallet_Text.Name = "lb_Guide_Pallet_" & (Pallet_List.Count)
                lb_Guide_Pallet_Text.Text = "Pallet Label"
                lb_Guide_Pallet_Text.AutoSize = True
                lb_Guide_Pallet_Text.Font = New Font(lb_Guide_Pallet_Text.Font.FontFamily, 16, FontStyle.Bold)
                lb_Guide_Pallet_Text.ForeColor = Color.Red
                tbl_confirm_close.Controls.Add(lb_Guide_Pallet_Text, 2, 0)

                Confirm_Status = New Boolean(Pallet_List.Count - 1) {}

                For i As Integer = 0 To Pallet_List.Count - 1

                    ' สร้าง Label
                    Dim lb_Pallet_Text As New Label()
                    lb_Pallet_Text.Name = "lb_Pallet_Text_" & (i)
                    lb_Pallet_Text.Text = "Pallet : " & Pallet_List(i)
                    lb_Pallet_Text.AutoSize = True
                    lb_Pallet_Text.Font = New Font(lb_Pallet_Text.Font.FontFamily, 16, FontStyle.Bold)
                    tbl_confirm_close.Controls.Add(lb_Pallet_Text, 0, i + 1)

                    ' สร้าง TextBox พร้อมชื่อเรียงเลข
                    Dim txt_Pallet As New TextBox()
                    txt_Pallet.Name = "txt_Pallet_" & (i)
                    txt_Pallet.Dock = DockStyle.Fill
                    txt_Pallet.Font = New Font(txt_Pallet.Font.FontFamily, 16, FontStyle.Bold)

                    ' เพิ่ม Event
                    AddHandler txt_Pallet.KeyPress, AddressOf Txt_Pallet_KeyPress
                    AddHandler txt_Pallet.TextChanged, AddressOf Txt_Pallet_TextChanged

                    tbl_confirm_close.Controls.Add(txt_Pallet, 1, i + 1)

                    ' สร้าง TextBox พร้อมชื่อเรียงเลข
                    Dim txt_Confirm As New TextBox()
                    txt_Confirm.Name = "txt_Confirm_" & (i)
                    txt_Confirm.Dock = DockStyle.Fill
                    txt_Confirm.Font = New Font(txt_Confirm.Font.FontFamily, 16, FontStyle.Bold)

                    AddHandler txt_Confirm.KeyPress, AddressOf txt_Confirm_KeyPress
                    AddHandler txt_Confirm.TextChanged, AddressOf txt_Confirm_TextChanged

                    tbl_confirm_close.Controls.Add(txt_Confirm, 2, i + 1)

                    ' สร้าง Label
                    Dim lb_Alertt_Text As New Label()
                    lb_Alertt_Text.Name = "lb_Alertt_Text_" & (i)
                    lb_Alertt_Text.Text = "รอยืนยัน Pallet"
                    lb_Alertt_Text.AutoSize = True
                    lb_Alertt_Text.Font = New Font(lb_Alertt_Text.Font.FontFamily, 16, FontStyle.Bold)
                    tbl_confirm_close.Controls.Add(lb_Alertt_Text, 3, i + 1)

                Next

            End If

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub Txt_Pallet_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs)

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        ' แปลง sender เป็น TextBox
        Dim txt As TextBox = CType(sender, TextBox)

        ' ดูชื่อ TextBox
        Dim txtNameParts As String() = txt.Name.Split("_"c)
        Dim index As Integer = Integer.Parse(txtNameParts(2))

        Select Case e.KeyChar
            Case ChrW(13)

                If txt.Text.Contains("%O") Then
                    Dim parts = txt.Text.Split(New String() {"%O"}, StringSplitOptions.None)
                    txt.Text = parts(0)
                ElseIf txt.Text.Contains("_"c) Then
                    Dim parts = txt.Text.Split("_"c)
                    txt.Text = parts(0)
                Else
                    Alert_Text = "รูปแบบ Pallet ไม่ถูกต้องกรุณาตรวจสอบข้อมูล"
                    f = New Universal_Noti("W", Alert_Text)
                    f.ShowDialog()
                    txt.Text = ""
                    Exit Sub
                End If

                Dim nextIndex As Integer = index
                Dim nextTxtName As String = "txt_Confirm_" & nextIndex

                ' Controls.Find จะ return array ของ Control
                Dim ctrls() As Control = Me.tbl_confirm_close.Controls.Find(nextTxtName, True)

                If ctrls.Length > 0 Then
                    Dim nextTxt As TextBox = CType(ctrls(0), TextBox)
                    nextTxt.Focus() ' เลื่อนไป TextBox ตัวต่อไป
                End If

        End Select

    End Sub

    Private Sub Txt_Pallet_TextChanged(sender As Object, e As EventArgs)
        ' แปลง sender เป็น TextBox
        Dim txt As TextBox = CType(sender, TextBox)

        ' แยกชื่อเพื่อเอา index
        Dim txtNameParts As String() = txt.Name.Split("_"c)
        Dim index As Integer = Integer.Parse(txtNameParts(2))

        ' หา TextBox ตัวต่อไป (ชื่อ txt_Confirm_0, txt_Confirm_1 ...)
        Dim nextIndex As Integer = index
        Dim nextTxtName As String = "txt_Confirm_" & nextIndex

        Dim ctrls() As Control = Me.tbl_confirm_close.Controls.Find(nextTxtName, True)
        If ctrls.Length > 0 Then
            Dim nextTxt As TextBox = CType(ctrls(0), TextBox)

            ' เปรียบเทียบค่า TextBox
            If nextTxt.Text <> txt.Text Or Pallet_List(index) <> nextTxt.Text Or Pallet_List(index) <> txt.Text Then
                Confirm_Status(index) = False

                ' แสดงข้อความบน Label ที่เกี่ยวข้อง (ถ้ามี Label ไดนามิก)
                Dim alertName As String = "lb_Alertt_Text_" & index
                Dim alertCtrls() As Control = Me.tbl_confirm_close.Controls.Find(alertName, True)
                If alertCtrls.Length > 0 Then
                    Dim lb As Label = CType(alertCtrls(0), Label)
                    lb.Text = "Pallet ไม่ตรงกัน"
                    lb.ForeColor = Color.Red
                End If
            Else
                ' ถ้าตรงกัน
                Confirm_Status(index) = True

                ' ล้างข้อความ Alert
                Dim alertName As String = "lb_Alertt_Text_" & index
                Dim alertCtrls() As Control = Me.tbl_confirm_close.Controls.Find(alertName, True)
                If alertCtrls.Length > 0 Then
                    Dim lb As Label = CType(alertCtrls(0), Label)
                    lb.Text = "Pallet ตรงกันแล้ว"
                    lb.ForeColor = Color.Green
                End If
            End If

        End If

    End Sub

    Private Sub txt_Confirm_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs)

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        ' แปลง sender เป็น TextBox
        Dim txt As TextBox = CType(sender, TextBox)

        ' ดูชื่อ TextBox
        Dim txtNameParts As String() = txt.Name.Split("_"c)
        Dim index As Integer = Integer.Parse(txtNameParts(2))

        Select Case e.KeyChar
            Case ChrW(13)

                Dim nextIndex As Integer = index + 1
                Dim nextTxtName As String = "txt_Pallet_" & nextIndex

                ' Controls.Find จะ return array ของ Control
                Dim ctrls() As Control = Me.tbl_confirm_close.Controls.Find(nextTxtName, True)
                If ctrls.Length > 0 Then
                    Dim nextTxt As TextBox = CType(ctrls(0), TextBox)
                    nextTxt.Focus() ' เลื่อนไป TextBox ตัวต่อไป
                End If

        End Select

    End Sub

    Private Sub txt_Confirm_TextChanged(sender As Object, e As EventArgs)

        ' แปลง sender เป็น TextBox
        Dim txt As TextBox = CType(sender, TextBox)

        ' แยกชื่อเพื่อเอา index
        Dim txtNameParts As String() = txt.Name.Split("_"c)
        Dim index As Integer = Integer.Parse(txtNameParts(2))

        ' หา TextBox ตัวต่อไป (ชื่อ txt_Confirm_0, txt_Confirm_1 ...)
        Dim nextIndex As Integer = index
        Dim nextTxtName As String = "txt_Pallet_" & nextIndex

        Dim ctrls() As Control = Me.tbl_confirm_close.Controls.Find(nextTxtName, True)
        If ctrls.Length > 0 Then
            Dim nextTxt As TextBox = CType(ctrls(0), TextBox)

            ' เปรียบเทียบค่า TextBox
            If nextTxt.Text <> txt.Text Or Pallet_List(index) <> nextTxt.Text Or Pallet_List(index) <> txt.Text Then
                Confirm_Status(index) = False

                ' แสดงข้อความบน Label ที่เกี่ยวข้อง (ถ้ามี Label ไดนามิก)
                Dim alertName As String = "lb_Alertt_Text_" & index
                Dim alertCtrls() As Control = Me.tbl_confirm_close.Controls.Find(alertName, True)
                If alertCtrls.Length > 0 Then
                    Dim lb As Label = CType(alertCtrls(0), Label)
                    lb.Text = "Pallet ไม่ตรงกัน"
                    lb.ForeColor = Color.Red
                End If
            Else
                ' ถ้าตรงกัน
                Confirm_Status(index) = True

                ' ล้างข้อความ Alert
                Dim alertName As String = "lb_Alertt_Text_" & index
                Dim alertCtrls() As Control = Me.tbl_confirm_close.Controls.Find(alertName, True)
                If alertCtrls.Length > 0 Then
                    Dim lb As Label = CType(alertCtrls(0), Label)
                    lb.Text = "Pallet ตรงกันแล้ว"
                    lb.ForeColor = Color.Green
                End If
            End If

        End If

    End Sub

    Private Sub btn_confirm_close_pallet_Click(sender As Object, e As EventArgs) Handles btn_confirm_close_pallet.Click

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Dim result As DialogResult = MessageBox.Show("คุณต้องการปิด Pallet นี้หรือไม่ ? ", "ยืนยันปิด Pallet", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            If Confirm_Status.Count > 0 Then
                Dim st As Boolean
                For index = 0 To Confirm_Status.Count - 1
                    st = Confirm_Status(index)
                    If st = False Then
                        Alert_Text = "ไม่สามารถ Comfirm Pallet ได้เนื่องจาก Pallet ยังไม่ตรงกันทั้งหมด"
                        f = New Universal_Noti("W", Alert_Text)
                        f.ShowDialog()
                        Exit Sub
                    End If
                Next

                If Not Module_Boxed_Packing.InsertTruncateOCK(Main_Pallet) Then
                    Alert_Text = "บันทึกตัดยอด OCK ไม่สำเร็จ!"
                    f = New Universal_Noti("W", Alert_Text)
                    f.ShowDialog()
                End If

                Call Module_Boxed_Packing.UpdateStatusClosePalletMain(Main_Pallet)

                Alert_Text = "ปิด Pallet แล้ว"
                f = New Universal_Noti("S", Alert_Text)
                f.ShowDialog()

                Dim frm = Application.OpenForms.OfType(Of Frm_Boxed_Packing).FirstOrDefault()
                If frm IsNot Nothing Then
                    frm.btn_set_main_pallet.PerformClick()
                End If
                Me.Close()

            End If
        End If
    End Sub

End Class