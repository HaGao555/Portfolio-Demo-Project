Imports System.Data.OleDb

Public Class Frm_Find_My_Serial

    Private Sub Frm_Find_My_Serial_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Find_My_Serial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text
        ModuleFunction.currentForm = New Frm_Find_My_Serial()
        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        Call InitializeTimer()
        Call InitializeStatusStrip()

        Timer1.Interval = 100
        Timer1.Start()

        'Call DG_serial_Detail()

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

    Private Sub BackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackToolStripMenuItem.Click
        ModuleFunction.HistoryBack()
        Me.Hide()
    End Sub

    Private Sub ForwardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForwardToolStripMenuItem.Click
        ModuleFunction.HistoryForward()
        Me.Hide()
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