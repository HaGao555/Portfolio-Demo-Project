<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Master_Vender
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Master_Vender))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_Vender_Name = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.Btn_Save = New System.Windows.Forms.Button()
        Me.Btn_Edit = New System.Windows.Forms.Button()
        Me.Btn_Delete = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_C_Invoice_No = New System.Windows.Forms.TextBox()
        Me.txt_N_Invoice_No = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_C_Desc = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_N_Desc = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_C_Tariff_Code = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_N_Tariff_Code = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txt_C_Declaration_No = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txt_N_Declaration_No = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txt_C_Import_Date = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txt_N_Import_Date = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Btn_Data_Format = New System.Windows.Forms.Button()
        Me.txt_Import_Date_Format = New System.Windows.Forms.ComboBox()
        Me.Panel1.SuspendLayout()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MistyRose
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1064, 35)
        Me.Panel1.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Unicode MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label1.Location = New System.Drawing.Point(4, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Vender"
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label5.Location = New System.Drawing.Point(0, 34)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(1064, 77)
        Me.Label5.TabIndex = 8
        '
        'txt_Vender_Name
        '
        Me.txt_Vender_Name.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Vender_Name.Location = New System.Drawing.Point(3, 66)
        Me.txt_Vender_Name.Name = "txt_Vender_Name"
        Me.txt_Vender_Name.Size = New System.Drawing.Size(270, 29)
        Me.txt_Vender_Name.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 18)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Vender Name"
        '
        'Btn_Search
        '
        Me.Btn_Search.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Search.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(279, 56)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Search.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Search.TabIndex = 11
        Me.Btn_Search.Text = "     ค้นหา"
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'Btn_Save
        '
        Me.Btn_Save.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Save.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Save.Image = CType(resources.GetObject("Btn_Save.Image"), System.Drawing.Image)
        Me.Btn_Save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Save.Location = New System.Drawing.Point(380, 56)
        Me.Btn_Save.Name = "Btn_Save"
        Me.Btn_Save.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Save.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Save.TabIndex = 12
        Me.Btn_Save.Text = "     บันทึก"
        Me.Btn_Save.UseVisualStyleBackColor = False
        '
        'Btn_Edit
        '
        Me.Btn_Edit.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Edit.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Edit.Image = CType(resources.GetObject("Btn_Edit.Image"), System.Drawing.Image)
        Me.Btn_Edit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Edit.Location = New System.Drawing.Point(481, 56)
        Me.Btn_Edit.Name = "Btn_Edit"
        Me.Btn_Edit.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Edit.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Edit.TabIndex = 13
        Me.Btn_Edit.Text = "     แก้ไข"
        Me.Btn_Edit.UseVisualStyleBackColor = False
        '
        'Btn_Delete
        '
        Me.Btn_Delete.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Delete.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Delete.Image = CType(resources.GetObject("Btn_Delete.Image"), System.Drawing.Image)
        Me.Btn_Delete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Delete.Location = New System.Drawing.Point(582, 56)
        Me.Btn_Delete.Name = "Btn_Delete"
        Me.Btn_Delete.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Delete.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Delete.TabIndex = 659
        Me.Btn_Delete.Text = "     ลบ"
        Me.Btn_Delete.UseVisualStyleBackColor = False
        '
        'Btn_Reset
        '
        Me.Btn_Reset.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Reset.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Reset.Image = CType(resources.GetObject("Btn_Reset.Image"), System.Drawing.Image)
        Me.Btn_Reset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Reset.Location = New System.Drawing.Point(683, 56)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Reset.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Reset.TabIndex = 660
        Me.Btn_Reset.Text = "     ล้างค่า"
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(54, 327)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(168, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 663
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
        Me.DG_Master.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.DG_Master.Location = New System.Drawing.Point(3, 114)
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
        Me.DG_Master.Size = New System.Drawing.Size(271, 444)
        Me.DG_Master.TabIndex = 662
        '
        'Label3
        '
        Me.Label3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(277, 114)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(784, 444)
        Me.Label3.TabIndex = 664
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial Unicode MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label4.Location = New System.Drawing.Point(280, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(153, 25)
        Me.Label4.TabIndex = 665
        Me.Label4.Text = "Vender Format"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label6.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label6.Location = New System.Drawing.Point(354, 183)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(136, 18)
        Me.Label6.TabIndex = 666
        Me.Label6.Text = "Colum Invoice No :"
        '
        'txt_C_Invoice_No
        '
        Me.txt_C_Invoice_No.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_C_Invoice_No.Location = New System.Drawing.Point(496, 177)
        Me.txt_C_Invoice_No.MaxLength = 3
        Me.txt_C_Invoice_No.Name = "txt_C_Invoice_No"
        Me.txt_C_Invoice_No.Size = New System.Drawing.Size(78, 29)
        Me.txt_C_Invoice_No.TabIndex = 667
        '
        'txt_N_Invoice_No
        '
        Me.txt_N_Invoice_No.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_N_Invoice_No.Location = New System.Drawing.Point(831, 177)
        Me.txt_N_Invoice_No.Name = "txt_N_Invoice_No"
        Me.txt_N_Invoice_No.Size = New System.Drawing.Size(161, 29)
        Me.txt_N_Invoice_No.TabIndex = 668
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label7.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label7.Location = New System.Drawing.Point(646, 183)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(179, 18)
        Me.Label7.TabIndex = 669
        Me.Label7.Text = "Colum Name Invoice No :"
        '
        'txt_C_Desc
        '
        Me.txt_C_Desc.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_C_Desc.Location = New System.Drawing.Point(496, 225)
        Me.txt_C_Desc.MaxLength = 3
        Me.txt_C_Desc.Name = "txt_C_Desc"
        Me.txt_C_Desc.Size = New System.Drawing.Size(78, 29)
        Me.txt_C_Desc.TabIndex = 671
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label8.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label8.Location = New System.Drawing.Point(366, 231)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(124, 18)
        Me.Label8.TabIndex = 670
        Me.Label8.Text = "Colum Desc EN :"
        '
        'txt_N_Desc
        '
        Me.txt_N_Desc.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_N_Desc.Location = New System.Drawing.Point(831, 225)
        Me.txt_N_Desc.Name = "txt_N_Desc"
        Me.txt_N_Desc.Size = New System.Drawing.Size(161, 29)
        Me.txt_N_Desc.TabIndex = 673
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label9.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label9.Location = New System.Drawing.Point(658, 231)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(167, 18)
        Me.Label9.TabIndex = 672
        Me.Label9.Text = "Colum Name Desc EN :"
        '
        'txt_C_Tariff_Code
        '
        Me.txt_C_Tariff_Code.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_C_Tariff_Code.Location = New System.Drawing.Point(496, 278)
        Me.txt_C_Tariff_Code.MaxLength = 3
        Me.txt_C_Tariff_Code.Name = "txt_C_Tariff_Code"
        Me.txt_C_Tariff_Code.Size = New System.Drawing.Size(78, 29)
        Me.txt_C_Tariff_Code.TabIndex = 675
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label10.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label10.Location = New System.Drawing.Point(350, 284)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(140, 18)
        Me.Label10.TabIndex = 674
        Me.Label10.Text = "Colum Tariff Code :"
        '
        'txt_N_Tariff_Code
        '
        Me.txt_N_Tariff_Code.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_N_Tariff_Code.Location = New System.Drawing.Point(831, 278)
        Me.txt_N_Tariff_Code.Name = "txt_N_Tariff_Code"
        Me.txt_N_Tariff_Code.Size = New System.Drawing.Size(161, 29)
        Me.txt_N_Tariff_Code.TabIndex = 677
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label11.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label11.Location = New System.Drawing.Point(642, 284)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(183, 18)
        Me.Label11.TabIndex = 676
        Me.Label11.Text = "Colum Name Tariff Code :"
        '
        'txt_C_Declaration_No
        '
        Me.txt_C_Declaration_No.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_C_Declaration_No.Location = New System.Drawing.Point(496, 333)
        Me.txt_C_Declaration_No.MaxLength = 3
        Me.txt_C_Declaration_No.Name = "txt_C_Declaration_No"
        Me.txt_C_Declaration_No.Size = New System.Drawing.Size(78, 29)
        Me.txt_C_Declaration_No.TabIndex = 679
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label12.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label12.Location = New System.Drawing.Point(326, 339)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(164, 18)
        Me.Label12.TabIndex = 678
        Me.Label12.Text = "Colum Declaration No :"
        '
        'txt_N_Declaration_No
        '
        Me.txt_N_Declaration_No.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_N_Declaration_No.Location = New System.Drawing.Point(831, 333)
        Me.txt_N_Declaration_No.Name = "txt_N_Declaration_No"
        Me.txt_N_Declaration_No.Size = New System.Drawing.Size(161, 29)
        Me.txt_N_Declaration_No.TabIndex = 681
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label13.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label13.Location = New System.Drawing.Point(618, 339)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(207, 18)
        Me.Label13.TabIndex = 680
        Me.Label13.Text = "Colum Name Declaration No :"
        '
        'txt_C_Import_Date
        '
        Me.txt_C_Import_Date.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_C_Import_Date.Location = New System.Drawing.Point(496, 389)
        Me.txt_C_Import_Date.MaxLength = 3
        Me.txt_C_Import_Date.Name = "txt_C_Import_Date"
        Me.txt_C_Import_Date.Size = New System.Drawing.Size(78, 29)
        Me.txt_C_Import_Date.TabIndex = 683
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label14.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label14.Location = New System.Drawing.Point(347, 395)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(143, 18)
        Me.Label14.TabIndex = 682
        Me.Label14.Text = "Colum Import Date :"
        '
        'txt_N_Import_Date
        '
        Me.txt_N_Import_Date.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_N_Import_Date.Location = New System.Drawing.Point(831, 389)
        Me.txt_N_Import_Date.Name = "txt_N_Import_Date"
        Me.txt_N_Import_Date.Size = New System.Drawing.Size(161, 29)
        Me.txt_N_Import_Date.TabIndex = 685
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label15.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label15.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label15.Location = New System.Drawing.Point(639, 395)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(186, 18)
        Me.Label15.TabIndex = 684
        Me.Label15.Text = "Colum Name Import Date :"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label16.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label16.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label16.Location = New System.Drawing.Point(677, 427)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(148, 18)
        Me.Label16.TabIndex = 686
        Me.Label16.Text = "Import Date Format :"
        '
        'Btn_Data_Format
        '
        Me.Btn_Data_Format.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Data_Format.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Data_Format.Image = CType(resources.GetObject("Btn_Data_Format.Image"), System.Drawing.Image)
        Me.Btn_Data_Format.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Data_Format.Location = New System.Drawing.Point(851, 456)
        Me.Btn_Data_Format.Name = "Btn_Data_Format"
        Me.Btn_Data_Format.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Data_Format.Size = New System.Drawing.Size(141, 39)
        Me.Btn_Data_Format.TabIndex = 688
        Me.Btn_Data_Format.Text = "     Date Format"
        Me.Btn_Data_Format.UseVisualStyleBackColor = False
        '
        'txt_Import_Date_Format
        '
        Me.txt_Import_Date_Format.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Import_Date_Format.FormattingEnabled = True
        Me.txt_Import_Date_Format.Location = New System.Drawing.Point(831, 424)
        Me.txt_Import_Date_Format.Name = "txt_Import_Date_Format"
        Me.txt_Import_Date_Format.Size = New System.Drawing.Size(161, 26)
        Me.txt_Import_Date_Format.TabIndex = 689
        '
        'Frm_Master_Vender
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 561)
        Me.ControlBox = False
        Me.Controls.Add(Me.txt_Import_Date_Format)
        Me.Controls.Add(Me.Btn_Data_Format)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txt_N_Import_Date)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txt_C_Import_Date)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txt_N_Declaration_No)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txt_C_Declaration_No)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txt_N_Tariff_Code)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txt_C_Tariff_Code)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txt_N_Desc)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txt_C_Desc)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_N_Invoice_No)
        Me.Controls.Add(Me.txt_C_Invoice_No)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.DG_Master)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.Btn_Delete)
        Me.Controls.Add(Me.Btn_Edit)
        Me.Controls.Add(Me.Btn_Save)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.txt_Vender_Name)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Panel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Master_Vender"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Master | Vender"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_Vender_Name As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Btn_Search As Button
    Friend WithEvents Btn_Save As Button
    Friend WithEvents Btn_Edit As Button
    Friend WithEvents Btn_Delete As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_C_Invoice_No As TextBox
    Friend WithEvents txt_N_Invoice_No As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_C_Desc As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_N_Desc As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_C_Tariff_Code As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_N_Tariff_Code As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txt_C_Declaration_No As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txt_N_Declaration_No As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txt_C_Import_Date As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txt_N_Import_Date As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Btn_Data_Format As Button
    Friend WithEvents txt_Import_Date_Format As ComboBox
End Class
