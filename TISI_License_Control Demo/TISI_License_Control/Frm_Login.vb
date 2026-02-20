Imports System.Data.OleDb

Public Class Frm_Login

    '------------------------------ VARIABLE -------------------------------'
    Dim OLEDB_Conn_Login As OleDbConnection
    Dim OLEDB_Comm_Login As OleDbCommand
    Dim OLEDB_Dr_Login As OleDbDataReader
    '-----------------------------------------------------------------------'
    '----------------------------- LOAD FUNCTION ---------------------------'
    Private Sub Frm_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LOGO_Login.Cursor = Cursors.Hand
        Btn_Login.Cursor = Cursors.Hand
        Btn_Exit.Cursor = Cursors.Hand
    End Sub
    '-----------------------------------------------------------------------'
    '----------------------------- EVENT BUTTON ----------------------------'
    Private Sub LOGO_Login_Click(sender As Object, e As EventArgs) Handles LOGO_Login.Click
        ' Open the URL in the default web browser
        Process.Start("https://www.tisi.go.th/")
    End Sub
    Private Sub Btn_Login_Click(sender As Object, e As EventArgs) Handles Btn_Login.Click, Btn_Login.Enter
        Call Check_Login()

        If txt_EmpNo.Text = "" Then
            txt_EmpNo.Focus()
            txt_EmpNo.SelectAll()
        Else
            txt_Password.Focus()
            txt_Password.SelectAll()
        End If

    End Sub
    Private Sub txt_Password_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_Password.KeyPress

        If e.KeyChar = ChrW(13) Then
            Call Check_Login()

            If txt_EmpNo.Text = "" Then
                txt_EmpNo.Focus()
                txt_EmpNo.SelectAll()
            Else
                txt_Password.Focus()
                txt_Password.SelectAll()
            End If

        End If

    End Sub

    Private Sub txt_EmpNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_EmpNo.KeyPress

        If e.KeyChar = ChrW(13) Then
            Call Check_Login()

            If txt_EmpNo.Text = "" Then
                txt_EmpNo.Focus()
                txt_EmpNo.SelectAll()
            Else
                txt_Password.Focus()
                txt_Password.SelectAll()
            End If

        End If

    End Sub

    Private Sub Btn_Exit_Click(sender As Object, e As EventArgs) Handles Btn_Exit.Click
        Me.Close()
    End Sub
    '------------------------------------------------------------------------'

    '------------------------------- FUNCTION -------------------------------'
    Private Sub Check_Login()

        Frm_Main.Show()
        Me.Hide()

    End Sub
    '------------------------------------------------------------------------'



End Class
