<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Summary_Report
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Summary_Report))
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.txt_Part_No = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.all_input_box = New System.Windows.Forms.Label()
        Me.txt_Tisi_INVOICE_NO = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Btn_Export_Excel = New System.Windows.Forms.Button()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.btn_Reload = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_To = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_To = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_From = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_From = New System.Windows.Forms.DateTimePicker()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txt_Part_No
        '
        Me.txt_Part_No.Location = New System.Drawing.Point(249, 61)
        Me.txt_Part_No.Name = "txt_Part_No"
        Me.txt_Part_No.Size = New System.Drawing.Size(117, 20)
        Me.txt_Part_No.TabIndex = 673
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(246, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 20)
        Me.Label3.TabIndex = 674
        Me.Label3.Text = "Part No"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label13
        '
        Me.Label13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.BackColor = System.Drawing.Color.SteelBlue
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(-1, -2)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(1269, 29)
        Me.Label13.TabIndex = 668
        Me.Label13.Text = "Summary Report"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'all_input_box
        '
        Me.all_input_box.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.all_input_box.BackColor = System.Drawing.SystemColors.ControlLight
        Me.all_input_box.Location = New System.Drawing.Point(11, 37)
        Me.all_input_box.Name = "all_input_box"
        Me.all_input_box.Size = New System.Drawing.Size(1241, 54)
        Me.all_input_box.TabIndex = 667
        '
        'txt_Tisi_INVOICE_NO
        '
        Me.txt_Tisi_INVOICE_NO.Location = New System.Drawing.Point(19, 61)
        Me.txt_Tisi_INVOICE_NO.Name = "txt_Tisi_INVOICE_NO"
        Me.txt_Tisi_INVOICE_NO.Size = New System.Drawing.Size(224, 20)
        Me.txt_Tisi_INVOICE_NO.TabIndex = 700
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label4.Location = New System.Drawing.Point(16, 43)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 20)
        Me.Label4.TabIndex = 701
        Me.Label4.Text = "Invoice No"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Btn_Export_Excel
        '
        Me.Btn_Export_Excel.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Export_Excel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Export_Excel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Export_Excel.Image = CType(resources.GetObject("Btn_Export_Excel.Image"), System.Drawing.Image)
        Me.Btn_Export_Excel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export_Excel.Location = New System.Drawing.Point(999, 52)
        Me.Btn_Export_Excel.Name = "Btn_Export_Excel"
        Me.Btn_Export_Excel.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Export_Excel.Size = New System.Drawing.Size(93, 31)
        Me.Btn_Export_Excel.TabIndex = 711
        Me.Btn_Export_Excel.Text = "      EXPORT"
        Me.Btn_Export_Excel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export_Excel.UseVisualStyleBackColor = False
        '
        'Btn_Search
        '
        Me.Btn_Search.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Search.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(712, 52)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 710
        Me.Btn_Search.Text = "      SEARCH"
        Me.Btn_Search.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'btn_Reload
        '
        Me.btn_Reload.BackColor = System.Drawing.Color.LightGray
        Me.btn_Reload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_Reload.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_Reload.Image = CType(resources.GetObject("btn_Reload.Image"), System.Drawing.Image)
        Me.btn_Reload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Reload.Location = New System.Drawing.Point(902, 52)
        Me.btn_Reload.Name = "btn_Reload"
        Me.btn_Reload.Size = New System.Drawing.Size(91, 31)
        Me.btn_Reload.TabIndex = 709
        Me.btn_Reload.Text = "      RELOAD"
        Me.btn_Reload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Reload.UseVisualStyleBackColor = False
        '
        'Btn_Reset
        '
        Me.Btn_Reset.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Reset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Reset.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Reset.Image = CType(resources.GetObject("Btn_Reset.Image"), System.Drawing.Image)
        Me.Btn_Reset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.Location = New System.Drawing.Point(809, 52)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Reset.Size = New System.Drawing.Size(87, 31)
        Me.Btn_Reset.TabIndex = 708
        Me.Btn_Reset.Text = "       RESET"
        Me.Btn_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(511, 363)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(245, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 713
        Me.ProgressBar_DGV_Header.Visible = False
        '
        'DG_Master
        '
        Me.DG_Master.AllowUserToAddRows = False
        Me.DG_Master.AllowUserToDeleteRows = False
        Me.DG_Master.AllowUserToResizeRows = False
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black
        Me.DG_Master.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle11
        Me.DG_Master.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DG_Master.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.DG_Master.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DG_Master.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.LightGray
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle12.Padding = New System.Windows.Forms.Padding(0, 1, 0, 1)
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.DG_Master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DG_Master.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle13.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DG_Master.DefaultCellStyle = DataGridViewCellStyle13
        Me.DG_Master.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DG_Master.EnableHeadersVisualStyles = False
        Me.DG_Master.GridColor = System.Drawing.Color.Gainsboro
        Me.DG_Master.Location = New System.Drawing.Point(11, 97)
        Me.DG_Master.Name = "DG_Master"
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.RowHeadersDefaultCellStyle = DataGridViewCellStyle14
        Me.DG_Master.RowHeadersVisible = False
        Me.DG_Master.RowHeadersWidth = 50
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle15.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DG_Master.RowsDefaultCellStyle = DataGridViewCellStyle15
        Me.DG_Master.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DG_Master.Size = New System.Drawing.Size(1241, 558)
        Me.DG_Master.TabIndex = 712
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox3.Controls.Add(Me.Chk_Dated_To)
        Me.GroupBox3.Controls.Add(Me.txt_Dated_To)
        Me.GroupBox3.Location = New System.Drawing.Point(532, 41)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox3.TabIndex = 721
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = " "
        '
        'Chk_Dated_To
        '
        Me.Chk_Dated_To.AutoSize = True
        Me.Chk_Dated_To.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Dated_To.Name = "Chk_Dated_To"
        Me.Chk_Dated_To.Size = New System.Drawing.Size(71, 17)
        Me.Chk_Dated_To.TabIndex = 533
        Me.Chk_Dated_To.Text = "Dated To"
        Me.Chk_Dated_To.UseVisualStyleBackColor = True
        '
        'txt_Dated_To
        '
        Me.txt_Dated_To.CustomFormat = "yyyy/MM/dd"
        Me.txt_Dated_To.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Dated_To.Location = New System.Drawing.Point(10, 20)
        Me.txt_Dated_To.Name = "txt_Dated_To"
        Me.txt_Dated_To.Size = New System.Drawing.Size(132, 20)
        Me.txt_Dated_To.TabIndex = 531
        Me.txt_Dated_To.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox1.Controls.Add(Me.Chk_Dated_From)
        Me.GroupBox1.Controls.Add(Me.txt_Dated_From)
        Me.GroupBox1.Location = New System.Drawing.Point(372, 41)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox1.TabIndex = 720
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = " "
        '
        'Chk_Dated_From
        '
        Me.Chk_Dated_From.AutoSize = True
        Me.Chk_Dated_From.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Dated_From.Name = "Chk_Dated_From"
        Me.Chk_Dated_From.Size = New System.Drawing.Size(81, 17)
        Me.Chk_Dated_From.TabIndex = 533
        Me.Chk_Dated_From.Text = "Dated From"
        Me.Chk_Dated_From.UseVisualStyleBackColor = True
        '
        'txt_Dated_From
        '
        Me.txt_Dated_From.CustomFormat = "yyyy/MM/dd"
        Me.txt_Dated_From.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Dated_From.Location = New System.Drawing.Point(10, 20)
        Me.txt_Dated_From.Name = "txt_Dated_From"
        Me.txt_Dated_From.Size = New System.Drawing.Size(132, 20)
        Me.txt_Dated_From.TabIndex = 531
        Me.txt_Dated_From.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'Frm_Summary_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 664)
        Me.ControlBox = False
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.DG_Master)
        Me.Controls.Add(Me.Btn_Export_Excel)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.btn_Reload)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.txt_Tisi_INVOICE_NO)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_Part_No)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.all_input_box)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Summary_Report"
        Me.Text = "Summary Report"
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txt_Part_No As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents all_input_box As Label
    Friend WithEvents txt_Tisi_INVOICE_NO As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Btn_Export_Excel As Button
    Friend WithEvents Btn_Search As Button
    Friend WithEvents btn_Reload As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Chk_Dated_To As CheckBox
    Friend WithEvents txt_Dated_To As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Chk_Dated_From As CheckBox
    Friend WithEvents txt_Dated_From As DateTimePicker
End Class
