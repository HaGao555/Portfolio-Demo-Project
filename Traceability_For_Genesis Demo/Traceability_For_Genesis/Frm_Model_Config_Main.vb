Public Class Frm_Model_Config_Main

    Private Sub Frm_Model_Config_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Model_Config_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ModuleFunction.currentForm = New Frm_Model_Config_Main()

        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text

        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        lb_title_page.Text = "Model Config"

        Call SetDataUser()

        'Dim frm As Form
        'For Each frm In Me.MdiChildren
        '    If (TypeOf frm Is Frm_Model_Config) Then
        '        frm.WindowState = FormWindowState.Maximized
        '        frm.Activate()
        '        Exit Sub
        '    End If
        'Next

        'Frm_Model_Config.MdiParent = Me
        'Frm_Model_Config.WindowState = FormWindowState.Maximized
        'Frm_Model_Config.Show()

        Call InitializeTimer()
        Call InitializeStatusStrip()

        Timer1.Interval = 100
        Timer1.Start()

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

    Private Sub ModelConfigToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ModelConfigToolStripMenuItem.Click

        lb_title_page.Text = "Model Config"

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Model_Config) Then
                frm.WindowState = FormWindowState.Maximized
                frm.Activate()
                Exit Sub
            End If
        Next

        Frm_Model_Config.MdiParent = Me
        Frm_Model_Config.WindowState = FormWindowState.Maximized
        Frm_Model_Config.Show()

    End Sub

    Private Sub LineToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LineToolStripMenuItem.Click

        lb_title_page.Text = "Master Line"

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Master_Line) Then
                frm.WindowState = FormWindowState.Maximized
                frm.Activate()
                Exit Sub
            End If
        Next

        Frm_Master_Line.MdiParent = Me
        Frm_Master_Line.WindowState = FormWindowState.Maximized
        Frm_Master_Line.Show()

    End Sub


End Class