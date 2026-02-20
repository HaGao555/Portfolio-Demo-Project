Imports System.Data.OleDb

Public Class Frm_Quantity_Cutting_Report

    Private Sub Frm_Shop_Floor_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub


    Private Sub Frm_Quantity_Cutting_Report_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text
        ModuleFunction.currentForm = New Frm_Shop_Floor_Main()
        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        Call InitializeTimer()
        Call InitializeStatusStrip()
        Call SetDataUser()

        Timer1.Interval = 100
        Timer1.Start()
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

    Private Sub SetDataUser()

        Dim folderPath As String = "\\SI_SERVER\WebData2\Employee_Image"
        Dim EmpNo As String = ModuleUserSession.EmpNo
        Dim fileName As String = String.Format("{0}.jpg", EmpNo)
        Dim fileName_non As String
        If ModuleUserSession.Prefix = "Miss" Or ModuleUserSession.Prefix = "Mrs." Then
            fileName_non = "non_image_fm.png"
        Else
            fileName_non = "non_image_m.png"
        End If

        Dim fullPath As String = IO.Path.Combine(folderPath, fileName)
        Dim fullPath_non As String = IO.Path.Combine(folderPath, fileName_non)

        If IO.File.Exists(fullPath) Then
            pb_emp.Image = Image.FromFile(fullPath)
        Else
            pb_emp.Image = Image.FromFile(fullPath_non)
        End If

        Dim lastName As String = ModuleUserSession.LastName
        Dim firstChar As String
        If Not String.IsNullOrEmpty(lastName) Then
            firstChar = lastName.Substring(0, 1).ToUpper() + "."
        End If

        lb_emp_name.Text = ModuleUserSession.Name + "  " + firstChar + " | " + ModuleUserSession.PositionName

    End Sub

    Private Sub dg_cut_Header()


    End Sub

    Private Function CountDataRow() As Integer
        Return 0
    End Function

    Private Sub dg_cut_Detail()



        If dg_cut.Rows.Count > 0 Then
            dg_cut.ClearSelection()
        End If

    End Sub

    Private Sub btn_find_Click(sender As Object, e As EventArgs) Handles btn_find.Click
        Call dg_cut_Detail()
        Dim wo As String = txt_work_order.Text
        txt_cuted.Text = GetQTYCut(wo)
        txt_cut_yet.Text = GetQTYCutYet(wo)
    End Sub

    Private Function GetQTYCut(ByVal wo As String) As String

        Dim result As String = ""

        Return result

    End Function

    Private Function GetQTYCutYet(ByVal wo As String) As String

        Dim result As String = ""

        Return result

    End Function

End Class