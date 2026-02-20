<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Set_CEN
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Set_CEN))
        Me.txt_INVOICE_NO = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_CUSTOMS_ENTRY_NO = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txt_INVOICE_NO
        '
        Me.txt_INVOICE_NO.Enabled = False
        Me.txt_INVOICE_NO.Location = New System.Drawing.Point(29, 36)
        Me.txt_INVOICE_NO.Name = "txt_INVOICE_NO"
        Me.txt_INVOICE_NO.Size = New System.Drawing.Size(117, 20)
        Me.txt_INVOICE_NO.TabIndex = 724
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(26, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 20)
        Me.Label3.TabIndex = 725
        Me.Label3.Text = "Invoice No"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_CUSTOMS_ENTRY_NO
        '
        Me.txt_CUSTOMS_ENTRY_NO.Location = New System.Drawing.Point(161, 36)
        Me.txt_CUSTOMS_ENTRY_NO.Name = "txt_CUSTOMS_ENTRY_NO"
        Me.txt_CUSTOMS_ENTRY_NO.Size = New System.Drawing.Size(167, 20)
        Me.txt_CUSTOMS_ENTRY_NO.TabIndex = 728
        '
        'Label14
        '
        Me.Label14.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label14.Location = New System.Drawing.Point(158, 18)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(100, 20)
        Me.Label14.TabIndex = 729
        Me.Label14.Text = "Customs Entry No"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label21
        '
        Me.Label21.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label21.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label21.Location = New System.Drawing.Point(12, 9)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(338, 59)
        Me.Label21.TabIndex = 730
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.LightGray
        Me.btn_update.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_update.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_update.ForeColor = System.Drawing.Color.MediumBlue
        Me.btn_update.Image = CType(resources.GetObject("btn_update.Image"), System.Drawing.Image)
        Me.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_update.Location = New System.Drawing.Point(131, 76)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_update.Size = New System.Drawing.Size(94, 31)
        Me.btn_update.TabIndex = 731
        Me.btn_update.Text = "UPDATE "
        Me.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'Frm_Set_CEN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(362, 119)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.txt_CUSTOMS_ENTRY_NO)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txt_INVOICE_NO)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label21)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Set_CEN"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Setting Customs Entry No"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_INVOICE_NO As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_CUSTOMS_ENTRY_NO As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents btn_update As Button
End Class
