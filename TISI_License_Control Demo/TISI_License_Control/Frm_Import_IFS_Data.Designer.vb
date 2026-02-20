<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Import_IFS_Data
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Import_IFS_Data))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Chk_From_Date = New System.Windows.Forms.CheckBox()
        Me.txt_From_Date = New System.Windows.Forms.DateTimePicker()
        Me.Btn_Import = New System.Windows.Forms.Button()
        Me.lbl_Remain = New System.Windows.Forms.Label()
        Me.lbl_Percen = New System.Windows.Forms.Label()
        Me.lbl_Result = New System.Windows.Forms.Label()
        Me.ProgressBar_Import = New System.Windows.Forms.ProgressBar()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.Chk_From_Date)
        Me.GroupBox2.Controls.Add(Me.txt_From_Date)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 56)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox2.TabIndex = 697
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = " "
        '
        'Chk_From_Date
        '
        Me.Chk_From_Date.AutoSize = True
        Me.Chk_From_Date.Location = New System.Drawing.Point(10, 0)
        Me.Chk_From_Date.Name = "Chk_From_Date"
        Me.Chk_From_Date.Size = New System.Drawing.Size(88, 17)
        Me.Chk_From_Date.TabIndex = 533
        Me.Chk_From_Date.Text = "Month Import"
        Me.Chk_From_Date.UseVisualStyleBackColor = True
        '
        'txt_From_Date
        '
        Me.txt_From_Date.CustomFormat = "yyyy/MM"
        Me.txt_From_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_From_Date.Location = New System.Drawing.Point(10, 20)
        Me.txt_From_Date.Name = "txt_From_Date"
        Me.txt_From_Date.Size = New System.Drawing.Size(132, 20)
        Me.txt_From_Date.TabIndex = 531
        Me.txt_From_Date.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'Btn_Import
        '
        Me.Btn_Import.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Import.Location = New System.Drawing.Point(225, 187)
        Me.Btn_Import.Name = "Btn_Import"
        Me.Btn_Import.Size = New System.Drawing.Size(75, 23)
        Me.Btn_Import.TabIndex = 538
        Me.Btn_Import.Text = "Import"
        Me.Btn_Import.UseVisualStyleBackColor = True
        '
        'lbl_Remain
        '
        Me.lbl_Remain.AutoSize = True
        Me.lbl_Remain.Location = New System.Drawing.Point(9, 170)
        Me.lbl_Remain.Name = "lbl_Remain"
        Me.lbl_Remain.Size = New System.Drawing.Size(59, 13)
        Me.lbl_Remain.TabIndex = 537
        Me.lbl_Remain.Text = "lbl_Remain"
        Me.lbl_Remain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Percen
        '
        Me.lbl_Percen.AutoSize = True
        Me.lbl_Percen.Location = New System.Drawing.Point(9, 146)
        Me.lbl_Percen.Name = "lbl_Percen"
        Me.lbl_Percen.Size = New System.Drawing.Size(56, 13)
        Me.lbl_Percen.TabIndex = 536
        Me.lbl_Percen.Text = "lbl_percen"
        Me.lbl_Percen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lbl_Result
        '
        Me.lbl_Result.Location = New System.Drawing.Point(429, 146)
        Me.lbl_Result.Name = "lbl_Result"
        Me.lbl_Result.Size = New System.Drawing.Size(82, 13)
        Me.lbl_Result.TabIndex = 535
        Me.lbl_Result.Text = "lbl_Result"
        Me.lbl_Result.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ProgressBar_Import
        '
        Me.ProgressBar_Import.Location = New System.Drawing.Point(12, 110)
        Me.ProgressBar_Import.Name = "ProgressBar_Import"
        Me.ProgressBar_Import.Size = New System.Drawing.Size(494, 25)
        Me.ProgressBar_Import.TabIndex = 534
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(8, 3)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(502, 42)
        Me.Label1.TabIndex = 699
        Me.Label1.Text = "Import IFS Data"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Btn_Search
        '
        Me.Btn_Search.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Search.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Search.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(347, 73)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(159, 31)
        Me.Btn_Search.TabIndex = 700
        Me.Btn_Search.Text = "      HISTORY IMPORT"
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'Frm_Import_IFS_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(519, 222)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Btn_Import)
        Me.Controls.Add(Me.lbl_Remain)
        Me.Controls.Add(Me.lbl_Percen)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.lbl_Result)
        Me.Controls.Add(Me.ProgressBar_Import)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Import_IFS_Data"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Import IFS Data"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Chk_From_Date As CheckBox
    Friend WithEvents txt_From_Date As DateTimePicker
    Friend WithEvents Btn_Import As Button
    Friend WithEvents lbl_Remain As Label
    Friend WithEvents lbl_Percen As Label
    Friend WithEvents lbl_Result As Label
    Friend WithEvents ProgressBar_Import As ProgressBar
    Friend WithEvents Label1 As Label
    Friend WithEvents Btn_Search As Button
End Class
