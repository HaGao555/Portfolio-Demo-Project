<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Packing_Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Packing_Main))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lb_project = New System.Windows.Forms.Label()
        Me.lb_emp_name = New System.Windows.Forms.Label()
        Me.pb_emp = New System.Windows.Forms.PictureBox()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_wo_remain = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_wo_size = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_wo_qty = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_model_no = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_work_order = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_pallet = New System.Windows.Forms.TextBox()
        Me.unit = New System.Windows.Forms.Label()
        Me.txt_qty_unit = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txt_unit_size = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txt_serial_no = New System.Windows.Forms.TextBox()
        Me.pb_shopfloor = New System.Windows.Forms.ProgressBar()
        Me.dg_shopfloor = New System.Windows.Forms.DataGridView()
        Me.btn_close_box = New System.Windows.Forms.Button()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_tray_no = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txt_unit_remain = New System.Windows.Forms.TextBox()
        Me.txt_tray_remain = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txt_tray_qty = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txt_change_wo = New System.Windows.Forms.Button()
        Me.txt_change_pl = New System.Windows.Forms.Button()
        Me.txt_pallet_remain = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txt_pallet_size = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txt_pallet_unit = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txt_output_qty = New System.Windows.Forms.Label()
        Me.cb_filter_output = New System.Windows.Forms.CheckBox()
        Me.txt_hrs_start = New System.Windows.Forms.NumericUpDown()
        Me.txt_hrs_end = New System.Windows.Forms.NumericUpDown()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.DateOutput = New System.Windows.Forms.DateTimePicker()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dg_shopfloor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_hrs_start, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_hrs_end, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 589)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1108, 22)
        Me.StatusStrip1.TabIndex = 2
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'toolStripStatusLabelVersion
        '
        Me.toolStripStatusLabelVersion.Name = "toolStripStatusLabelVersion"
        Me.toolStripStatusLabelVersion.Size = New System.Drawing.Size(120, 17)
        Me.toolStripStatusLabelVersion.Text = "ToolStripStatusLabel1"
        '
        'toolStripStatusLabelSpacer
        '
        Me.toolStripStatusLabelSpacer.Name = "toolStripStatusLabelSpacer"
        Me.toolStripStatusLabelSpacer.Size = New System.Drawing.Size(0, 17)
        '
        'toolStripStatusLabelTime
        '
        Me.toolStripStatusLabelTime.Name = "toolStripStatusLabelTime"
        Me.toolStripStatusLabelTime.Size = New System.Drawing.Size(120, 17)
        Me.toolStripStatusLabelTime.Text = "ToolStripStatusLabel1"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ForwardToolStripMenuItem, Me.BackToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1108, 24)
        Me.MenuStrip1.TabIndex = 42
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ForwardToolStripMenuItem
        '
        Me.ForwardToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ForwardToolStripMenuItem.Name = "ForwardToolStripMenuItem"
        Me.ForwardToolStripMenuItem.Size = New System.Drawing.Size(62, 20)
        Me.ForwardToolStripMenuItem.Text = "Forward"
        '
        'BackToolStripMenuItem
        '
        Me.BackToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.BackToolStripMenuItem.Name = "BackToolStripMenuItem"
        Me.BackToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.BackToolStripMenuItem.Text = "Back"
        '
        'lb_project
        '
        Me.lb_project.AutoSize = True
        Me.lb_project.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_project.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_project.ForeColor = System.Drawing.Color.White
        Me.lb_project.Location = New System.Drawing.Point(102, 34)
        Me.lb_project.Name = "lb_project"
        Me.lb_project.Size = New System.Drawing.Size(96, 23)
        Me.lb_project.TabIndex = 78
        Me.lb_project.Text = "(Project)"
        '
        'lb_emp_name
        '
        Me.lb_emp_name.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lb_emp_name.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_emp_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_emp_name.ForeColor = System.Drawing.Color.White
        Me.lb_emp_name.Location = New System.Drawing.Point(442, 26)
        Me.lb_emp_name.Name = "lb_emp_name"
        Me.lb_emp_name.Size = New System.Drawing.Size(612, 40)
        Me.lb_emp_name.TabIndex = 77
        Me.lb_emp_name.Text = "Patiphan  K."
        Me.lb_emp_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb_emp
        '
        Me.pb_emp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pb_emp.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.pb_emp.Location = New System.Drawing.Point(1060, 26)
        Me.pb_emp.Name = "pb_emp"
        Me.pb_emp.Size = New System.Drawing.Size(40, 40)
        Me.pb_emp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pb_emp.TabIndex = 76
        Me.pb_emp.TabStop = False
        '
        'lb_title_page
        '
        Me.lb_title_page.AutoSize = True
        Me.lb_title_page.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_title_page.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_title_page.ForeColor = System.Drawing.Color.White
        Me.lb_title_page.Location = New System.Drawing.Point(12, 34)
        Me.lb_title_page.Name = "lb_title_page"
        Me.lb_title_page.Size = New System.Drawing.Size(84, 23)
        Me.lb_title_page.TabIndex = 75
        Me.lb_title_page.Text = "Packing"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1108, 44)
        Me.Label1.TabIndex = 74
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 126)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 16)
        Me.Label2.TabIndex = 79
        Me.Label2.Text = "Model Detail"
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 132)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(1084, 152)
        Me.Label3.TabIndex = 80
        '
        'txt_wo_remain
        '
        Me.txt_wo_remain.Enabled = False
        Me.txt_wo_remain.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_remain.Location = New System.Drawing.Point(1020, 150)
        Me.txt_wo_remain.Name = "txt_wo_remain"
        Me.txt_wo_remain.Size = New System.Drawing.Size(64, 23)
        Me.txt_wo_remain.TabIndex = 90
        Me.txt_wo_remain.Text = "0"
        Me.txt_wo_remain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(946, 153)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 16)
        Me.Label8.TabIndex = 89
        Me.Label8.Text = "Remain : "
        '
        'txt_wo_size
        '
        Me.txt_wo_size.Enabled = False
        Me.txt_wo_size.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_size.Location = New System.Drawing.Point(887, 150)
        Me.txt_wo_size.Name = "txt_wo_size"
        Me.txt_wo_size.Size = New System.Drawing.Size(53, 23)
        Me.txt_wo_size.TabIndex = 88
        Me.txt_wo_size.Text = "0"
        Me.txt_wo_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(865, 153)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 16)
        Me.Label7.TabIndex = 87
        Me.Label7.Text = "/"
        '
        'txt_wo_qty
        '
        Me.txt_wo_qty.Enabled = False
        Me.txt_wo_qty.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_qty.Location = New System.Drawing.Point(806, 150)
        Me.txt_wo_qty.Name = "txt_wo_qty"
        Me.txt_wo_qty.Size = New System.Drawing.Size(53, 23)
        Me.txt_wo_qty.TabIndex = 86
        Me.txt_wo_qty.Text = "0"
        Me.txt_wo_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(711, 153)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 16)
        Me.Label6.TabIndex = 85
        Me.Label6.Text = "Order Q'ty : "
        '
        'txt_model_no
        '
        Me.txt_model_no.Enabled = False
        Me.txt_model_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_model_no.Location = New System.Drawing.Point(407, 150)
        Me.txt_model_no.Name = "txt_model_no"
        Me.txt_model_no.Size = New System.Drawing.Size(270, 24)
        Me.txt_model_no.TabIndex = 84
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(342, 153)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 16)
        Me.Label4.TabIndex = 83
        Me.Label4.Text = "Model : "
        '
        'txt_work_order
        '
        Me.txt_work_order.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_work_order.Location = New System.Drawing.Point(124, 150)
        Me.txt_work_order.Name = "txt_work_order"
        Me.txt_work_order.Size = New System.Drawing.Size(212, 24)
        Me.txt_work_order.TabIndex = 82
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(22, 153)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 16)
        Me.Label5.TabIndex = 81
        Me.Label5.Text = "Work Order : "
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(61, 187)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(57, 16)
        Me.Label9.TabIndex = 91
        Me.Label9.Text = "Pallet : "
        '
        'txt_pallet
        '
        Me.txt_pallet.Enabled = False
        Me.txt_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet.Location = New System.Drawing.Point(124, 184)
        Me.txt_pallet.Name = "txt_pallet"
        Me.txt_pallet.Size = New System.Drawing.Size(212, 24)
        Me.txt_pallet.TabIndex = 92
        '
        'unit
        '
        Me.unit.AutoSize = True
        Me.unit.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.unit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.unit.ForeColor = System.Drawing.Color.White
        Me.unit.Location = New System.Drawing.Point(708, 221)
        Me.unit.Name = "unit"
        Me.unit.Size = New System.Drawing.Size(92, 16)
        Me.unit.TabIndex = 95
        Me.unit.Text = "Tray / Size : "
        '
        'txt_qty_unit
        '
        Me.txt_qty_unit.Enabled = False
        Me.txt_qty_unit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_qty_unit.Location = New System.Drawing.Point(806, 218)
        Me.txt_qty_unit.Name = "txt_qty_unit"
        Me.txt_qty_unit.Size = New System.Drawing.Size(53, 23)
        Me.txt_qty_unit.TabIndex = 96
        Me.txt_qty_unit.Text = "0"
        Me.txt_qty_unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.White
        Me.Label12.Location = New System.Drawing.Point(865, 221)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(16, 16)
        Me.Label12.TabIndex = 97
        Me.Label12.Text = "/"
        '
        'txt_unit_size
        '
        Me.txt_unit_size.Enabled = False
        Me.txt_unit_size.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_unit_size.Location = New System.Drawing.Point(887, 218)
        Me.txt_unit_size.Name = "txt_unit_size"
        Me.txt_unit_size.Size = New System.Drawing.Size(53, 23)
        Me.txt_unit_size.TabIndex = 98
        Me.txt_unit_size.Text = "0"
        Me.txt_unit_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(342, 187)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(77, 16)
        Me.Label17.TabIndex = 107
        Me.Label17.Text = "Serial No : "
        '
        'txt_serial_no
        '
        Me.txt_serial_no.Enabled = False
        Me.txt_serial_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_serial_no.Location = New System.Drawing.Point(425, 183)
        Me.txt_serial_no.Name = "txt_serial_no"
        Me.txt_serial_no.Size = New System.Drawing.Size(252, 24)
        Me.txt_serial_no.TabIndex = 108
        '
        'pb_shopfloor
        '
        Me.pb_shopfloor.Location = New System.Drawing.Point(374, 425)
        Me.pb_shopfloor.Name = "pb_shopfloor"
        Me.pb_shopfloor.Size = New System.Drawing.Size(362, 23)
        Me.pb_shopfloor.TabIndex = 110
        Me.pb_shopfloor.Visible = False
        '
        'dg_shopfloor
        '
        Me.dg_shopfloor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_shopfloor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_shopfloor.Location = New System.Drawing.Point(12, 293)
        Me.dg_shopfloor.Name = "dg_shopfloor"
        Me.dg_shopfloor.Size = New System.Drawing.Size(1084, 293)
        Me.dg_shopfloor.TabIndex = 109
        '
        'btn_close_box
        '
        Me.btn_close_box.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_close_box.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_close_box.Image = CType(resources.GetObject("btn_close_box.Image"), System.Drawing.Image)
        Me.btn_close_box.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_close_box.Location = New System.Drawing.Point(25, 242)
        Me.btn_close_box.Name = "btn_close_box"
        Me.btn_close_box.Size = New System.Drawing.Size(123, 32)
        Me.btn_close_box.TabIndex = 111
        Me.btn_close_box.Text = "       Close Pallet"
        Me.btn_close_box.UseVisualStyleBackColor = True
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(708, 187)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(89, 16)
        Me.Label10.TabIndex = 114
        Me.Label10.Text = "Tray / Box : "
        '
        'txt_tray_no
        '
        Me.txt_tray_no.Enabled = False
        Me.txt_tray_no.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray_no.Location = New System.Drawing.Point(806, 184)
        Me.txt_tray_no.Name = "txt_tray_no"
        Me.txt_tray_no.Size = New System.Drawing.Size(53, 23)
        Me.txt_tray_no.TabIndex = 115
        Me.txt_tray_no.Text = "0"
        Me.txt_tray_no.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(946, 221)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(68, 16)
        Me.Label11.TabIndex = 116
        Me.Label11.Text = "Remain : "
        '
        'txt_unit_remain
        '
        Me.txt_unit_remain.Enabled = False
        Me.txt_unit_remain.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_unit_remain.Location = New System.Drawing.Point(1020, 218)
        Me.txt_unit_remain.Name = "txt_unit_remain"
        Me.txt_unit_remain.Size = New System.Drawing.Size(64, 23)
        Me.txt_unit_remain.TabIndex = 117
        Me.txt_unit_remain.Text = "0"
        Me.txt_unit_remain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_tray_remain
        '
        Me.txt_tray_remain.Enabled = False
        Me.txt_tray_remain.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray_remain.Location = New System.Drawing.Point(1020, 184)
        Me.txt_tray_remain.Name = "txt_tray_remain"
        Me.txt_tray_remain.Size = New System.Drawing.Size(64, 23)
        Me.txt_tray_remain.TabIndex = 119
        Me.txt_tray_remain.Text = "0"
        Me.txt_tray_remain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(946, 187)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(68, 16)
        Me.Label13.TabIndex = 118
        Me.Label13.Text = "Remain : "
        '
        'txt_tray_qty
        '
        Me.txt_tray_qty.Enabled = False
        Me.txt_tray_qty.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray_qty.Location = New System.Drawing.Point(887, 184)
        Me.txt_tray_qty.Name = "txt_tray_qty"
        Me.txt_tray_qty.Size = New System.Drawing.Size(53, 23)
        Me.txt_tray_qty.TabIndex = 120
        Me.txt_tray_qty.Text = "0"
        Me.txt_tray_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(865, 187)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(16, 16)
        Me.Label14.TabIndex = 121
        Me.Label14.Text = "/"
        '
        'txt_change_wo
        '
        Me.txt_change_wo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txt_change_wo.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_change_wo.Image = CType(resources.GetObject("txt_change_wo.Image"), System.Drawing.Image)
        Me.txt_change_wo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.txt_change_wo.Location = New System.Drawing.Point(154, 242)
        Me.txt_change_wo.Name = "txt_change_wo"
        Me.txt_change_wo.Size = New System.Drawing.Size(172, 32)
        Me.txt_change_wo.TabIndex = 122
        Me.txt_change_wo.Text = "       Work Order change"
        Me.txt_change_wo.UseVisualStyleBackColor = True
        '
        'txt_change_pl
        '
        Me.txt_change_pl.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txt_change_pl.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_change_pl.Image = CType(resources.GetObject("txt_change_pl.Image"), System.Drawing.Image)
        Me.txt_change_pl.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.txt_change_pl.Location = New System.Drawing.Point(332, 242)
        Me.txt_change_pl.Name = "txt_change_pl"
        Me.txt_change_pl.Size = New System.Drawing.Size(136, 32)
        Me.txt_change_pl.TabIndex = 123
        Me.txt_change_pl.Text = "       Pallet change"
        Me.txt_change_pl.UseVisualStyleBackColor = True
        '
        'txt_pallet_remain
        '
        Me.txt_pallet_remain.Enabled = False
        Me.txt_pallet_remain.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_remain.Location = New System.Drawing.Point(1020, 252)
        Me.txt_pallet_remain.Name = "txt_pallet_remain"
        Me.txt_pallet_remain.Size = New System.Drawing.Size(64, 23)
        Me.txt_pallet_remain.TabIndex = 129
        Me.txt_pallet_remain.Text = "0"
        Me.txt_pallet_remain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.White
        Me.Label15.Location = New System.Drawing.Point(946, 255)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 16)
        Me.Label15.TabIndex = 128
        Me.Label15.Text = "Remain : "
        '
        'txt_pallet_size
        '
        Me.txt_pallet_size.Enabled = False
        Me.txt_pallet_size.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_size.Location = New System.Drawing.Point(887, 252)
        Me.txt_pallet_size.Name = "txt_pallet_size"
        Me.txt_pallet_size.Size = New System.Drawing.Size(53, 23)
        Me.txt_pallet_size.TabIndex = 127
        Me.txt_pallet_size.Text = "0"
        Me.txt_pallet_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.White
        Me.Label16.Location = New System.Drawing.Point(865, 255)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(16, 16)
        Me.Label16.TabIndex = 126
        Me.Label16.Text = "/"
        '
        'txt_pallet_unit
        '
        Me.txt_pallet_unit.Enabled = False
        Me.txt_pallet_unit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_unit.Location = New System.Drawing.Point(806, 252)
        Me.txt_pallet_unit.Name = "txt_pallet_unit"
        Me.txt_pallet_unit.Size = New System.Drawing.Size(53, 23)
        Me.txt_pallet_unit.TabIndex = 125
        Me.txt_pallet_unit.Text = "0"
        Me.txt_pallet_unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label18.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.White
        Me.Label18.Location = New System.Drawing.Point(701, 255)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(99, 16)
        Me.Label18.TabIndex = 124
        Me.Label18.Text = "Pallet / Size : "
        '
        'txt_output_qty
        '
        Me.txt_output_qty.AutoSize = True
        Me.txt_output_qty.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_output_qty.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_output_qty.ForeColor = System.Drawing.Color.Yellow
        Me.txt_output_qty.Location = New System.Drawing.Point(1035, 78)
        Me.txt_output_qty.Name = "txt_output_qty"
        Me.txt_output_qty.Size = New System.Drawing.Size(37, 39)
        Me.txt_output_qty.TabIndex = 137
        Me.txt_output_qty.Text = "0"
        '
        'cb_filter_output
        '
        Me.cb_filter_output.AutoSize = True
        Me.cb_filter_output.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cb_filter_output.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cb_filter_output.ForeColor = System.Drawing.Color.White
        Me.cb_filter_output.Location = New System.Drawing.Point(23, 91)
        Me.cb_filter_output.Name = "cb_filter_output"
        Me.cb_filter_output.Size = New System.Drawing.Size(15, 14)
        Me.cb_filter_output.TabIndex = 135
        Me.cb_filter_output.UseVisualStyleBackColor = False
        '
        'txt_hrs_start
        '
        Me.txt_hrs_start.Enabled = False
        Me.txt_hrs_start.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_hrs_start.Location = New System.Drawing.Point(206, 83)
        Me.txt_hrs_start.Name = "txt_hrs_start"
        Me.txt_hrs_start.Size = New System.Drawing.Size(43, 30)
        Me.txt_hrs_start.TabIndex = 134
        '
        'txt_hrs_end
        '
        Me.txt_hrs_end.Enabled = False
        Me.txt_hrs_end.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_hrs_end.Location = New System.Drawing.Point(295, 83)
        Me.txt_hrs_end.Name = "txt_hrs_end"
        Me.txt_hrs_end.Size = New System.Drawing.Size(43, 30)
        Me.txt_hrs_end.TabIndex = 133
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label19.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.White
        Me.Label19.Location = New System.Drawing.Point(876, 87)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(139, 23)
        Me.Label19.TabIndex = 132
        Me.Label19.Text = "Output / Hrs."
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.White
        Me.Label20.Location = New System.Drawing.Point(255, 85)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(34, 23)
        Me.Label20.TabIndex = 131
        Me.Label20.Text = "To"
        '
        'DateOutput
        '
        Me.DateOutput.CustomFormat = ""
        Me.DateOutput.Enabled = False
        Me.DateOutput.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DateOutput.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOutput.Location = New System.Drawing.Point(44, 83)
        Me.DateOutput.Name = "DateOutput"
        Me.DateOutput.Size = New System.Drawing.Size(151, 30)
        Me.DateOutput.TabIndex = 130
        '
        'Label21
        '
        Me.Label21.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label21.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label21.Location = New System.Drawing.Point(12, 75)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(1084, 45)
        Me.Label21.TabIndex = 136
        '
        'Frm_Packing_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 611)
        Me.Controls.Add(Me.txt_output_qty)
        Me.Controls.Add(Me.cb_filter_output)
        Me.Controls.Add(Me.txt_hrs_start)
        Me.Controls.Add(Me.txt_hrs_end)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.DateOutput)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.txt_pallet_remain)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txt_pallet_size)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txt_pallet_unit)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.txt_change_pl)
        Me.Controls.Add(Me.txt_change_wo)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txt_tray_qty)
        Me.Controls.Add(Me.txt_tray_remain)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txt_unit_remain)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txt_tray_no)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.btn_close_box)
        Me.Controls.Add(Me.pb_shopfloor)
        Me.Controls.Add(Me.dg_shopfloor)
        Me.Controls.Add(Me.txt_serial_no)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.txt_unit_size)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txt_qty_unit)
        Me.Controls.Add(Me.unit)
        Me.Controls.Add(Me.txt_pallet)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txt_wo_remain)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txt_wo_size)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_wo_qty)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txt_model_no)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_work_order)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lb_project)
        Me.Controls.Add(Me.lb_emp_name)
        Me.Controls.Add(Me.pb_emp)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Packing_Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Packing"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dg_shopfloor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_hrs_start, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_hrs_end, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lb_project As Label
    Friend WithEvents lb_emp_name As Label
    Friend WithEvents pb_emp As PictureBox
    Friend WithEvents lb_title_page As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_wo_remain As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_wo_size As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_wo_qty As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_model_no As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_work_order As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_pallet As TextBox
    Friend WithEvents unit As Label
    Friend WithEvents txt_qty_unit As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txt_unit_size As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txt_serial_no As TextBox
    Friend WithEvents pb_shopfloor As ProgressBar
    Friend WithEvents dg_shopfloor As DataGridView
    Friend WithEvents btn_close_box As Button
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_tray_no As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txt_unit_remain As TextBox
    Friend WithEvents txt_tray_remain As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txt_tray_qty As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txt_change_wo As Button
    Friend WithEvents txt_change_pl As Button
    Friend WithEvents txt_pallet_remain As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents txt_pallet_size As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txt_pallet_unit As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txt_output_qty As Label
    Friend WithEvents cb_filter_output As CheckBox
    Friend WithEvents txt_hrs_start As NumericUpDown
    Friend WithEvents txt_hrs_end As NumericUpDown
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents DateOutput As DateTimePicker
    Friend WithEvents Label21 As Label
End Class
