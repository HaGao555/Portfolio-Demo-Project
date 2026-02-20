Public Class Frm_Alert_Test_PKG

    Private _pkgInfo As PKG_Test_Info

    Public Sub New(pkgInfo As PKG_Test_Info)
        InitializeComponent()
        _pkgInfo = pkgInfo
    End Sub

    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Me.Close()
    End Sub

    Private Sub Frm_Alert_Test_PKG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txt_PKG_Serial.Text = _pkgInfo.PKG_Serial_Info
        txt_chart_type.Text = _pkgInfo.Chart_Info
        txt_rgb.Text = _pkgInfo.RGB_Info
    End Sub

End Class