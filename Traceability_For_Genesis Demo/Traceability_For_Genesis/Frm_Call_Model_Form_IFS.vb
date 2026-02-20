Imports System.Data.OleDb

Public Class Frm_Call_Model_Form_IFS
    Private Sub Frm_Call_Model_Form_IFS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txt_model_no.Text = ""
        dg_model_ifs.Rows.Clear()
    End Sub

    Private Sub GetModelFormIFS()



    End Sub

    Private Sub DG_model_ifs_Header()



    End Sub

    Private Function CountDataRow() As Integer

        Return 0

    End Function

    Private Sub btn_ifs_Click(sender As Object, e As EventArgs) Handles btn_ifs.Click
        GetModelFormIFS()
    End Sub

    Private Sub dg_model_ifs_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg_model_ifs.CellDoubleClick


    End Sub

End Class