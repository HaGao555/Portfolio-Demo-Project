Imports System.Data.OleDb

Public Class Frm_Model_Config

    Private Sub Frm_Model_Config_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call DG_model_Detail()
    End Sub

    Private Sub btn_add_config_Click(sender As Object, e As EventArgs) Handles btn_add_config.Click
        ModuleParameterModel.Clear()
        ModuleParameterModel.ACTION = "SAVE"
        Frm_Model_Setting.Show()
    End Sub

    Private Sub DG_model_Header()


    End Sub

    Private Function CountDataRow() As Integer

        Return 0

    End Function

    Public Sub DG_model_Detail()



        If dg_model_ifs.Rows.Count > 0 Then
            dg_model_ifs.ClearSelection()
        End If

    End Sub

    Private Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        Call DG_model_Detail()
    End Sub

    Private Sub dg_model_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg_model_ifs.CellClick


    End Sub

    Private Function DeleteModel(ByVal MODEL_NO As String, ByVal SPEC_NO As String, ByVal LINE As String) As Boolean

        Return False

    End Function

End Class