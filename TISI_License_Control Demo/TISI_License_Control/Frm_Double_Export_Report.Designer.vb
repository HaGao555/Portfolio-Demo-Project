<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Double_Export_Report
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Double_Export_Report))
        Me.Label13 = New System.Windows.Forms.Label()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_To = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_To = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Chk_Dated_From = New System.Windows.Forms.CheckBox()
        Me.txt_Dated_From = New System.Windows.Forms.DateTimePicker()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Chk_Date_Import = New System.Windows.Forms.CheckBox()
        Me.txt_Date_Import = New System.Windows.Forms.DateTimePicker()
        Me.all_input_box = New System.Windows.Forms.Label()
        Me.Btn_Export_Excel = New System.Windows.Forms.Button()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.btn_Reload = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_Invoice_No = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_Transection_ID = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_Parent_Part_No = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_Quantity = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Btn_Recycle_Bin = New System.Windows.Forms.Button()
        Me.txt_Part_No = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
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
        Me.Label13.TabIndex = 713
        Me.Label13.Text = "Double Export Report"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(511, 386)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(245, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 756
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
        Me.DG_Master.Location = New System.Drawing.Point(14, 151)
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
        Me.DG_Master.Size = New System.Drawing.Size(1241, 508)
        Me.DG_Master.TabIndex = 755
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox3.Controls.Add(Me.Chk_Dated_To)
        Me.GroupBox3.Controls.Add(Me.txt_Dated_To)
        Me.GroupBox3.Location = New System.Drawing.Point(313, 38)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox3.TabIndex = 762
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
        Me.GroupBox1.Location = New System.Drawing.Point(165, 38)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox1.TabIndex = 761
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
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox2.Controls.Add(Me.Chk_Date_Import)
        Me.GroupBox2.Controls.Add(Me.txt_Date_Import)
        Me.GroupBox2.Location = New System.Drawing.Point(17, 38)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox2.TabIndex = 760
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = " "
        '
        'Chk_Date_Import
        '
        Me.Chk_Date_Import.AutoSize = True
        Me.Chk_Date_Import.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Date_Import.Name = "Chk_Date_Import"
        Me.Chk_Date_Import.Size = New System.Drawing.Size(81, 17)
        Me.Chk_Date_Import.TabIndex = 533
        Me.Chk_Date_Import.Text = "Date Import"
        Me.Chk_Date_Import.UseVisualStyleBackColor = True
        '
        'txt_Date_Import
        '
        Me.txt_Date_Import.CustomFormat = "yyyy/MM"
        Me.txt_Date_Import.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Date_Import.Location = New System.Drawing.Point(10, 20)
        Me.txt_Date_Import.Name = "txt_Date_Import"
        Me.txt_Date_Import.Size = New System.Drawing.Size(132, 20)
        Me.txt_Date_Import.TabIndex = 531
        Me.txt_Date_Import.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'all_input_box
        '
        Me.all_input_box.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.all_input_box.BackColor = System.Drawing.SystemColors.ControlLight
        Me.all_input_box.Location = New System.Drawing.Point(14, 35)
        Me.all_input_box.Name = "all_input_box"
        Me.all_input_box.Size = New System.Drawing.Size(1241, 51)
        Me.all_input_box.TabIndex = 757
        '
        'Btn_Export_Excel
        '
        Me.Btn_Export_Excel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Export_Excel.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Export_Excel.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Export_Excel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Export_Excel.Image = CType(resources.GetObject("Btn_Export_Excel.Image"), System.Drawing.Image)
        Me.Btn_Export_Excel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export_Excel.Location = New System.Drawing.Point(1151, 103)
        Me.Btn_Export_Excel.Name = "Btn_Export_Excel"
        Me.Btn_Export_Excel.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Export_Excel.Size = New System.Drawing.Size(93, 31)
        Me.Btn_Export_Excel.TabIndex = 766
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
        Me.Btn_Search.Location = New System.Drawing.Point(22, 103)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 765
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
        Me.btn_Reload.Location = New System.Drawing.Point(119, 103)
        Me.btn_Reload.Name = "btn_Reload"
        Me.btn_Reload.Size = New System.Drawing.Size(91, 31)
        Me.btn_Reload.TabIndex = 764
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
        Me.Btn_Reset.Location = New System.Drawing.Point(216, 103)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Reset.Size = New System.Drawing.Size(87, 31)
        Me.Btn_Reset.TabIndex = 763
        Me.Btn_Reset.Text = "       RESET"
        Me.Btn_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label1.Location = New System.Drawing.Point(14, 93)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1241, 51)
        Me.Label1.TabIndex = 767
        '
        'txt_Invoice_No
        '
        Me.txt_Invoice_No.Location = New System.Drawing.Point(473, 58)
        Me.txt_Invoice_No.Name = "txt_Invoice_No"
        Me.txt_Invoice_No.Size = New System.Drawing.Size(140, 20)
        Me.txt_Invoice_No.TabIndex = 768
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(470, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(120, 20)
        Me.Label3.TabIndex = 769
        Me.Label3.Text = "Invoice No. "
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_Transection_ID
        '
        Me.txt_Transection_ID.Location = New System.Drawing.Point(619, 58)
        Me.txt_Transection_ID.Name = "txt_Transection_ID"
        Me.txt_Transection_ID.Size = New System.Drawing.Size(140, 20)
        Me.txt_Transection_ID.TabIndex = 770
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Location = New System.Drawing.Point(616, 40)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(120, 20)
        Me.Label2.TabIndex = 771
        Me.Label2.Text = "Transection ID"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_Parent_Part_No
        '
        Me.txt_Parent_Part_No.Location = New System.Drawing.Point(765, 58)
        Me.txt_Parent_Part_No.Name = "txt_Parent_Part_No"
        Me.txt_Parent_Part_No.Size = New System.Drawing.Size(140, 20)
        Me.txt_Parent_Part_No.TabIndex = 772
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label4.Location = New System.Drawing.Point(762, 40)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(120, 20)
        Me.Label4.TabIndex = 773
        Me.Label4.Text = "Parent Part No."
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_Quantity
        '
        Me.txt_Quantity.Location = New System.Drawing.Point(911, 58)
        Me.txt_Quantity.Name = "txt_Quantity"
        Me.txt_Quantity.Size = New System.Drawing.Size(140, 20)
        Me.txt_Quantity.TabIndex = 774
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label5.Location = New System.Drawing.Point(908, 40)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(120, 20)
        Me.Label5.TabIndex = 775
        Me.Label5.Text = "Quantity"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "delete_icon.ico")
        '
        'Btn_Recycle_Bin
        '
        Me.Btn_Recycle_Bin.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Recycle_Bin.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Recycle_Bin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Recycle_Bin.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Recycle_Bin.Image = CType(resources.GetObject("Btn_Recycle_Bin.Image"), System.Drawing.Image)
        Me.Btn_Recycle_Bin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Recycle_Bin.Location = New System.Drawing.Point(1012, 103)
        Me.Btn_Recycle_Bin.Name = "Btn_Recycle_Bin"
        Me.Btn_Recycle_Bin.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.Btn_Recycle_Bin.Size = New System.Drawing.Size(133, 31)
        Me.Btn_Recycle_Bin.TabIndex = 776
        Me.Btn_Recycle_Bin.Text = "       RECYCLE BIN"
        Me.Btn_Recycle_Bin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Recycle_Bin.UseVisualStyleBackColor = False
        '
        'txt_Part_No
        '
        Me.txt_Part_No.Location = New System.Drawing.Point(1057, 58)
        Me.txt_Part_No.Name = "txt_Part_No"
        Me.txt_Part_No.Size = New System.Drawing.Size(140, 20)
        Me.txt_Part_No.TabIndex = 777
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label6.Location = New System.Drawing.Point(1054, 40)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(120, 20)
        Me.Label6.TabIndex = 778
        Me.Label6.Text = "Part No."
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Frm_Double_Export_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 664)
        Me.ControlBox = False
        Me.Controls.Add(Me.txt_Part_No)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Btn_Recycle_Bin)
        Me.Controls.Add(Me.txt_Quantity)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txt_Parent_Part_No)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_Transection_ID)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_Invoice_No)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Btn_Export_Excel)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.btn_Reload)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.all_input_box)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.DG_Master)
        Me.Controls.Add(Me.Label13)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_Double_Export_Report"
        Me.Text = "Double_Export_Report"
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label13 As Label
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Chk_Dated_To As CheckBox
    Friend WithEvents txt_Dated_To As DateTimePicker
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Chk_Dated_From As CheckBox
    Friend WithEvents txt_Dated_From As DateTimePicker
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Chk_Date_Import As CheckBox
    Friend WithEvents txt_Date_Import As DateTimePicker
    Friend WithEvents all_input_box As Label
    Friend WithEvents Btn_Export_Excel As Button
    Friend WithEvents Btn_Search As Button
    Friend WithEvents btn_Reload As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_Invoice_No As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_Transection_ID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_Parent_Part_No As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_Quantity As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents Btn_Recycle_Bin As Button
    Friend WithEvents txt_Part_No As TextBox
    Friend WithEvents Label6 As Label
End Class
