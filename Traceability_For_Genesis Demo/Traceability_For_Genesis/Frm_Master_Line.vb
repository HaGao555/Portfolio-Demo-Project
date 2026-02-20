Imports System.Data.OleDb
Public Class Frm_Master_Line
    Private Sub Frm_Master_Line_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call LoadSet()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        Call DG_Master_Detail()
        Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
    End Sub

    Private Sub LoadSet()
        txt_line.Text = ""
        txt_status.Text = ""
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click


    End Sub

    Private Function CheckDuplicateLine(ByVal line As String) As Boolean

        Dim ck As Boolean = True
        Return ck

    End Function

    Private Sub DG_Master_Header()



    End Sub

    Private Function CountDataRow() As Integer
        Return 0

    End Function

    Private Sub DG_Master_Detail()


    End Sub

    Private Sub dg_line_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dg_model_ifs.CellClick


    End Sub

    Private Function DeleteLine(ByVal LineId As Guid) As Boolean

        Return False
    End Function

    Private Sub btn_save_edit_Click(sender As Object, e As EventArgs) Handles btn_save_edit.Click

    End Sub

    Private Function CheckDuplicateLineEdit(ByVal line As String) As Boolean

        Dim ck As Boolean = True


        Return ck

    End Function

    Private Sub btn_search_Click(sender As Object, e As EventArgs) Handles btn_search.Click
        Call DG_Master_Detail()
    End Sub

    Private Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click
        btn_save_edit.Visible = False
        btn_save.Visible = True
        btn_cancel.Visible = False
        Call LoadSet()
    End Sub

End Class