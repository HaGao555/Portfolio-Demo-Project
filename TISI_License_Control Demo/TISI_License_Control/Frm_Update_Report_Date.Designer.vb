<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Update_Report_Date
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Update_Report_Date))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Chk_Report_Date = New System.Windows.Forms.CheckBox()
        Me.txt_Report_Date = New System.Windows.Forms.DateTimePicker()
        Me.btn_add = New System.Windows.Forms.Button()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.Chk_Report_Date)
        Me.GroupBox2.Controls.Add(Me.txt_Report_Date)
        Me.GroupBox2.Location = New System.Drawing.Point(62, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox2.TabIndex = 718
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = " "
        '
        'Chk_Report_Date
        '
        Me.Chk_Report_Date.AutoSize = True
        Me.Chk_Report_Date.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Report_Date.Name = "Chk_Report_Date"
        Me.Chk_Report_Date.Size = New System.Drawing.Size(84, 17)
        Me.Chk_Report_Date.TabIndex = 533
        Me.Chk_Report_Date.Text = "Report Date"
        Me.Chk_Report_Date.UseVisualStyleBackColor = True
        '
        'txt_Report_Date
        '
        Me.txt_Report_Date.CustomFormat = "yyyy/MM/dd"
        Me.txt_Report_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Report_Date.Location = New System.Drawing.Point(10, 20)
        Me.txt_Report_Date.Name = "txt_Report_Date"
        Me.txt_Report_Date.Size = New System.Drawing.Size(132, 20)
        Me.txt_Report_Date.TabIndex = 531
        Me.txt_Report_Date.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'btn_add
        '
        Me.btn_add.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_add.BackColor = System.Drawing.Color.LightGray
        Me.btn_add.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_add.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_add.ForeColor = System.Drawing.Color.DarkGreen
        Me.btn_add.Image = CType(resources.GetObject("btn_add.Image"), System.Drawing.Image)
        Me.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_add.Location = New System.Drawing.Point(101, 79)
        Me.btn_add.Name = "btn_add"
        Me.btn_add.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_add.Size = New System.Drawing.Size(75, 31)
        Me.btn_add.TabIndex = 719
        Me.btn_add.Text = "SAVE"
        Me.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_add.UseVisualStyleBackColor = False
        '
        'Frm_Update_Report_Date
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(282, 122)
        Me.Controls.Add(Me.btn_add)
        Me.Controls.Add(Me.GroupBox2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Update_Report_Date"
        Me.Text = "Update Report Date"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Chk_Report_Date As CheckBox
    Friend WithEvents txt_Report_Date As DateTimePicker
    Friend WithEvents btn_add As Button
End Class
