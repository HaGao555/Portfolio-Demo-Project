<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Login))
        Me.txt_EmpNo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_Password = New System.Windows.Forms.TextBox()
        Me.Btn_Login = New System.Windows.Forms.Button()
        Me.LOGO_Login = New System.Windows.Forms.PictureBox()
        Me.Btn_Exit = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.LOGO_Login, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txt_EmpNo
        '
        Me.txt_EmpNo.Font = New System.Drawing.Font("Arial Unicode MS", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_EmpNo.Location = New System.Drawing.Point(286, 85)
        Me.txt_EmpNo.Name = "txt_EmpNo"
        Me.txt_EmpNo.Size = New System.Drawing.Size(238, 33)
        Me.txt_EmpNo.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(282, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(97, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "รหัสพนักงาน :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(282, 133)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(70, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "รหัสผ่าน :"
        '
        'txt_Password
        '
        Me.txt_Password.Font = New System.Drawing.Font("Arial Unicode MS", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_Password.Location = New System.Drawing.Point(286, 156)
        Me.txt_Password.Name = "txt_Password"
        Me.txt_Password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txt_Password.Size = New System.Drawing.Size(238, 33)
        Me.txt_Password.TabIndex = 3
        '
        'Btn_Login
        '
        Me.Btn_Login.BackColor = System.Drawing.Color.LightCoral
        Me.Btn_Login.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.Btn_Login.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Login.ForeColor = System.Drawing.Color.White
        Me.Btn_Login.Location = New System.Drawing.Point(350, 205)
        Me.Btn_Login.Name = "Btn_Login"
        Me.Btn_Login.Size = New System.Drawing.Size(102, 35)
        Me.Btn_Login.TabIndex = 6
        Me.Btn_Login.Text = "เข้าสู่ระบบ"
        Me.Btn_Login.UseVisualStyleBackColor = False
        '
        'LOGO_Login
        '
        Me.LOGO_Login.Image = CType(resources.GetObject("LOGO_Login.Image"), System.Drawing.Image)
        Me.LOGO_Login.Location = New System.Drawing.Point(27, 43)
        Me.LOGO_Login.Name = "LOGO_Login"
        Me.LOGO_Login.Size = New System.Drawing.Size(216, 217)
        Me.LOGO_Login.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.LOGO_Login.TabIndex = 13
        Me.LOGO_Login.TabStop = False
        '
        'Btn_Exit
        '
        Me.Btn_Exit.BackColor = System.Drawing.Color.LightCoral
        Me.Btn_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.Btn_Exit.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Exit.ForeColor = System.Drawing.Color.White
        Me.Btn_Exit.Location = New System.Drawing.Point(458, 205)
        Me.Btn_Exit.Name = "Btn_Exit"
        Me.Btn_Exit.Size = New System.Drawing.Size(66, 35)
        Me.Btn_Exit.TabIndex = 14
        Me.Btn_Exit.Text = "ออก"
        Me.Btn_Exit.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Unicode MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Blue
        Me.Label2.Location = New System.Drawing.Point(461, 290)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 15)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Version : 12.4.11.24"
        '
        'Frm_Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MistyRose
        Me.ClientSize = New System.Drawing.Size(568, 314)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Btn_Exit)
        Me.Controls.Add(Me.LOGO_Login)
        Me.Controls.Add(Me.Btn_Login)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_Password)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_EmpNo)
        Me.Font = New System.Drawing.Font("Arial Unicode MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(584, 353)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(584, 353)
        Me.Name = "Frm_Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FTA"
        CType(Me.LOGO_Login, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_EmpNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_Password As TextBox
    Friend WithEvents Btn_Login As Button
    Friend WithEvents LOGO_Login As PictureBox
    Friend WithEvents Btn_Exit As Button
    Friend WithEvents Label2 As Label
End Class
