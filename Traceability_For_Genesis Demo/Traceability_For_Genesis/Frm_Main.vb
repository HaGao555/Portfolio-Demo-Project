Public Class Frm_Main
    Private Sub Frm_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Frm_Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub btn_model_config_Click(sender As Object, e As EventArgs) Handles btn_model_config.Click
        ModuleFunction.Visit(New Frm_Model_Config_Main())
        'Frm_Model_Config_Main.Show()
        Me.Hide()
    End Sub

    Private Sub btn_shopfloor_Click(sender As Object, e As EventArgs) Handles btn_shopfloor.Click
        ModuleFunction.Visit(New Frm_Shop_Floor_Main())
        'Frm_Shop_Floor_Main.Show()
        Me.Hide()
    End Sub

    Private Sub btn_packing_Click(sender As Object, e As EventArgs) Handles btn_packing.Click
        ModuleFunction.Visit(New Frm_Packing_Main())
        'Frm_Packing_Main.Show()
        Me.Hide()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        ModuleFunction.Clear()
        ModuleFunction.HistoryBack()
        Me.Hide()
    End Sub

    Private Sub btn_forward_Click(sender As Object, e As EventArgs) Handles btn_forward.Click
        ModuleFunction.HistoryForward()
        Me.Hide()
    End Sub

    Private Sub btn_Find_My_Serial_Click(sender As Object, e As EventArgs) Handles btn_Find_My_Serial.Click
        ModuleFunction.Visit(New Frm_Find_My_Serial())
        Me.Hide()
    End Sub

    Private Sub btn_Find_My_Product_Click(sender As Object, e As EventArgs) Handles btn_Find_My_Product.Click
        ModuleFunction.Visit(New Frm_Find_My_Product())
        Me.Hide()
    End Sub

    Private Sub btn_box_packing_Click(sender As Object, e As EventArgs) Handles btn_box_packing.Click
        ModuleFunction.Visit(New Frm_Boxed_Packing())
        Me.Hide()
    End Sub

    Private Sub btn_cut_report_Click(sender As Object, e As EventArgs) Handles btn_cut_report.Click
        ModuleFunction.Visit(New Frm_Quantity_Cutting_Report())
        Me.Hide()
    End Sub
End Class