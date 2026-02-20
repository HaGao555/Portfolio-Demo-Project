Imports System.Data.OleDb

Public Class Frm_Find_Serial
    Private Sub Frm_Find_Serial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call DG_serial_Detail()
    End Sub

    Private Sub DG_serial_Header()



    End Sub

    Private Function CountDataRow() As Integer
        Return 0
    End Function

    Private Sub DG_serial_Detail()


        If dg_serial.Rows.Count > 0 Then
            dg_serial.ClearSelection()
        End If

    End Sub

    Private Sub btn_find_Click(sender As Object, e As EventArgs) Handles btn_find.Click
        Call DG_serial_Detail()
    End Sub

End Class