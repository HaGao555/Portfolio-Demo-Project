<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Export_UOM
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Export_UOM))
        Me.lbl_Remain = New System.Windows.Forms.Label()
        Me.lbl_Percen = New System.Windows.Forms.Label()
        Me.lbl_Result = New System.Windows.Forms.Label()
        Me.ProgressBar_Excel = New System.Windows.Forms.ProgressBar()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btn_Export = New System.Windows.Forms.Button()
        Me.Run_BG_Expot = New System.ComponentModel.BackgroundWorker()
        Me.SuspendLayout()
        '
        'lbl_Remain
        '
        Me.lbl_Remain.AutoSize = True
        Me.lbl_Remain.Location = New System.Drawing.Point(8, 123)
        Me.lbl_Remain.Name = "lbl_Remain"
        Me.lbl_Remain.Size = New System.Drawing.Size(59, 15)
        Me.lbl_Remain.TabIndex = 59
        Me.lbl_Remain.Text = "lbl_Remain"
        Me.lbl_Remain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Percen
        '
        Me.lbl_Percen.AutoSize = True
        Me.lbl_Percen.Location = New System.Drawing.Point(8, 98)
        Me.lbl_Percen.Name = "lbl_Percen"
        Me.lbl_Percen.Size = New System.Drawing.Size(57, 15)
        Me.lbl_Percen.TabIndex = 58
        Me.lbl_Percen.Text = "lbl_percen"
        Me.lbl_Percen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Result
        '
        Me.lbl_Result.Location = New System.Drawing.Point(426, 98)
        Me.lbl_Result.Name = "lbl_Result"
        Me.lbl_Result.Size = New System.Drawing.Size(82, 15)
        Me.lbl_Result.TabIndex = 57
        Me.lbl_Result.Text = "lbl_Result"
        Me.lbl_Result.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ProgressBar_Excel
        '
        Me.ProgressBar_Excel.Location = New System.Drawing.Point(10, 62)
        Me.ProgressBar_Excel.Name = "ProgressBar_Excel"
        Me.ProgressBar_Excel.Size = New System.Drawing.Size(494, 29)
        Me.ProgressBar_Excel.TabIndex = 56
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Arial Unicode MS", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(510, 48)
        Me.Label1.TabIndex = 60
        Me.Label1.Text = "Export Master UOM to Excel"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Btn_Export
        '
        Me.Btn_Export.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Export.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Export.Image = CType(resources.GetObject("Btn_Export.Image"), System.Drawing.Image)
        Me.Btn_Export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.Location = New System.Drawing.Point(216, 126)
        Me.Btn_Export.Name = "Btn_Export"
        Me.Btn_Export.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Export.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Export.TabIndex = 62
        Me.Btn_Export.Text = "     Export"
        Me.Btn_Export.UseVisualStyleBackColor = False
        '
        'Frm_Export_UOM
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(519, 177)
        Me.Controls.Add(Me.Btn_Export)
        Me.Controls.Add(Me.lbl_Remain)
        Me.Controls.Add(Me.lbl_Percen)
        Me.Controls.Add(Me.lbl_Result)
        Me.Controls.Add(Me.ProgressBar_Excel)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Arial Unicode MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(535, 216)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(535, 216)
        Me.Name = "Frm_Export_UOM"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Export UOM"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_Remain As Label
    Friend WithEvents lbl_Percen As Label
    Friend WithEvents lbl_Result As Label
    Friend WithEvents ProgressBar_Excel As ProgressBar
    Friend WithEvents Label1 As Label
    Friend WithEvents Btn_Export As Button
    Friend WithEvents Run_BG_Expot As System.ComponentModel.BackgroundWorker
End Class
