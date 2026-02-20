<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_TISI_Report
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
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_TISI_Report))
        Me.Label13 = New System.Windows.Forms.Label()
        Me.all_input_box = New System.Windows.Forms.Label()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Btn_Import = New System.Windows.Forms.Button()
        Me.Btn_Export_Excel = New System.Windows.Forms.Button()
        Me.btn_Reload = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_add = New System.Windows.Forms.Button()
        Me.Timer_Load_DG = New System.Windows.Forms.Timer(Me.components)
        Me.btn_update = New System.Windows.Forms.Button()
        Me.btn_delete = New System.Windows.Forms.Button()
        Me.Btn_Back = New System.Windows.Forms.Button()
        Me.txt_Report_Name = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_To = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_To = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_From = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_From = New System.Windows.Forms.DateTimePicker()
        Me.txt_Part_No = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_TISI_SUBMIT_NO = New System.Windows.Forms.TextBox()
        Me.TI = New System.Windows.Forms.Label()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.Chk_Edit = New System.Windows.Forms.CheckBox()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label13
        '
        Me.Label13.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label13.BackColor = System.Drawing.Color.SteelBlue
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(-1, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(1269, 29)
        Me.Label13.TabIndex = 668
        Me.Label13.Text = "TISI Report"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'all_input_box
        '
        Me.all_input_box.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.all_input_box.BackColor = System.Drawing.SystemColors.ControlLight
        Me.all_input_box.Location = New System.Drawing.Point(11, 39)
        Me.all_input_box.Name = "all_input_box"
        Me.all_input_box.Size = New System.Drawing.Size(1241, 51)
        Me.all_input_box.TabIndex = 667
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(508, 379)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(245, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 709
        Me.ProgressBar_DGV_Header.Visible = False
        '
        'DG_Master
        '
        Me.DG_Master.AllowUserToAddRows = False
        Me.DG_Master.AllowUserToDeleteRows = False
        Me.DG_Master.AllowUserToResizeRows = False
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        Me.DG_Master.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle6
        Me.DG_Master.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DG_Master.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.DG_Master.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.DG_Master.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.LightGray
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle7.Padding = New System.Windows.Forms.Padding(0, 1, 0, 1)
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.DG_Master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DG_Master.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DG_Master.DefaultCellStyle = DataGridViewCellStyle8
        Me.DG_Master.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.DG_Master.EnableHeadersVisualStyles = False
        Me.DG_Master.GridColor = System.Drawing.Color.Gainsboro
        Me.DG_Master.Location = New System.Drawing.Point(11, 161)
        Me.DG_Master.Name = "DG_Master"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DG_Master.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.DG_Master.RowHeadersVisible = False
        Me.DG_Master.RowHeadersWidth = 50
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DG_Master.RowsDefaultCellStyle = DataGridViewCellStyle10
        Me.DG_Master.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DG_Master.Size = New System.Drawing.Size(1241, 492)
        Me.DG_Master.TabIndex = 708
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "icons8-download-50.png")
        '
        'Btn_Import
        '
        Me.Btn_Import.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Import.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Import.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Import.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Import.Image = CType(resources.GetObject("Btn_Import.Image"), System.Drawing.Image)
        Me.Btn_Import.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Import.Location = New System.Drawing.Point(1037, 113)
        Me.Btn_Import.Name = "Btn_Import"
        Me.Btn_Import.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Import.Size = New System.Drawing.Size(105, 31)
        Me.Btn_Import.TabIndex = 710
        Me.Btn_Import.Text = "      REPORT"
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
        Me.Btn_Export_Excel.Location = New System.Drawing.Point(1148, 113)
        Me.Btn_Export_Excel.Name = "Btn_Export_Excel"
        Me.Btn_Export_Excel.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Export_Excel.Size = New System.Drawing.Size(93, 31)
        Me.Btn_Export_Excel.TabIndex = 707
        Me.Btn_Export_Excel.Text = "      EXPORT"
        Me.Btn_Export_Excel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export_Excel.UseVisualStyleBackColor = False
        '
        'btn_Reload
        '
        Me.btn_Reload.BackColor = System.Drawing.Color.LightGray
        Me.btn_Reload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_Reload.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_Reload.Image = CType(resources.GetObject("btn_Reload.Image"), System.Drawing.Image)
        Me.btn_Reload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Reload.Location = New System.Drawing.Point(416, 49)
        Me.btn_Reload.Name = "btn_Reload"
        Me.btn_Reload.Size = New System.Drawing.Size(91, 31)
        Me.btn_Reload.TabIndex = 705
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
        Me.Btn_Reset.Location = New System.Drawing.Point(513, 49)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Reset.Size = New System.Drawing.Size(87, 31)
        Me.Btn_Reset.TabIndex = 704
        Me.Btn_Reset.Text = "       RESET"
        Me.Btn_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label1.Location = New System.Drawing.Point(11, 98)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1241, 57)
        Me.Label1.TabIndex = 712
        '
        'btn_add
        '
        Me.btn_add.BackColor = System.Drawing.Color.LightGray
        Me.btn_add.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_add.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_add.ForeColor = System.Drawing.Color.DarkGreen
        Me.btn_add.Image = CType(resources.GetObject("btn_add.Image"), System.Drawing.Image)
        Me.btn_add.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_add.Location = New System.Drawing.Point(240, 49)
        Me.btn_add.Name = "btn_add"
        Me.btn_add.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_add.Size = New System.Drawing.Size(70, 31)
        Me.btn_add.TabIndex = 713
        Me.btn_add.Text = "SAVE"
        Me.btn_add.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_add.UseVisualStyleBackColor = False
        '
        'Timer_Load_DG
        '
        Me.Timer_Load_DG.Interval = 500
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.LightGray
        Me.btn_update.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_update.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_update.ForeColor = System.Drawing.Color.MediumBlue
        Me.btn_update.Image = CType(resources.GetObject("btn_update.Image"), System.Drawing.Image)
        Me.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_update.Location = New System.Drawing.Point(316, 49)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_update.Size = New System.Drawing.Size(94, 31)
        Me.btn_update.TabIndex = 714
        Me.btn_update.Text = "UPDATE "
        Me.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'btn_delete
        '
        Me.btn_delete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_delete.BackColor = System.Drawing.Color.LightGray
        Me.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_delete.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_delete.ForeColor = System.Drawing.Color.Brown
        Me.btn_delete.Image = CType(resources.GetObject("btn_delete.Image"), System.Drawing.Image)
        Me.btn_delete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_delete.Location = New System.Drawing.Point(849, 113)
        Me.btn_delete.Name = "btn_delete"
        Me.btn_delete.Size = New System.Drawing.Size(89, 31)
        Me.btn_delete.TabIndex = 715
        Me.btn_delete.Text = "      DELETE"
        Me.btn_delete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_delete.UseVisualStyleBackColor = False
        '
        'Btn_Back
        '
        Me.Btn_Back.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Back.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Back.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Back.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Back.Image = CType(resources.GetObject("Btn_Back.Image"), System.Drawing.Image)
        Me.Btn_Back.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Back.Location = New System.Drawing.Point(944, 113)
        Me.Btn_Back.Name = "Btn_Back"
        Me.Btn_Back.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Back.Size = New System.Drawing.Size(87, 31)
        Me.Btn_Back.TabIndex = 716
        Me.Btn_Back.Text = "       BACK"
        Me.Btn_Back.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Back.UseVisualStyleBackColor = False
        '
        'txt_Report_Name
        '
        Me.txt_Report_Name.Location = New System.Drawing.Point(104, 55)
        Me.txt_Report_Name.Name = "txt_Report_Name"
        Me.txt_Report_Name.Size = New System.Drawing.Size(117, 20)
        Me.txt_Report_Name.TabIndex = 717
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Location = New System.Drawing.Point(21, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 20)
        Me.Label2.TabIndex = 718
        Me.Label2.Text = "Report Name : "
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox3.Controls.Add(Me.Chk_Dated_To)
        Me.GroupBox3.Controls.Add(Me.txt_Dated_To)
        Me.GroupBox3.Location = New System.Drawing.Point(174, 107)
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
        Me.GroupBox1.Location = New System.Drawing.Point(14, 107)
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
        'txt_Part_No
        '
        Me.txt_Part_No.Location = New System.Drawing.Point(334, 127)
        Me.txt_Part_No.Name = "txt_Part_No"
        Me.txt_Part_No.Size = New System.Drawing.Size(117, 20)
        Me.txt_Part_No.TabIndex = 722
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(331, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 20)
        Me.Label3.TabIndex = 723
        Me.Label3.Text = "Part No"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_TISI_SUBMIT_NO
        '
        Me.txt_TISI_SUBMIT_NO.Location = New System.Drawing.Point(457, 127)
        Me.txt_TISI_SUBMIT_NO.Name = "txt_TISI_SUBMIT_NO"
        Me.txt_TISI_SUBMIT_NO.Size = New System.Drawing.Size(196, 20)
        Me.txt_TISI_SUBMIT_NO.TabIndex = 724
        '
        'TI
        '
        Me.TI.BackColor = System.Drawing.SystemColors.ControlLight
        Me.TI.Location = New System.Drawing.Point(454, 109)
        Me.TI.Name = "TI"
        Me.TI.Size = New System.Drawing.Size(146, 20)
        Me.TI.TabIndex = 725
        Me.TI.Text = "TISI Submit No"
        Me.TI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Btn_Search
        '
        Me.Btn_Search.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Search.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(752, 113)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 726
        Me.Btn_Search.Text = "      SEARCH"
        Me.Btn_Search.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'Chk_Edit
        '
        Me.Chk_Edit.AutoSize = True
        Me.Chk_Edit.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Chk_Edit.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_Edit.Location = New System.Drawing.Point(606, 54)
        Me.Chk_Edit.Name = "Chk_Edit"
        Me.Chk_Edit.Size = New System.Drawing.Size(79, 22)
        Me.Chk_Edit.TabIndex = 534
        Me.Chk_Edit.Text = "Edit List"
        Me.Chk_Edit.UseVisualStyleBackColor = False
        '
        'Frm_TISI_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 664)
        Me.ControlBox = False
        Me.Controls.Add(Me.Chk_Edit)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.txt_TISI_SUBMIT_NO)
        Me.Controls.Add(Me.TI)
        Me.Controls.Add(Me.txt_Part_No)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txt_Report_Name)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Btn_Back)
        Me.Controls.Add(Me.btn_delete)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.btn_add)
        Me.Controls.Add(Me.Btn_Import)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.Btn_Export_Excel)
        Me.Controls.Add(Me.btn_Reload)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.all_input_box)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DG_Master)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_TISI_Report"
        Me.Text = "TISI Report"
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label13 As Label
    Friend WithEvents all_input_box As Label
    Friend WithEvents Btn_Export_Excel As Button
    Friend WithEvents btn_Reload As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents Btn_Import As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents btn_add As Button
    Friend WithEvents Timer_Load_DG As Timer
    Friend WithEvents btn_update As Button
    Friend WithEvents btn_delete As Button
    Friend WithEvents Btn_Back As Button
    Friend WithEvents txt_Report_Name As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Chk_Dated_To As CheckBox
    Friend WithEvents txt_Dated_To As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Chk_Dated_From As CheckBox
    Friend WithEvents txt_Dated_From As DateTimePicker
    Friend WithEvents txt_Part_No As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_TISI_SUBMIT_NO As TextBox
    Friend WithEvents TI As Label
    Friend WithEvents Btn_Search As Button
    Friend WithEvents Chk_Edit As CheckBox
End Class
