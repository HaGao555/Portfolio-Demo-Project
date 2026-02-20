<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Shop_Floor_Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Shop_Floor_Main))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lb_emp_name = New System.Windows.Forms.Label()
        Me.pb_emp = New System.Windows.Forms.PictureBox()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.txt_shop_order = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_model_no = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_wo_qty = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_wo_size = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_wo_remain = New System.Windows.Forms.TextBox()
        Me.txt_model_des = New System.Windows.Forms.TextBox()
        Me.txt_spec_no = New System.Windows.Forms.TextBox()
        Me.lb_project = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txt_serial_no = New System.Windows.Forms.TextBox()
        Me.txt_packet = New System.Windows.Forms.TextBox()
        Me.txt_len = New System.Windows.Forms.TextBox()
        Me.txt_prefix_spec = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txt_seq_serial = New System.Windows.Forms.TextBox()
        Me.txt_seq_packet = New System.Windows.Forms.TextBox()
        Me.txt_seq_lens = New System.Windows.Forms.TextBox()
        Me.dg_shopfloor = New System.Windows.Forms.DataGridView()
        Me.pb_shopfloor = New System.Windows.Forms.ProgressBar()
        Me.btn_ifs = New System.Windows.Forms.Button()
        Me.btn_clear_serial = New System.Windows.Forms.Button()
        Me.cb_prefix_lens = New System.Windows.Forms.CheckBox()
        Me.cb_prefix_packet = New System.Windows.Forms.CheckBox()
        Me.cb_prefix_serial = New System.Windows.Forms.CheckBox()
        Me.DateOutput = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_hrs_end = New System.Windows.Forms.NumericUpDown()
        Me.txt_hrs_start = New System.Windows.Forms.NumericUpDown()
        Me.cb_filter_output = New System.Windows.Forms.CheckBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txt_output_qty = New System.Windows.Forms.Label()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.dg_shopfloor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_hrs_end, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txt_hrs_start, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 589)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1108, 22)
        Me.StatusStrip1.TabIndex = 1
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
        'lb_emp_name
        '
        Me.lb_emp_name.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lb_emp_name.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_emp_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_emp_name.ForeColor = System.Drawing.Color.White
        Me.lb_emp_name.Location = New System.Drawing.Point(354, 26)
        Me.lb_emp_name.Name = "lb_emp_name"
        Me.lb_emp_name.Size = New System.Drawing.Size(700, 40)
        Me.lb_emp_name.TabIndex = 40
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
        Me.pb_emp.TabIndex = 39
        Me.pb_emp.TabStop = False
        '
        'lb_title_page
        '
        Me.lb_title_page.AutoSize = True
        Me.lb_title_page.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_title_page.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_title_page.ForeColor = System.Drawing.Color.White
        Me.lb_title_page.Location = New System.Drawing.Point(12, 35)
        Me.lb_title_page.Name = "lb_title_page"
        Me.lb_title_page.Size = New System.Drawing.Size(113, 23)
        Me.lb_title_page.TabIndex = 38
        Me.lb_title_page.Text = "Shop Floor"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1108, 44)
        Me.Label1.TabIndex = 37
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ForwardToolStripMenuItem, Me.BackToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1108, 24)
        Me.MenuStrip1.TabIndex = 41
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
        'txt_shop_order
        '
        Me.txt_shop_order.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_shop_order.Location = New System.Drawing.Point(122, 154)
        Me.txt_shop_order.Name = "txt_shop_order"
        Me.txt_shop_order.Size = New System.Drawing.Size(212, 24)
        Me.txt_shop_order.TabIndex = 43
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(20, 157)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 16)
        Me.Label5.TabIndex = 42
        Me.Label5.Text = "Work Order : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 130)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 16)
        Me.Label2.TabIndex = 44
        Me.Label2.Text = "Model Detail"
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 136)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(1084, 185)
        Me.Label3.TabIndex = 45
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(395, 157)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 16)
        Me.Label4.TabIndex = 46
        Me.Label4.Text = "Model : "
        '
        'txt_model_no
        '
        Me.txt_model_no.Enabled = False
        Me.txt_model_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_model_no.Location = New System.Drawing.Point(460, 154)
        Me.txt_model_no.Name = "txt_model_no"
        Me.txt_model_no.Size = New System.Drawing.Size(212, 24)
        Me.txt_model_no.TabIndex = 47
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(709, 157)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 16)
        Me.Label6.TabIndex = 48
        Me.Label6.Text = "Order Q'ty : "
        '
        'txt_wo_qty
        '
        Me.txt_wo_qty.Enabled = False
        Me.txt_wo_qty.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_qty.Location = New System.Drawing.Point(804, 154)
        Me.txt_wo_qty.Name = "txt_wo_qty"
        Me.txt_wo_qty.Size = New System.Drawing.Size(53, 23)
        Me.txt_wo_qty.TabIndex = 49
        Me.txt_wo_qty.Text = "0"
        Me.txt_wo_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(863, 157)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 16)
        Me.Label7.TabIndex = 50
        Me.Label7.Text = "/"
        '
        'txt_wo_size
        '
        Me.txt_wo_size.Enabled = False
        Me.txt_wo_size.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_size.Location = New System.Drawing.Point(885, 154)
        Me.txt_wo_size.Name = "txt_wo_size"
        Me.txt_wo_size.Size = New System.Drawing.Size(53, 23)
        Me.txt_wo_size.TabIndex = 51
        Me.txt_wo_size.Text = "0"
        Me.txt_wo_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(948, 157)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 16)
        Me.Label8.TabIndex = 52
        Me.Label8.Text = "Remain : "
        '
        'txt_wo_remain
        '
        Me.txt_wo_remain.Enabled = False
        Me.txt_wo_remain.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo_remain.Location = New System.Drawing.Point(1022, 154)
        Me.txt_wo_remain.Name = "txt_wo_remain"
        Me.txt_wo_remain.Size = New System.Drawing.Size(53, 23)
        Me.txt_wo_remain.TabIndex = 53
        Me.txt_wo_remain.Text = "0"
        Me.txt_wo_remain.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_model_des
        '
        Me.txt_model_des.Enabled = False
        Me.txt_model_des.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_model_des.Location = New System.Drawing.Point(460, 195)
        Me.txt_model_des.Name = "txt_model_des"
        Me.txt_model_des.Size = New System.Drawing.Size(212, 24)
        Me.txt_model_des.TabIndex = 54
        '
        'txt_spec_no
        '
        Me.txt_spec_no.Enabled = False
        Me.txt_spec_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_spec_no.Location = New System.Drawing.Point(122, 195)
        Me.txt_spec_no.Name = "txt_spec_no"
        Me.txt_spec_no.Size = New System.Drawing.Size(212, 24)
        Me.txt_spec_no.TabIndex = 57
        '
        'lb_project
        '
        Me.lb_project.AutoSize = True
        Me.lb_project.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_project.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_project.ForeColor = System.Drawing.Color.White
        Me.lb_project.Location = New System.Drawing.Point(132, 35)
        Me.lb_project.Name = "lb_project"
        Me.lb_project.Size = New System.Drawing.Size(96, 23)
        Me.lb_project.TabIndex = 73
        Me.lb_project.Text = "(Project)"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.White
        Me.Label16.Location = New System.Drawing.Point(360, 198)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(94, 16)
        Me.Label16.TabIndex = 75
        Me.Label16.Text = "Model Desc : "
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.White
        Me.Label17.Location = New System.Drawing.Point(22, 198)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(94, 16)
        Me.Label17.TabIndex = 76
        Me.Label17.Text = "Model Spec : "
        '
        'txt_serial_no
        '
        Me.txt_serial_no.BackColor = System.Drawing.SystemColors.Window
        Me.txt_serial_no.Enabled = False
        Me.txt_serial_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_serial_no.Location = New System.Drawing.Point(804, 238)
        Me.txt_serial_no.Name = "txt_serial_no"
        Me.txt_serial_no.Size = New System.Drawing.Size(233, 24)
        Me.txt_serial_no.TabIndex = 77
        '
        'txt_packet
        '
        Me.txt_packet.Enabled = False
        Me.txt_packet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_packet.Location = New System.Drawing.Point(460, 238)
        Me.txt_packet.Name = "txt_packet"
        Me.txt_packet.Size = New System.Drawing.Size(174, 24)
        Me.txt_packet.TabIndex = 80
        '
        'txt_len
        '
        Me.txt_len.Enabled = False
        Me.txt_len.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_len.Location = New System.Drawing.Point(122, 237)
        Me.txt_len.Name = "txt_len"
        Me.txt_len.Size = New System.Drawing.Size(174, 24)
        Me.txt_len.TabIndex = 82
        '
        'txt_prefix_spec
        '
        Me.txt_prefix_spec.Enabled = False
        Me.txt_prefix_spec.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_prefix_spec.Location = New System.Drawing.Point(804, 195)
        Me.txt_prefix_spec.Name = "txt_prefix_spec"
        Me.txt_prefix_spec.Size = New System.Drawing.Size(271, 24)
        Me.txt_prefix_spec.TabIndex = 83
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.White
        Me.Label21.Location = New System.Drawing.Point(705, 198)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(93, 16)
        Me.Label21.TabIndex = 84
        Me.Label21.Text = "Prefix Spec : "
        '
        'txt_seq_serial
        '
        Me.txt_seq_serial.Enabled = False
        Me.txt_seq_serial.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_seq_serial.Location = New System.Drawing.Point(1043, 238)
        Me.txt_seq_serial.Name = "txt_seq_serial"
        Me.txt_seq_serial.Size = New System.Drawing.Size(32, 23)
        Me.txt_seq_serial.TabIndex = 85
        Me.txt_seq_serial.Text = "3"
        Me.txt_seq_serial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_seq_packet
        '
        Me.txt_seq_packet.Enabled = False
        Me.txt_seq_packet.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_seq_packet.Location = New System.Drawing.Point(640, 238)
        Me.txt_seq_packet.Name = "txt_seq_packet"
        Me.txt_seq_packet.Size = New System.Drawing.Size(32, 23)
        Me.txt_seq_packet.TabIndex = 86
        Me.txt_seq_packet.Text = "2"
        Me.txt_seq_packet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txt_seq_lens
        '
        Me.txt_seq_lens.Enabled = False
        Me.txt_seq_lens.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_seq_lens.Location = New System.Drawing.Point(302, 237)
        Me.txt_seq_lens.Name = "txt_seq_lens"
        Me.txt_seq_lens.Size = New System.Drawing.Size(32, 23)
        Me.txt_seq_lens.TabIndex = 87
        Me.txt_seq_lens.Text = "1"
        Me.txt_seq_lens.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dg_shopfloor
        '
        Me.dg_shopfloor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_shopfloor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_shopfloor.Location = New System.Drawing.Point(12, 331)
        Me.dg_shopfloor.Name = "dg_shopfloor"
        Me.dg_shopfloor.Size = New System.Drawing.Size(1084, 255)
        Me.dg_shopfloor.TabIndex = 88
        '
        'pb_shopfloor
        '
        Me.pb_shopfloor.Location = New System.Drawing.Point(374, 447)
        Me.pb_shopfloor.Name = "pb_shopfloor"
        Me.pb_shopfloor.Size = New System.Drawing.Size(362, 23)
        Me.pb_shopfloor.TabIndex = 89
        Me.pb_shopfloor.Visible = False
        '
        'btn_ifs
        '
        Me.btn_ifs.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_ifs.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_ifs.Image = CType(resources.GetObject("btn_ifs.Image"), System.Drawing.Image)
        Me.btn_ifs.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_ifs.Location = New System.Drawing.Point(885, 277)
        Me.btn_ifs.Name = "btn_ifs"
        Me.btn_ifs.Size = New System.Drawing.Size(190, 32)
        Me.btn_ifs.TabIndex = 93
        Me.btn_ifs.Text = "       Change Work Order"
        Me.btn_ifs.UseVisualStyleBackColor = True
        '
        'btn_clear_serial
        '
        Me.btn_clear_serial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_clear_serial.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_clear_serial.Image = CType(resources.GetObject("btn_clear_serial.Image"), System.Drawing.Image)
        Me.btn_clear_serial.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_clear_serial.Location = New System.Drawing.Point(750, 277)
        Me.btn_clear_serial.Name = "btn_clear_serial"
        Me.btn_clear_serial.Size = New System.Drawing.Size(129, 32)
        Me.btn_clear_serial.TabIndex = 94
        Me.btn_clear_serial.Text = "       Clear Serial"
        Me.btn_clear_serial.UseVisualStyleBackColor = True
        '
        'cb_prefix_lens
        '
        Me.cb_prefix_lens.AutoSize = True
        Me.cb_prefix_lens.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cb_prefix_lens.Checked = True
        Me.cb_prefix_lens.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb_prefix_lens.Enabled = False
        Me.cb_prefix_lens.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cb_prefix_lens.ForeColor = System.Drawing.Color.White
        Me.cb_prefix_lens.Location = New System.Drawing.Point(49, 240)
        Me.cb_prefix_lens.Name = "cb_prefix_lens"
        Me.cb_prefix_lens.Size = New System.Drawing.Size(70, 20)
        Me.cb_prefix_lens.TabIndex = 96
        Me.cb_prefix_lens.Text = "Lens : "
        Me.cb_prefix_lens.UseVisualStyleBackColor = False
        '
        'cb_prefix_packet
        '
        Me.cb_prefix_packet.AutoSize = True
        Me.cb_prefix_packet.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cb_prefix_packet.Checked = True
        Me.cb_prefix_packet.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb_prefix_packet.Enabled = False
        Me.cb_prefix_packet.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cb_prefix_packet.ForeColor = System.Drawing.Color.White
        Me.cb_prefix_packet.Location = New System.Drawing.Point(374, 240)
        Me.cb_prefix_packet.Name = "cb_prefix_packet"
        Me.cb_prefix_packet.Size = New System.Drawing.Size(84, 20)
        Me.cb_prefix_packet.TabIndex = 97
        Me.cb_prefix_packet.Text = "Packet : "
        Me.cb_prefix_packet.UseVisualStyleBackColor = False
        '
        'cb_prefix_serial
        '
        Me.cb_prefix_serial.AutoSize = True
        Me.cb_prefix_serial.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cb_prefix_serial.Checked = True
        Me.cb_prefix_serial.CheckState = System.Windows.Forms.CheckState.Checked
        Me.cb_prefix_serial.Enabled = False
        Me.cb_prefix_serial.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cb_prefix_serial.ForeColor = System.Drawing.Color.White
        Me.cb_prefix_serial.Location = New System.Drawing.Point(706, 240)
        Me.cb_prefix_serial.Name = "cb_prefix_serial"
        Me.cb_prefix_serial.Size = New System.Drawing.Size(96, 20)
        Me.cb_prefix_serial.TabIndex = 98
        Me.cb_prefix_serial.Text = "Serial No : "
        Me.cb_prefix_serial.UseVisualStyleBackColor = False
        '
        'DateOutput
        '
        Me.DateOutput.CustomFormat = ""
        Me.DateOutput.Enabled = False
        Me.DateOutput.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.DateOutput.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateOutput.Location = New System.Drawing.Point(44, 86)
        Me.DateOutput.Name = "DateOutput"
        Me.DateOutput.Size = New System.Drawing.Size(151, 30)
        Me.DateOutput.TabIndex = 101
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(255, 88)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(34, 23)
        Me.Label9.TabIndex = 103
        Me.Label9.Text = "To"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.White
        Me.Label10.Location = New System.Drawing.Point(876, 89)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(139, 23)
        Me.Label10.TabIndex = 105
        Me.Label10.Text = "Output / Hrs."
        '
        'txt_hrs_end
        '
        Me.txt_hrs_end.Enabled = False
        Me.txt_hrs_end.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_hrs_end.Location = New System.Drawing.Point(295, 86)
        Me.txt_hrs_end.Name = "txt_hrs_end"
        Me.txt_hrs_end.Size = New System.Drawing.Size(43, 30)
        Me.txt_hrs_end.TabIndex = 107
        '
        'txt_hrs_start
        '
        Me.txt_hrs_start.Enabled = False
        Me.txt_hrs_start.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_hrs_start.Location = New System.Drawing.Point(206, 86)
        Me.txt_hrs_start.Name = "txt_hrs_start"
        Me.txt_hrs_start.Size = New System.Drawing.Size(43, 30)
        Me.txt_hrs_start.TabIndex = 108
        '
        'cb_filter_output
        '
        Me.cb_filter_output.AutoSize = True
        Me.cb_filter_output.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.cb_filter_output.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.cb_filter_output.ForeColor = System.Drawing.Color.White
        Me.cb_filter_output.Location = New System.Drawing.Point(23, 94)
        Me.cb_filter_output.Name = "cb_filter_output"
        Me.cb_filter_output.Size = New System.Drawing.Size(15, 14)
        Me.cb_filter_output.TabIndex = 109
        Me.cb_filter_output.UseVisualStyleBackColor = False
        '
        'Label11
        '
        Me.Label11.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label11.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label11.Location = New System.Drawing.Point(12, 78)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(1084, 45)
        Me.Label11.TabIndex = 110
        '
        'txt_output_qty
        '
        Me.txt_output_qty.AutoSize = True
        Me.txt_output_qty.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.txt_output_qty.Font = New System.Drawing.Font("Tahoma", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_output_qty.ForeColor = System.Drawing.Color.Yellow
        Me.txt_output_qty.Location = New System.Drawing.Point(1035, 81)
        Me.txt_output_qty.Name = "txt_output_qty"
        Me.txt_output_qty.Size = New System.Drawing.Size(37, 39)
        Me.txt_output_qty.TabIndex = 111
        Me.txt_output_qty.Text = "0"
        '
        'Frm_Shop_Floor_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 611)
        Me.Controls.Add(Me.txt_output_qty)
        Me.Controls.Add(Me.cb_filter_output)
        Me.Controls.Add(Me.txt_hrs_start)
        Me.Controls.Add(Me.txt_hrs_end)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.DateOutput)
        Me.Controls.Add(Me.cb_prefix_serial)
        Me.Controls.Add(Me.cb_prefix_packet)
        Me.Controls.Add(Me.cb_prefix_lens)
        Me.Controls.Add(Me.btn_clear_serial)
        Me.Controls.Add(Me.btn_ifs)
        Me.Controls.Add(Me.pb_shopfloor)
        Me.Controls.Add(Me.txt_seq_lens)
        Me.Controls.Add(Me.txt_seq_packet)
        Me.Controls.Add(Me.txt_seq_serial)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.txt_prefix_spec)
        Me.Controls.Add(Me.txt_len)
        Me.Controls.Add(Me.txt_packet)
        Me.Controls.Add(Me.txt_serial_no)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.lb_project)
        Me.Controls.Add(Me.txt_spec_no)
        Me.Controls.Add(Me.txt_model_des)
        Me.Controls.Add(Me.txt_wo_remain)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txt_wo_size)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_wo_qty)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txt_model_no)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_shop_order)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lb_emp_name)
        Me.Controls.Add(Me.pb_emp)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.dg_shopfloor)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label11)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Frm_Shop_Floor_Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Shop Floor"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.dg_shopfloor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_hrs_end, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txt_hrs_start, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lb_emp_name As Label
    Friend WithEvents pb_emp As PictureBox
    Friend WithEvents lb_title_page As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txt_shop_order As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_model_no As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_wo_qty As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_wo_size As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_wo_remain As TextBox
    Friend WithEvents txt_model_des As TextBox
    Friend WithEvents txt_spec_no As TextBox
    Friend WithEvents lb_project As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents txt_serial_no As TextBox
    Friend WithEvents txt_packet As TextBox
    Friend WithEvents txt_len As TextBox
    Friend WithEvents txt_prefix_spec As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txt_seq_serial As TextBox
    Friend WithEvents txt_seq_packet As TextBox
    Friend WithEvents txt_seq_lens As TextBox
    Friend WithEvents dg_shopfloor As DataGridView
    Friend WithEvents pb_shopfloor As ProgressBar
    Friend WithEvents btn_ifs As Button
    Friend WithEvents btn_clear_serial As Button
    Friend WithEvents cb_prefix_lens As CheckBox
    Friend WithEvents cb_prefix_packet As CheckBox
    Friend WithEvents cb_prefix_serial As CheckBox
    Friend WithEvents DateOutput As DateTimePicker
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_hrs_end As NumericUpDown
    Friend WithEvents txt_hrs_start As NumericUpDown
    Friend WithEvents cb_filter_output As CheckBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txt_output_qty As Label
End Class
