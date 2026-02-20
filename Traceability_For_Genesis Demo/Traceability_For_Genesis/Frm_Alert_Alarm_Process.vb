Imports Traceability_For_Genesis

Public Class Frm_Alert_Alarm_Process
    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Me.Close()
    End Sub

    Private Sub Frm_Alert_Alarm_Process_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim result As New AlarmInfo()
        result = Get_Alarm_Process()
        txt_alarm_no.Text = result.AlarmNo
        txt_alarm_desc.Text = result.Problem1
    End Sub
End Class