Public Class Frm_Mix_Pallet

    Private Main_Pallet As String
    Private Size_Pallet As Integer

    Public Sub New(pln As String, pls As String)
        InitializeComponent()
        Main_Pallet = pln
        Size_Pallet = Convert.ToInt32(pls)
    End Sub

    Private Sub Frm_Mix_Pallet_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btn_mix_pallet_Click(sender As Object, e As EventArgs) Handles btn_mix_pallet.Click

        Dim Alert_Text As String = ""
        Dim f As Universal_Noti

        Dim mix_pallet = txt_main_pallet.Text.Trim()

        If Main_Pallet = mix_pallet Then
            Alert_Text = "Mix Pallet ซ้ำกับ Main Pallet กรุณาตรวจสอบ!"
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Exit Sub
        End If

        If Module_Boxed_Packing.CheckStatusPallet(mix_pallet) Then
            Alert_Text = "Pallet " & mix_pallet & " ยังไม่ถูกปิด ทำให้ไม่สามารถ Mix Pallet ได้!"
            f = New Universal_Noti("I", Alert_Text)
            f.ShowDialog()
            Exit Sub
        End If

        If Not Module_Boxed_Packing.CheckSecondaryUseMixPallet(mix_pallet) Then
            Alert_Text = "Pallet " & mix_pallet & " ถูก Mix ไปแล้ว!"
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Exit Sub
        End If

        If Not Module_Boxed_Packing.CheckSizeBeforMixPallet(mix_pallet, Size_Pallet) Then
            Alert_Text = "Pallet " & mix_pallet & " ไม่สามารถ Mix ได้เนื่องจาก ขนาดเกิน 60 ชิ้น!"
            f = New Universal_Noti("W", Alert_Text)
            f.ShowDialog()
            Exit Sub
        End If

        Dim MaxSizePallet As Integer = 0
        Dim TotalPallet As Integer = 0
        Dim SumMaxPallet As Integer = 0

        Call Module_Boxed_Packing.InsertNewMixPallet(mix_pallet, Main_Pallet, MaxSizePallet, TotalPallet, SumMaxPallet)

        Dim frm = Application.OpenForms.OfType(Of Frm_Boxed_Packing).FirstOrDefault()
        If frm IsNot Nothing Then
            frm.SetDataOnGridTable(Main_Pallet)
            frm.UpdateInputPalletSizeTotal(SumMaxPallet, TotalPallet)
            frm.CheckStatusForClosePallet(Main_Pallet)
            frm.BeginInvoke(Sub()
                                frm.Activate()
                                frm.txt_pallet_pack.Focus()
                                frm.txt_pallet_pack.SelectAll()
                            End Sub)

        End If
        Me.Close()

    End Sub




End Class