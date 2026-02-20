<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Call_Model_Form_IFS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Call_Model_Form_IFS))
        Me.dg_model_ifs = New System.Windows.Forms.DataGridView()
        Me.pb_model_ifs = New System.Windows.Forms.ProgressBar()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_model_no = New System.Windows.Forms.TextBox()
        Me.btn_ifs = New System.Windows.Forms.Button()
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dg_model_ifs
        '
        Me.dg_model_ifs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_model_ifs.Location = New System.Drawing.Point(12, 47)
        Me.dg_model_ifs.Name = "dg_model_ifs"
        Me.dg_model_ifs.Size = New System.Drawing.Size(647, 391)
        Me.dg_model_ifs.TabIndex = 0
        '
        'pb_model_ifs
        '
        Me.pb_model_ifs.Location = New System.Drawing.Point(219, 230)
        Me.pb_model_ifs.Name = "pb_model_ifs"
        Me.pb_model_ifs.Size = New System.Drawing.Size(240, 23)
        Me.pb_model_ifs.TabIndex = 1
        Me.pb_model_ifs.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 17)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Model No : "
        '
        'txt_model_no
        '
        Me.txt_model_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_model_no.Location = New System.Drawing.Point(92, 14)
        Me.txt_model_no.Name = "txt_model_no"
        Me.txt_model_no.Size = New System.Drawing.Size(160, 24)
        Me.txt_model_no.TabIndex = 2
        '
        'btn_ifs
        '
        Me.btn_ifs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_ifs.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_ifs.Image = CType(resources.GetObject("btn_ifs.Image"), System.Drawing.Image)
        Me.btn_ifs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_ifs.Location = New System.Drawing.Point(258, 9)
        Me.btn_ifs.Name = "btn_ifs"
        Me.btn_ifs.Size = New System.Drawing.Size(79, 32)
        Me.btn_ifs.TabIndex = 9
        Me.btn_ifs.Text = "       Find"
        Me.btn_ifs.UseVisualStyleBackColor = True
        '
        'Frm_Call_Model_Form_IFS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(671, 450)
        Me.Controls.Add(Me.btn_ifs)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_model_no)
        Me.Controls.Add(Me.pb_model_ifs)
        Me.Controls.Add(Me.dg_model_ifs)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Frm_Call_Model_Form_IFS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Model Form IFS"
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dg_model_ifs As DataGridView
    Friend WithEvents pb_model_ifs As ProgressBar
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_model_no As TextBox
    Friend WithEvents btn_ifs As Button
End Class
