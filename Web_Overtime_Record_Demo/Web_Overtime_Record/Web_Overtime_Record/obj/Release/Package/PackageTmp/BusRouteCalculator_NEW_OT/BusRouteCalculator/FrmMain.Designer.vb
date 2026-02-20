<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMain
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnCal = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.datePicker = New System.Windows.Forms.DateTimePicker()
        Me.btnFood = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("OCR A Extended", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.MediumBlue
        Me.lblTitle.Location = New System.Drawing.Point(85, 29)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.lblTitle.Size = New System.Drawing.Size(353, 29)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Bus Ruote Calculator"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'btnCal
        '
        Me.btnCal.BackColor = System.Drawing.Color.Salmon
        Me.btnCal.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCal.ForeColor = System.Drawing.Color.Honeydew
        Me.btnCal.Location = New System.Drawing.Point(107, 124)
        Me.btnCal.Name = "btnCal"
        Me.btnCal.Size = New System.Drawing.Size(130, 44)
        Me.btnCal.TabIndex = 1
        Me.btnCal.Text = "Bus calculate"
        Me.btnCal.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.LimeGreen
        Me.btnExit.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(452, 178)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(61, 33)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'datePicker
        '
        Me.datePicker.Location = New System.Drawing.Point(107, 80)
        Me.datePicker.Name = "datePicker"
        Me.datePicker.Size = New System.Drawing.Size(294, 20)
        Me.datePicker.TabIndex = 3
        '
        'btnFood
        '
        Me.btnFood.BackColor = System.Drawing.Color.LightCoral
        Me.btnFood.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFood.ForeColor = System.Drawing.Color.Honeydew
        Me.btnFood.Location = New System.Drawing.Point(259, 124)
        Me.btnFood.Name = "btnFood"
        Me.btnFood.Size = New System.Drawing.Size(142, 44)
        Me.btnFood.TabIndex = 4
        Me.btnFood.Text = "Food calculate"
        Me.btnFood.UseVisualStyleBackColor = False
        '
        'FrmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(523, 218)
        Me.Controls.Add(Me.btnFood)
        Me.Controls.Add(Me.datePicker)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnCal)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "FrmMain"
        Me.Text = "Bus Route Calculator Application (Version : OT NEW)"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents btnCal As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents datePicker As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnFood As System.Windows.Forms.Button

End Class
