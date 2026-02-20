Imports System.Data.OleDb

Public Class Frm_Serial_Intray

    Private PalletNo As String = ""
    Private TrayNo As String = ""

    Public Sub New(Tray, pln)
        InitializeComponent()
        PalletNo = pln
        TrayNo = Tray
    End Sub


    Private Sub Frm_Serial_Intray_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call InitializeTimer()
        Call InitializeStatusStrip()

        Timer1.Interval = 100
        Timer1.Start()

        txt_pallet.Text = PalletNo
        txt_tray.Text = TrayNo

        If txt_pallet.Text.Trim() = "" Then
            MessageBox.Show("ไม่พบเลข Pallet!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            Call DG_serial_Detail()
            Dim totalRow As Integer = CountDataRow()
            If totalRow < 5 Then
                btn_insert_serial.Enabled = True
            Else
                btn_insert_serial.Enabled = False
            End If
        End If

    End Sub

    Private Sub InitializeTimer()
        Timer1 = New Timer()
        Timer1.Interval = 1000
        AddHandler Timer1.Tick, AddressOf Timer_Tick
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
    End Sub
    Private Sub InitializeStatusStrip()

        ' ตัวซ้าย
        toolStripStatusLabelVersion.Text = ModuleVariableFixed.Version
        toolStripStatusLabelVersion.Spring = False
        toolStripStatusLabelVersion.TextAlign = ContentAlignment.MiddleLeft

        ' ตัวคั่นกลาง
        toolStripStatusLabelSpacer.Spring = True   ' ดันซ้าย–ขวา

        ' ตัวขวา
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
        toolStripStatusLabelTime.Spring = False
        toolStripStatusLabelTime.TextAlign = ContentAlignment.MiddleRight

    End Sub

    Private Sub BackToolStripMenuItem_Click(sender As Object, e As EventArgs)
        ModuleFunction.HistoryBack()
        Me.Hide()
    End Sub

    Private Sub ForwardToolStripMenuItem_Click(sender As Object, e As EventArgs)
        ModuleFunction.HistoryForward()
        Me.Hide()
    End Sub

    Private Sub btn_find_Click(sender As Object, e As EventArgs) Handles btn_find.Click
        If txt_pallet.Text.Trim() = "" Then

            MessageBox.Show("กรุณาระบุเลข Pallet!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        Else

            Dim totalRow As Integer = CountDataRow()
            If totalRow < 5 Then
                btn_insert_serial.Enabled = True
            Else
                btn_insert_serial.Enabled = False
            End If

            Call DG_serial_Detail()
        End If
    End Sub

    Private Sub DG_serial_Header()



    End Sub

    Private Function CountDataRow() As Integer
        Return 0

    End Function

    Private Sub DG_serial_Detail()


    End Sub

    Private Sub btn_insert_serial_Click(sender As Object, e As EventArgs) Handles btn_insert_serial.Click

        Dim totalRow As Integer = CountDataRow()
        If totalRow < 5 Then

            Dim tray As String = txt_tray.Text.Trim()
            Dim pln As String = txt_pallet.Text.Trim()
            Dim f As New Add_New_Serial_InTray(tray, pln)
            f.ShowDialog()

        Else
            MessageBox.Show("Tray เต็มแล้ว", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub

    Private Sub btn_print_tag_Click(sender As Object, e As EventArgs) Handles btn_print_tag.Click

        Dim Alert_Test As String = ""
        Dim f As Universal_Noti

        Dim pTray As Integer = 0
        Dim pWO As String = ""
        Dim pWOR As String = ""
        Dim pPlr As String = ""
        Dim pLine As String = ""

        Call GetDataPrintTag(CInt(txt_tray.Text.Trim()), txt_pallet.Text.Trim(), pTray, pWO, pWOR, pPlr, pLine)

        If Not Packing_Method.StartPrintLabel(pTray, pWO, pWOR, pPlr, pLine) Then
            Alert_Test = "ปริ้นไม่สำเร็จ!"
            f = New Universal_Noti("E", Alert_Test)
            f.ShowDialog()

        End If
    End Sub

    Private Sub GetDataPrintTag(ByVal tray As Integer, ByVal pallet As String, ByRef pTray As Integer, ByRef pWO As String, ByRef pWOR As String, ByRef pPlr As String, ByRef pLine As String)



    End Sub


End Class