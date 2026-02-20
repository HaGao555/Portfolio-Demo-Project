<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Mix_Pallet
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Mix_Pallet))
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_main_pallet = New System.Windows.Forms.TextBox()
        Me.btn_mix_pallet = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(262, 160)
        Me.Label3.TabIndex = 85
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(25, 20)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(104, 23)
        Me.Label2.TabIndex = 86
        Me.Label2.Text = "Mix Pallet"
        '
        'txt_main_pallet
        '
        Me.txt_main_pallet.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_main_pallet.Location = New System.Drawing.Point(29, 55)
        Me.txt_main_pallet.Name = "txt_main_pallet"
        Me.txt_main_pallet.Size = New System.Drawing.Size(224, 36)
        Me.txt_main_pallet.TabIndex = 87
        '
        'btn_mix_pallet
        '
        Me.btn_mix_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_mix_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_mix_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_mix_pallet.Location = New System.Drawing.Point(149, 112)
        Me.btn_mix_pallet.Name = "btn_mix_pallet"
        Me.btn_mix_pallet.Size = New System.Drawing.Size(104, 32)
        Me.btn_mix_pallet.TabIndex = 113
        Me.btn_mix_pallet.Text = "OK"
        Me.btn_mix_pallet.UseVisualStyleBackColor = True
        '
        'Frm_Mix_Pallet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(286, 178)
        Me.Controls.Add(Me.btn_mix_pallet)
        Me.Controls.Add(Me.txt_main_pallet)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Mix_Pallet"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Mix Pallet"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_main_pallet As TextBox
    Friend WithEvents btn_mix_pallet As Button
End Class
