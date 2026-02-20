Imports System.Data.OleDb

Public Class Frm_Login

    Private Sub Frm_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btn_login.Cursor = Cursors.Hand
        btn_exit.Cursor = Cursors.Hand
        lb_version.Text = ModuleVariableFixed.VersionLogin
        ModuleFunction.currentForm = New Frm_Login()
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Application.Exit()
    End Sub

    Private Sub hideAlertText(sender As Object, e As EventArgs) Handles txt_Username.Click, txt_Password.Click
        al_empno.Visible = False
        al_password.Visible = False
    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click, btn_login.Enter

        Call Login()

    End Sub

    Private Sub Login()

        ModuleFunction.Visit(New Frm_Main())
        Me.Hide()

    End Sub

    Private Function SetUserSession(ByVal pEmpno As String) As Boolean



    End Function

    Private Sub txt_Username_TextChanged(sender As Object, e As KeyPressEventArgs) Handles txt_Username.KeyPress
        If e.KeyChar = ChrW(13) Then
            Call Login()

            If txt_Username.Text = "" Then
                txt_Username.Focus()
                txt_Username.SelectAll()
            Else
                txt_Password.Focus()
                txt_Password.SelectAll()
            End If

        End If
    End Sub

    Private Sub txt_Password_TextChanged(sender As Object, e As KeyPressEventArgs) Handles txt_Password.KeyPress
        If e.KeyChar = ChrW(13) Then
            Call Login()

            If txt_Username.Text = "" Then
                txt_Username.Focus()
                txt_Username.SelectAll()
            Else
                txt_Password.Focus()
                txt_Password.SelectAll()
            End If

        End If
    End Sub

End Class
