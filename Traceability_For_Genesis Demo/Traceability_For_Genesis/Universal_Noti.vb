Public Class Universal_Noti

    Private Alert_Type As String = ""
    Private Alert_Text As String = ""

    Public Sub New(type As String, text As String)
        InitializeComponent()
        Alert_Type = type
        Alert_Text = text
    End Sub

    Private Sub Universal_Noti_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom

        If Alert_Type = "W" Then
            PictureBox1.Image = ImageList1.Images(2)
            Me.Text = "Warning!"
            Me.BackColor = Color.LightYellow
        ElseIf Alert_Type = "E" Then
            PictureBox1.Image = ImageList1.Images(0)
            Me.Text = "Error!"
            Me.BackColor = Color.LightCoral
        ElseIf Alert_Type = "S" Then
            PictureBox1.Image = ImageList1.Images(1)
            Me.Text = "Success"
            Me.BackColor = Color.LightGreen
        ElseIf Alert_Type = "I" Then
            PictureBox1.Image = ImageList1.Images(3)
            Me.Text = "Information!"
            Me.BackColor = Color.LightBlue
        End If

        lb_alert.Text = Alert_Text
        btn_ok.TabStop = False

    End Sub

    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Me.Close()
    End Sub

End Class