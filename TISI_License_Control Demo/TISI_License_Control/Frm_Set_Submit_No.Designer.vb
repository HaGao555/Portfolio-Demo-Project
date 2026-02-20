<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Set_Submit_No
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Set_Submit_No))
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txt_INVOICE_NO = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_PART_NO = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_TRANSACTION_ID = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Chk_Tisi_Submit_Date = New System.Windows.Forms.CheckBox()
        Me.txt_TISI_SUBMIT_DATE = New System.Windows.Forms.DateTimePicker()
        Me.txt_TISI_LICENSE_NO = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_TISI_SUBMIT_NO = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label21
        '
        Me.Label21.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label21.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label21.Location = New System.Drawing.Point(12, 9)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(552, 137)
        Me.Label21.TabIndex = 731
        '
        'txt_INVOICE_NO
        '
        Me.txt_INVOICE_NO.Enabled = False
        Me.txt_INVOICE_NO.Location = New System.Drawing.Point(26, 35)
        Me.txt_INVOICE_NO.Name = "txt_INVOICE_NO"
        Me.txt_INVOICE_NO.Size = New System.Drawing.Size(117, 20)
        Me.txt_INVOICE_NO.TabIndex = 732
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(23, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 20)
        Me.Label3.TabIndex = 733
        Me.Label3.Text = "Invoice No"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_PART_NO
        '
        Me.txt_PART_NO.Enabled = False
        Me.txt_PART_NO.Location = New System.Drawing.Point(149, 35)
        Me.txt_PART_NO.Name = "txt_PART_NO"
        Me.txt_PART_NO.Size = New System.Drawing.Size(117, 20)
        Me.txt_PART_NO.TabIndex = 734
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label1.Location = New System.Drawing.Point(146, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 20)
        Me.Label1.TabIndex = 735
        Me.Label1.Text = "Part No"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_TRANSACTION_ID
        '
        Me.txt_TRANSACTION_ID.Enabled = False
        Me.txt_TRANSACTION_ID.Location = New System.Drawing.Point(272, 35)
        Me.txt_TRANSACTION_ID.Name = "txt_TRANSACTION_ID"
        Me.txt_TRANSACTION_ID.Size = New System.Drawing.Size(129, 20)
        Me.txt_TRANSACTION_ID.TabIndex = 736
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label10.Location = New System.Drawing.Point(269, 17)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 20)
        Me.Label10.TabIndex = 737
        Me.Label10.Text = "TransactioID"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox1.Controls.Add(Me.Chk_Tisi_Submit_Date)
        Me.GroupBox1.Controls.Add(Me.txt_TISI_SUBMIT_DATE)
        Me.GroupBox1.Location = New System.Drawing.Point(390, 74)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox1.TabIndex = 738
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = " "
        '
        'Chk_Tisi_Submit_Date
        '
        Me.Chk_Tisi_Submit_Date.AutoSize = True
        Me.Chk_Tisi_Submit_Date.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Tisi_Submit_Date.Name = "Chk_Tisi_Submit_Date"
        Me.Chk_Tisi_Submit_Date.Size = New System.Drawing.Size(103, 17)
        Me.Chk_Tisi_Submit_Date.TabIndex = 533
        Me.Chk_Tisi_Submit_Date.Text = "Tisi Submit Date"
        Me.Chk_Tisi_Submit_Date.UseVisualStyleBackColor = True
        '
        'txt_TISI_SUBMIT_DATE
        '
        Me.txt_TISI_SUBMIT_DATE.CustomFormat = "yyyy/MM/dd"
        Me.txt_TISI_SUBMIT_DATE.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_TISI_SUBMIT_DATE.Location = New System.Drawing.Point(10, 20)
        Me.txt_TISI_SUBMIT_DATE.Name = "txt_TISI_SUBMIT_DATE"
        Me.txt_TISI_SUBMIT_DATE.Size = New System.Drawing.Size(132, 20)
        Me.txt_TISI_SUBMIT_DATE.TabIndex = 531
        Me.txt_TISI_SUBMIT_DATE.Value = New Date(2024, 1, 1, 0, 0, 0, 0)
        '
        'txt_TISI_LICENSE_NO
        '
        Me.txt_TISI_LICENSE_NO.Location = New System.Drawing.Point(170, 92)
        Me.txt_TISI_LICENSE_NO.Name = "txt_TISI_LICENSE_NO"
        Me.txt_TISI_LICENSE_NO.Size = New System.Drawing.Size(214, 20)
        Me.txt_TISI_LICENSE_NO.TabIndex = 618
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Location = New System.Drawing.Point(167, 74)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 20)
        Me.Label2.TabIndex = 619
        Me.Label2.Text = "Tisi License No"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_TISI_SUBMIT_NO
        '
        Me.txt_TISI_SUBMIT_NO.Location = New System.Drawing.Point(26, 92)
        Me.txt_TISI_SUBMIT_NO.Name = "txt_TISI_SUBMIT_NO"
        Me.txt_TISI_SUBMIT_NO.Size = New System.Drawing.Size(138, 20)
        Me.txt_TISI_SUBMIT_NO.TabIndex = 739
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label4.Location = New System.Drawing.Point(23, 74)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 20)
        Me.Label4.TabIndex = 740
        Me.Label4.Text = "Tisi Submit No"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.LightGray
        Me.btn_update.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_update.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_update.ForeColor = System.Drawing.Color.MediumBlue
        Me.btn_update.Image = CType(resources.GetObject("btn_update.Image"), System.Drawing.Image)
        Me.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_update.Location = New System.Drawing.Point(438, 24)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_update.Size = New System.Drawing.Size(94, 31)
        Me.btn_update.TabIndex = 741
        Me.btn_update.Text = "UPDATE "
        Me.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'Frm_Set_Submit_No
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(576, 157)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.txt_TISI_SUBMIT_NO)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_TISI_LICENSE_NO)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txt_TRANSACTION_ID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txt_PART_NO)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_INVOICE_NO)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label21)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(592, 196)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(592, 196)
        Me.Name = "Frm_Set_Submit_No"
        Me.ShowIcon = False
        Me.Text = "Setting Tisi Submit No"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label21 As Label
    Friend WithEvents txt_INVOICE_NO As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_PART_NO As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_TRANSACTION_ID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Chk_Tisi_Submit_Date As CheckBox
    Friend WithEvents txt_TISI_SUBMIT_DATE As DateTimePicker
    Friend WithEvents txt_TISI_LICENSE_NO As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_TISI_SUBMIT_NO As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btn_update As Button
End Class
