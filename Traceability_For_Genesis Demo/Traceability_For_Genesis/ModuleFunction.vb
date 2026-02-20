Module ModuleFunction
    Public Sub Clear()
        ModuleUserSession.Name = ""
        ModuleUserSession.LastName = ""
        ModuleUserSession.EmpNo = ""
        ModuleUserSession.Position = ""
        ModuleUserSession.Department = ""
        ModuleUserSession.Section = ""
        ModuleUserSession.Email = ""
    End Sub

    Public backStack As New Stack(Of Form)
    Public forwardStack As New Stack(Of Form)
    Public currentForm As Form

    ' ---------------- VISIT ----------------
    Public Sub Visit(frm As Form, Optional mdiParent As Form = Nothing)

        ' ถ้ามีหน้าปัจจุบัน ให้เก็บลง backStack
        If currentForm IsNot Nothing Then
            backStack.Push(currentForm)
        End If

        ' ล้าง forward เมื่อเปิดหน้าใหม่
        forwardStack.Clear()

        ShowForm(frm, mdiParent)
    End Sub

    ' ---------------- BACK ----------------
    Public Sub HistoryBack()

        If backStack.Count = 0 Then Exit Sub

        forwardStack.Push(currentForm)

        Dim page As Form = backStack.Pop()
        ShowForm(page)

    End Sub

    ' ---------------- FORWARD ----------------
    Public Sub HistoryForward()

        If forwardStack.Count = 0 Then Exit Sub

        backStack.Push(currentForm)

        Dim page As Form = forwardStack.Pop()
        ShowForm(page)

    End Sub

    ' ---------------- SHOW FORM ----------------
    Private Sub ShowForm(frm As Form, Optional mdiParent As Form = Nothing)

        ' ซ่อนฟอร์มปัจจุบัน
        If currentForm IsNot Nothing Then
            currentForm.Hide()
        End If

        ' กำหนดฟอร์มปัจจุบัน
        currentForm = frm

        ' ถ้ามี MDI Parent ให้กำหนด
        If mdiParent IsNot Nothing Then
            frm.MdiParent = mdiParent
            frm.WindowState = FormWindowState.Maximized
        End If

        frm.Show()
        frm.Activate()

    End Sub


End Module
