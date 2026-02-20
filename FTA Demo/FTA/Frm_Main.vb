Imports System.ComponentModel

Public Class Frm_Main

    Private Sub Frm_Main_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub

    Private Sub Frm_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_FTA_Calculate) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_FTA_Calculate.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_FTA_Calculate.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_FTA_Calculate.Show()

    End Sub

    Private Sub Menu_Unit_Meas_Click(sender As Object, e As EventArgs) Handles Menu_Unit_Meas.Click
        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Master_UOM) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_Master_UOM.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_Master_UOM.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_Master_UOM.Show()

        'Frm_IFS_Data.Close()
        'Frm_TISI_Report.Close()
        'Frm_Summary_Report.Close()
        'Frm_Double_Export_Report.Close()
        'Frm_Scrap.Close()
    End Sub

    Private Sub FTACaculeteToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FTACaculeteToolStripMenuItem.Click

        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_FTA_Calculate) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_FTA_Calculate.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_FTA_Calculate.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_FTA_Calculate.Show()

    End Sub

    Private Sub VenderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VenderToolStripMenuItem.Click
        Dim frm As Form
        For Each frm In Me.MdiChildren
            If (TypeOf frm Is Frm_Master_Vender) Then
                frm.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
                frm.Activate() ' ---- ถ้าพบ สั่ง Activate เพื่อให้วินโดว์นั้นแสดงขึ้นมาอยู่ข้างบนสุด
                Exit Sub
            End If
        Next

        Frm_Master_Vender.MdiParent = Me       'กำหนด test(Child Form ) มี Parent เป็น From ปัจจุบัน
        'Frm_Shortage_Procurement.MaximumSize = Screen.FromRectangle(Frm_Shortage_Procurement.Bounds).WorkingArea.Size
        Frm_Master_Vender.WindowState = FormWindowState.Maximized       '  ให้เปิดเต็มจอ
        Frm_Master_Vender.Show()
    End Sub

    Private Sub DateFormatToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DateFormatToolStripMenuItem.Click

        Frm_Master_Date_Format.Dispose()
        Frm_Master_Date_Format.ShowDialog()

    End Sub

    Private Sub ConvertFTADataToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConvertFTADataToolStripMenuItem.Click

        Frm_Convert_Excel_File.Dispose()
        Frm_Convert_Excel_File.ShowDialog()

    End Sub





    '<------------------------------------------------------------------------------------------>










End Class