Imports System.ComponentModel

Public Class Frm_Main

    Private Sub Frm_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Me.WindowState = FormWindowState.Maximized

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_IFS_Data) Then
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_IFS_Data.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_IFS_Data.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_IFS_Data.Show()      'แสดง

    End Sub

    Private Sub Scrap_Menu_Click(sender As Object, e As EventArgs) Handles Scrap_Menu.Click

        'iHeight_Taskbar = My.Computer.Screen.Bounds.Height - My.Computer.Screen.WorkingArea.Height

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Scrap) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_Scrap.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_Scrap.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_Scrap.Show()      'แสดง

        Frm_IFS_Data.Close()
        Frm_TISI_Report.Close()
        Frm_Summary_Report.Close()
        Frm_Double_Export_Report.Close()


    End Sub

    Private Sub TISI_Report_Click(sender As Object, e As EventArgs) Handles TISI_Report.Click

        'iHeight_Taskbar = My.Computer.Screen.Bounds.Height - My.Computer.Screen.WorkingArea.Height

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_TISI_Report) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_TISI_Report.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_TISI_Report.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_TISI_Report.Show()      'แสดง

        Frm_IFS_Data.Close()
        'Frm_TISI_Report.Close()
        Frm_Summary_Report.Close()
        Frm_Double_Export_Report.Close()
        Frm_Scrap.Close()

    End Sub

    Private Sub SummaryReport_Menu_Click(sender As Object, e As EventArgs) Handles SummaryReport_Menu.Click

        'iHeight_Taskbar = My.Computer.Screen.Bounds.Height - My.Computer.Screen.WorkingArea.Height

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Summary_Report) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_Summary_Report.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_Summary_Report.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_Summary_Report.Show()      'แสดง

        Frm_IFS_Data.Close()
        Frm_TISI_Report.Close()
        'Frm_Summary_Report.Close()
        Frm_Double_Export_Report.Close()
        Frm_Scrap.Close()

    End Sub

    Private Sub Double_Menu_Click(sender As Object, e As EventArgs) Handles Double_Menu.Click

        'iHeight_Taskbar = My.Computer.Screen.Bounds.Height - My.Computer.Screen.WorkingArea.Height

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Double_Export_Report) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_Double_Export_Report.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_Double_Export_Report.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_Double_Export_Report.Show()

        Frm_IFS_Data.Close()
        Frm_TISI_Report.Close()
        Frm_Summary_Report.Close()
        'Frm_Double_Export_Report.Close()
        Frm_Scrap.Close()

    End Sub

    Private Sub IFS_Data_Menu_Click(sender As Object, e As EventArgs) Handles IFS_Data_Menu.Click

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_IFS_Data) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_IFS_Data.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_IFS_Data.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_IFS_Data.Show()

        'Frm_IFS_Data.Close()
        Frm_TISI_Report.Close()
        Frm_Summary_Report.Close()
        Frm_Double_Export_Report.Close()
        Frm_Scrap.Close()

    End Sub


    Private Sub Frm_Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub
End Class

