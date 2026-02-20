<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_IFS_Data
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_IFS_Data))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_To = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_To = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_From = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_From = New System.Windows.Forms.DateTimePicker()
        Me.txt_Part_No = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.all_input_box = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.Btn_Calculate = New System.Windows.Forms.Button()
        Me.Btn_Import = New System.Windows.Forms.Button()
        Me.Btn_Export_Excel = New System.Windows.Forms.Button()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.btn_Reload = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txt_INVOICE_TYPE = New System.Windows.Forms.ComboBox()
        Me.txt_TRANSACTION_ID = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_INVOICE_NO = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox3.Controls.Add(Me.Chk_Dated_To)
        Me.GroupBox3.Controls.Add(Me.txt_Dated_To)
        Me.GroupBox3.Location = New System.Drawing.Point(293, 42)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox3.TabIndex = 719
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
        Me.GroupBox1.Location = New System.Drawing.Point(145, 42)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox1.TabIndex = 718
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
        'txt_Part_No
        '
        Me.txt_Part_No.Location = New System.Drawing.Point(20, 62)
        Me.txt_Part_No.Name = "txt_Part_No"
        Me.txt_Part_No.Size = New System.Drawing.Size(117, 20)
        Me.txt_Part_No.TabIndex = 715
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(17, 44)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 20)
        Me.Label3.TabIndex = 716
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
        Me.Label13.Location = New System.Drawing.Point(0, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(1269, 29)
        Me.Label13.TabIndex = 714
        Me.Label13.Text = "IFS Data"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'all_input_box
        '
        Me.all_input_box.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.all_input_box.BackColor = System.Drawing.SystemColors.ControlLight
        Me.all_input_box.Location = New System.Drawing.Point(12, 39)
        Me.all_input_box.Name = "all_input_box"
        Me.all_input_box.Size = New System.Drawing.Size(1241, 51)
        Me.all_input_box.TabIndex = 713
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label1.Location = New System.Drawing.Point(12, 98)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1241, 51)
        Me.Label1.TabIndex = 726
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(508, 378)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(245, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 728
        Me.ProgressBar_DGV_Header.Visible = False
        '
        'DG_Master
        '
        Me.DG_Master.AllowUserToAddRows = False
        Me.DG_Master.AllowUserToDeleteRows = False
        Me.DG_Master.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black
        Me.DG_Master.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.DG_Master.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DG_Master.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.DG_Master.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DG_Master.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.LightGray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(0, 1, 0, 1)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.DG_Master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DG_Master.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DG_Master.DefaultCellStyle = DataGridViewCellStyle3
        Me.DG_Master.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DG_Master.EnableHeadersVisualStyles = False
        Me.DG_Master.GridColor = System.Drawing.Color.Gainsboro
        Me.DG_Master.Location = New System.Drawing.Point(11, 158)
        Me.DG_Master.Name = "DG_Master"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DG_Master.RowHeadersVisible = False
        Me.DG_Master.RowHeadersWidth = 50
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DG_Master.RowsDefaultCellStyle = DataGridViewCellStyle5
        Me.DG_Master.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DG_Master.Size = New System.Drawing.Size(1241, 494)
        Me.DG_Master.TabIndex = 727
        '
        'Btn_Calculate
        '
        Me.Btn_Calculate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Calculate.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Calculate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Calculate.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Calculate.Image = CType(resources.GetObject("Btn_Calculate.Image"), System.Drawing.Image)
        Me.Btn_Calculate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Calculate.Location = New System.Drawing.Point(869, 108)
        Me.Btn_Calculate.Name = "Btn_Calculate"
        Me.Btn_Calculate.Padding = New System.Windows.Forms.Padding(4, 0, 0, 0)
        Me.Btn_Calculate.Size = New System.Drawing.Size(111, 31)
        Me.Btn_Calculate.TabIndex = 729
        Me.Btn_Calculate.Text = "CALCULATE"
        Me.Btn_Calculate.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_Calculate.UseVisualStyleBackColor = False
        '
        'Btn_Import
        '
        Me.Btn_Import.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Import.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Import.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Import.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Import.Image = CType(resources.GetObject("Btn_Import.Image"), System.Drawing.Image)
        Me.Btn_Import.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Import.Location = New System.Drawing.Point(986, 108)
        Me.Btn_Import.Name = "Btn_Import"
        Me.Btn_Import.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Import.Size = New System.Drawing.Size(157, 31)
        Me.Btn_Import.TabIndex = 724
        Me.Btn_Import.Text = "      IMPORT IFS DATA"
        Me.Btn_Import.UseVisualStyleBackColor = False
        '
        'Btn_Export_Excel
        '
        Me.Btn_Export_Excel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Export_Excel.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Export_Excel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Export_Excel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Export_Excel.Image = CType(resources.GetObject("Btn_Export_Excel.Image"), System.Drawing.Image)
        Me.Btn_Export_Excel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export_Excel.Location = New System.Drawing.Point(1149, 108)
        Me.Btn_Export_Excel.Name = "Btn_Export_Excel"
        Me.Btn_Export_Excel.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Export_Excel.Size = New System.Drawing.Size(93, 31)
        Me.Btn_Export_Excel.TabIndex = 723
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
        Me.Btn_Search.Location = New System.Drawing.Point(20, 108)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 722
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
        Me.btn_Reload.Location = New System.Drawing.Point(117, 108)
        Me.btn_Reload.Name = "btn_Reload"
        Me.btn_Reload.Size = New System.Drawing.Size(91, 31)
        Me.btn_Reload.TabIndex = 721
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
        Me.Btn_Reset.Location = New System.Drawing.Point(214, 108)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Reset.Size = New System.Drawing.Size(87, 31)
        Me.Btn_Reset.TabIndex = 720
        Me.Btn_Reset.Text = "       RESET"
        Me.Btn_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label11.Location = New System.Drawing.Point(450, 44)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(87, 20)
        Me.Label11.TabIndex = 731
        Me.Label11.Text = "Invoice Type"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_INVOICE_TYPE
        '
        Me.txt_INVOICE_TYPE.FormattingEnabled = True
        Me.txt_INVOICE_TYPE.Items.AddRange(New Object() {" ", "Import", "Export"})
        Me.txt_INVOICE_TYPE.Location = New System.Drawing.Point(453, 62)
        Me.txt_INVOICE_TYPE.Name = "txt_INVOICE_TYPE"
        Me.txt_INVOICE_TYPE.Size = New System.Drawing.Size(121, 21)
        Me.txt_INVOICE_TYPE.TabIndex = 732
        '
        'txt_TRANSACTION_ID
        '
        Me.txt_TRANSACTION_ID.Location = New System.Drawing.Point(580, 62)
        Me.txt_TRANSACTION_ID.Name = "txt_TRANSACTION_ID"
        Me.txt_TRANSACTION_ID.Size = New System.Drawing.Size(129, 20)
        Me.txt_TRANSACTION_ID.TabIndex = 733
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label10.Location = New System.Drawing.Point(577, 44)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 20)
        Me.Label10.TabIndex = 734
        Me.Label10.Text = "TransactioID"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_INVOICE_NO
        '
        Me.txt_INVOICE_NO.Location = New System.Drawing.Point(715, 62)
        Me.txt_INVOICE_NO.Name = "txt_INVOICE_NO"
        Me.txt_INVOICE_NO.Size = New System.Drawing.Size(209, 20)
        Me.txt_INVOICE_NO.TabIndex = 735
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label12.Location = New System.Drawing.Point(712, 44)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(151, 20)
        Me.Label12.TabIndex = 736
        Me.Label12.Text = "Invoice No"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "delete_icon.ico")
        '
        'Frm_IFS_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 664)
        Me.ControlBox = False
        Me.Controls.Add(Me.txt_INVOICE_NO)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txt_TRANSACTION_ID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txt_INVOICE_TYPE)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Btn_Calculate)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.DG_Master)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Btn_Import)
        Me.Controls.Add(Me.Btn_Export_Excel)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.btn_Reload)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.txt_Part_No)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.all_input_box)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_IFS_Data"
        Me.Text = "IFS Data"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Chk_Dated_To As CheckBox
    Friend WithEvents txt_Dated_To As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Chk_Dated_From As CheckBox
    Friend WithEvents txt_Dated_From As DateTimePicker
    Friend WithEvents Btn_Import As Button
    Friend WithEvents Btn_Export_Excel As Button
    Friend WithEvents Btn_Search As Button
    Friend WithEvents btn_Reload As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents txt_Part_No As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents all_input_box As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents Btn_Calculate As Button
    Friend WithEvents Label11 As Label
    Friend WithEvents txt_INVOICE_TYPE As ComboBox
    Friend WithEvents txt_TRANSACTION_ID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_INVOICE_NO As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents ImageList1 As ImageList
End Class
