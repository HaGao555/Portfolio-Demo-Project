Public Class Frm_Alert_Dupplicate_Serial
    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Me.Close()
    End Sub

    Private Sub btn_find_serial_Click(sender As Object, e As EventArgs) Handles btn_find_serial.Click

        Frm_Find_Serial.txt_serial_no.Text = txt_serial_dupp.Text
        Frm_Find_Serial.Show()
        Me.Close()

    End Sub

    Private Sub Frm_Alert_Dupplicate_Serial_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class