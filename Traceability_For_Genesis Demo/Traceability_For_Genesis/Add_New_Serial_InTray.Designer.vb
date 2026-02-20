<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Add_New_Serial_InTray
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Add_New_Serial_InTray))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_serial_no = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txt_pallet = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_work_order = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_tray_no = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_insert_serial = New System.Windows.Forms.Button()
        Me.txt_model_no = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 3)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 16)
        Me.Label2.TabIndex = 81
        Me.Label2.Text = "Model Detail"
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(695, 135)
        Me.Label3.TabIndex = 82
        '
        'txt_serial_no
        '
        Me.txt_serial_no.Enabled = False
        Me.txt_serial_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_serial_no.Location = New System.Drawing.Point(425, 66)
        Me.txt_serial_no.Name = "txt_serial_no"
        Me.txt_serial_no.Size = New System.Drawing.Size(265, 24)
        Me.txt_serial_no.TabIndex = 116
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(342, 69)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(77, 16)
        Me.Label17.TabIndex = 115
        Me.Label17.Text = "Serial No : "
        '
        'txt_pallet
        '
        Me.txt_pallet.Enabled = False
        Me.txt_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet.Location = New System.Drawing.Point(124, 66)
        Me.txt_pallet.Name = "txt_pallet"
        Me.txt_pallet.Size = New System.Drawing.Size(212, 24)
        Me.txt_pallet.TabIndex = 114
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(61, 69)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(57, 16)
        Me.Label9.TabIndex = 113
        Me.Label9.Text = "Pallet : "
        '
        'txt_work_order
        '
        Me.txt_work_order.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_work_order.Location = New System.Drawing.Point(124, 32)
        Me.txt_work_order.Name = "txt_work_order"
        Me.txt_work_order.Size = New System.Drawing.Size(212, 24)
        Me.txt_work_order.TabIndex = 110
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(22, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 16)
        Me.Label5.TabIndex = 109
        Me.Label5.Text = "Work Order : "
        '
        'txt_tray_no
        '
        Me.txt_tray_no.Enabled = False
        Me.txt_tray_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray_no.Location = New System.Drawing.Point(615, 32)
        Me.txt_tray_no.Name = "txt_tray_no"
        Me.txt_tray_no.Size = New System.Drawing.Size(75, 24)
        Me.txt_tray_no.TabIndex = 118
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(559, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(50, 16)
        Me.Label1.TabIndex = 117
        Me.Label1.Text = "Tray : "
        '
        'btn_insert_serial
        '
        Me.btn_insert_serial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_insert_serial.Enabled = False
        Me.btn_insert_serial.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_insert_serial.Image = CType(resources.GetObject("btn_insert_serial.Image"), System.Drawing.Image)
        Me.btn_insert_serial.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_insert_serial.Location = New System.Drawing.Point(564, 96)
        Me.btn_insert_serial.Name = "btn_insert_serial"
        Me.btn_insert_serial.Size = New System.Drawing.Size(126, 32)
        Me.btn_insert_serial.TabIndex = 125
        Me.btn_insert_serial.Text = "       Save Insert"
        Me.btn_insert_serial.UseVisualStyleBackColor = True
        '
        'txt_model_no
        '
        Me.txt_model_no.Enabled = False
        Me.txt_model_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_model_no.Location = New System.Drawing.Point(411, 32)
        Me.txt_model_no.Name = "txt_model_no"
        Me.txt_model_no.Size = New System.Drawing.Size(142, 24)
        Me.txt_model_no.TabIndex = 127
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(342, 35)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 16)
        Me.Label4.TabIndex = 126
        Me.Label4.Text = "Model  : "
        '
        'Add_New_Serial_InTray
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(719, 153)
        Me.Controls.Add(Me.txt_model_no)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btn_insert_serial)
        Me.Controls.Add(Me.txt_tray_no)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_serial_no)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txt_pallet)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txt_work_order)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Add_New_Serial_InTray"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Add New Serial"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_serial_no As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txt_pallet As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_work_order As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_tray_no As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_insert_serial As Button
    Friend WithEvents txt_model_no As TextBox
    Friend WithEvents Label4 As Label
End Class
