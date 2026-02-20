<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Export_Scrap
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Export_Scrap))
        Me.Btn_Export = New System.Windows.Forms.Button()
        Me.lbl_Remain = New System.Windows.Forms.Label()
        Me.lbl_Percen = New System.Windows.Forms.Label()
        Me.lbl_Result = New System.Windows.Forms.Label()
        Me.ProgressBar_Excel = New System.Windows.Forms.ProgressBar()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Run_BG_Expot = New System.ComponentModel.BackgroundWorker()
        Me.SuspendLayout()
        '
        'Btn_Export
        '
        Me.Btn_Export.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Export.Location = New System.Drawing.Point(222, 120)
        Me.Btn_Export.Name = "Btn_Export"
        Me.Btn_Export.Size = New System.Drawing.Size(75, 23)
        Me.Btn_Export.TabIndex = 43
        Me.Btn_Export.Text = "Export"
        Me.Btn_Export.UseVisualStyleBackColor = True
        '
        'lbl_Remain
        '
        Me.lbl_Remain.AutoSize = True
        Me.lbl_Remain.Location = New System.Drawing.Point(8, 107)
        Me.lbl_Remain.Name = "lbl_Remain"
        Me.lbl_Remain.Size = New System.Drawing.Size(59, 13)
        Me.lbl_Remain.TabIndex = 41
        Me.lbl_Remain.Text = "lbl_Remain"
        Me.lbl_Remain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Percen
        '
        Me.lbl_Percen.AutoSize = True
        Me.lbl_Percen.Location = New System.Drawing.Point(8, 85)
        Me.lbl_Percen.Name = "lbl_Percen"
        Me.lbl_Percen.Size = New System.Drawing.Size(56, 13)
        Me.lbl_Percen.TabIndex = 40
        Me.lbl_Percen.Text = "lbl_percen"
        Me.lbl_Percen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Result
        '
        Me.lbl_Result.Location = New System.Drawing.Point(426, 85)
        Me.lbl_Result.Name = "lbl_Result"
        Me.lbl_Result.Size = New System.Drawing.Size(82, 13)
        Me.lbl_Result.TabIndex = 39
        Me.lbl_Result.Text = "lbl_Result"
        Me.lbl_Result.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ProgressBar_Excel
        '
        Me.ProgressBar_Excel.Location = New System.Drawing.Point(10, 54)
        Me.ProgressBar_Excel.Name = "ProgressBar_Excel"
        Me.ProgressBar_Excel.Size = New System.Drawing.Size(494, 25)
        Me.ProgressBar_Excel.TabIndex = 38
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(510, 42)
        Me.Label1.TabIndex = 42
        Me.Label1.Text = "Export Scrap to Excel"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Frm_Export_Scrap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(519, 153)
        Me.Controls.Add(Me.Btn_Export)
        Me.Controls.Add(Me.lbl_Remain)
        Me.Controls.Add(Me.lbl_Percen)
        Me.Controls.Add(Me.lbl_Result)
        Me.Controls.Add(Me.ProgressBar_Excel)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(535, 192)
        Me.MinimumSize = New System.Drawing.Size(535, 192)
        Me.Name = "Frm_Export_Scrap"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Export Scrap"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Btn_Export As Button
    Friend WithEvents lbl_Remain As Label
    Friend WithEvents lbl_Percen As Label
    Friend WithEvents lbl_Result As Label
    Friend WithEvents ProgressBar_Excel As ProgressBar
    Friend WithEvents Label1 As Label
    Friend WithEvents Run_BG_Expot As System.ComponentModel.BackgroundWorker
End Class
