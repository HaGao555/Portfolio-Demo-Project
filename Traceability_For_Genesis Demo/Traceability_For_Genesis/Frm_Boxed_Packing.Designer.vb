<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Boxed_Packing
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Boxed_Packing))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lb_project = New System.Windows.Forms.Label()
        Me.lb_emp_name = New System.Windows.Forms.Label()
        Me.pb_emp = New System.Windows.Forms.PictureBox()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_main_pallet = New System.Windows.Forms.TextBox()
        Me.btn_mix_pallet = New System.Windows.Forms.Button()
        Me.txt_pallet_total = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_pallet_size = New System.Windows.Forms.TextBox()
        Me.dg_pallet_list = New System.Windows.Forms.DataGridView()
        Me.btn_set_main_pallet = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dg_serial_list = New System.Windows.Forms.DataGridView()
        Me.dg_serial_tray = New System.Windows.Forms.DataGridView()
        Me.dg_serial_pack = New System.Windows.Forms.DataGridView()
        Me.txt_tray = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_serial = New System.Windows.Forms.TextBox()
        Me.btn_change_pallet = New System.Windows.Forms.Button()
        Me.btn_change_tray = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.pb_pallet_list = New System.Windows.Forms.ProgressBar()
        Me.pb_serial_list = New System.Windows.Forms.ProgressBar()
        Me.pb_serial_tray = New System.Windows.Forms.ProgressBar()
        Me.pb_serial_pack = New System.Windows.Forms.ProgressBar()
        Me.txt_pallet_pack = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.btn_confirm_close = New System.Windows.Forms.Button()
        Me.lb_pallet_status = New System.Windows.Forms.Label()
        Me.btn_confirm_close_pallet = New System.Windows.Forms.Button()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dg_pallet_list, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dg_serial_list, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dg_serial_tray, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dg_serial_pack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ForwardToolStripMenuItem, Me.BackToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1108, 24)
        Me.MenuStrip1.TabIndex = 43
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
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 589)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1108, 22)
        Me.StatusStrip1.TabIndex = 44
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
        'lb_project
        '
        Me.lb_project.AutoSize = True
        Me.lb_project.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_project.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_project.ForeColor = System.Drawing.Color.White
        Me.lb_project.Location = New System.Drawing.Point(170, 34)
        Me.lb_project.Name = "lb_project"
        Me.lb_project.Size = New System.Drawing.Size(96, 23)
        Me.lb_project.TabIndex = 83
        Me.lb_project.Text = "(Project)"
        '
        'lb_emp_name
        '
        Me.lb_emp_name.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lb_emp_name.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_emp_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_emp_name.ForeColor = System.Drawing.Color.White
        Me.lb_emp_name.Location = New System.Drawing.Point(445, 26)
        Me.lb_emp_name.Name = "lb_emp_name"
        Me.lb_emp_name.Size = New System.Drawing.Size(612, 40)
        Me.lb_emp_name.TabIndex = 82
        Me.lb_emp_name.Text = "Patiphan  K."
        Me.lb_emp_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb_emp
        '
        Me.pb_emp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pb_emp.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.pb_emp.Location = New System.Drawing.Point(1063, 26)
        Me.pb_emp.Name = "pb_emp"
        Me.pb_emp.Size = New System.Drawing.Size(40, 40)
        Me.pb_emp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pb_emp.TabIndex = 81
        Me.pb_emp.TabStop = False
        '
        'lb_title_page
        '
        Me.lb_title_page.AutoSize = True
        Me.lb_title_page.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_title_page.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_title_page.ForeColor = System.Drawing.Color.White
        Me.lb_title_page.Location = New System.Drawing.Point(15, 34)
        Me.lb_title_page.Name = "lb_title_page"
        Me.lb_title_page.Size = New System.Drawing.Size(149, 23)
        Me.lb_title_page.TabIndex = 80
        Me.lb_title_page.Text = "Boxed Packing"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1108, 44)
        Me.Label1.TabIndex = 79
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(1084, 55)
        Me.Label3.TabIndex = 84
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(78, 16)
        Me.Label2.TabIndex = 85
        Me.Label2.Text = "Main Pallet"
        '
        'txt_main_pallet
        '
        Me.txt_main_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_main_pallet.Location = New System.Drawing.Point(22, 97)
        Me.txt_main_pallet.Name = "txt_main_pallet"
        Me.txt_main_pallet.Size = New System.Drawing.Size(212, 24)
        Me.txt_main_pallet.TabIndex = 86
        '
        'btn_mix_pallet
        '
        Me.btn_mix_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_mix_pallet.Enabled = False
        Me.btn_mix_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_mix_pallet.Image = CType(resources.GetObject("btn_mix_pallet.Image"), System.Drawing.Image)
        Me.btn_mix_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_mix_pallet.Location = New System.Drawing.Point(497, 92)
        Me.btn_mix_pallet.Name = "btn_mix_pallet"
        Me.btn_mix_pallet.Size = New System.Drawing.Size(104, 32)
        Me.btn_mix_pallet.TabIndex = 112
        Me.btn_mix_pallet.Text = "       Mix Pallet"
        Me.btn_mix_pallet.UseVisualStyleBackColor = True
        '
        'txt_pallet_total
        '
        Me.txt_pallet_total.Enabled = False
        Me.txt_pallet_total.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_total.Location = New System.Drawing.Point(930, 97)
        Me.txt_pallet_total.Name = "txt_pallet_total"
        Me.txt_pallet_total.Size = New System.Drawing.Size(64, 23)
        Me.txt_pallet_total.TabIndex = 114
        Me.txt_pallet_total.Text = "0"
        Me.txt_pallet_total.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(837, 100)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 16)
        Me.Label8.TabIndex = 113
        Me.Label8.Text = "Pallet Size : "
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(1000, 99)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(16, 16)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "/"
        '
        'txt_pallet_size
        '
        Me.txt_pallet_size.Enabled = False
        Me.txt_pallet_size.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_size.Location = New System.Drawing.Point(1022, 97)
        Me.txt_pallet_size.Name = "txt_pallet_size"
        Me.txt_pallet_size.Size = New System.Drawing.Size(64, 23)
        Me.txt_pallet_size.TabIndex = 116
        Me.txt_pallet_size.Text = "0"
        Me.txt_pallet_size.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'dg_pallet_list
        '
        Me.dg_pallet_list.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_pallet_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_pallet_list.Location = New System.Drawing.Point(12, 157)
        Me.dg_pallet_list.Name = "dg_pallet_list"
        Me.dg_pallet_list.Size = New System.Drawing.Size(445, 97)
        Me.dg_pallet_list.TabIndex = 117
        '
        'btn_set_main_pallet
        '
        Me.btn_set_main_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_set_main_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_set_main_pallet.Image = CType(resources.GetObject("btn_set_main_pallet.Image"), System.Drawing.Image)
        Me.btn_set_main_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_set_main_pallet.Location = New System.Drawing.Point(240, 92)
        Me.btn_set_main_pallet.Name = "btn_set_main_pallet"
        Me.btn_set_main_pallet.Size = New System.Drawing.Size(112, 32)
        Me.btn_set_main_pallet.TabIndex = 118
        Me.btn_set_main_pallet.Text = "       Pack Pallet"
        Me.btn_set_main_pallet.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.LightGray
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.Location = New System.Drawing.Point(19, 138)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(71, 16)
        Me.Label5.TabIndex = 119
        Me.Label5.Text = "Pallet List"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.LightGray
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(19, 257)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 16)
        Me.Label6.TabIndex = 120
        Me.Label6.Text = "Serial List"
        '
        'dg_serial_list
        '
        Me.dg_serial_list.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_serial_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_serial_list.Location = New System.Drawing.Point(12, 276)
        Me.dg_serial_list.Name = "dg_serial_list"
        Me.dg_serial_list.Size = New System.Drawing.Size(445, 310)
        Me.dg_serial_list.TabIndex = 121
        '
        'dg_serial_tray
        '
        Me.dg_serial_tray.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_serial_tray.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_serial_tray.Location = New System.Drawing.Point(463, 206)
        Me.dg_serial_tray.Name = "dg_serial_tray"
        Me.dg_serial_tray.Size = New System.Drawing.Size(386, 337)
        Me.dg_serial_tray.TabIndex = 122
        '
        'dg_serial_pack
        '
        Me.dg_serial_pack.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_serial_pack.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_serial_pack.Location = New System.Drawing.Point(855, 206)
        Me.dg_serial_pack.Name = "dg_serial_pack"
        Me.dg_serial_pack.Size = New System.Drawing.Size(241, 337)
        Me.dg_serial_pack.TabIndex = 123
        '
        'txt_tray
        '
        Me.txt_tray.Enabled = False
        Me.txt_tray.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray.Location = New System.Drawing.Point(632, 176)
        Me.txt_tray.Name = "txt_tray"
        Me.txt_tray.Size = New System.Drawing.Size(53, 24)
        Me.txt_tray.TabIndex = 124
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.LightGray
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(460, 138)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(124, 16)
        Me.Label7.TabIndex = 125
        Me.Label7.Text = "waiting packaging"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.LightGray
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.Location = New System.Drawing.Point(852, 138)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(54, 16)
        Me.Label9.TabIndex = 127
        Me.Label9.Text = "Packed"
        '
        'txt_serial
        '
        Me.txt_serial.Enabled = False
        Me.txt_serial.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_serial.Location = New System.Drawing.Point(855, 176)
        Me.txt_serial.Name = "txt_serial"
        Me.txt_serial.Size = New System.Drawing.Size(178, 24)
        Me.txt_serial.TabIndex = 126
        '
        'btn_change_pallet
        '
        Me.btn_change_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_change_pallet.Enabled = False
        Me.btn_change_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_change_pallet.Image = CType(resources.GetObject("btn_change_pallet.Image"), System.Drawing.Image)
        Me.btn_change_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_change_pallet.Location = New System.Drawing.Point(358, 92)
        Me.btn_change_pallet.Name = "btn_change_pallet"
        Me.btn_change_pallet.Size = New System.Drawing.Size(133, 32)
        Me.btn_change_pallet.TabIndex = 128
        Me.btn_change_pallet.Text = "       Change Pallet"
        Me.btn_change_pallet.UseVisualStyleBackColor = True
        '
        'btn_change_tray
        '
        Me.btn_change_tray.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_change_tray.Enabled = False
        Me.btn_change_tray.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_change_tray.Image = CType(resources.GetObject("btn_change_tray.Image"), System.Drawing.Image)
        Me.btn_change_tray.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_change_tray.Location = New System.Drawing.Point(723, 168)
        Me.btn_change_tray.Name = "btn_change_tray"
        Me.btn_change_tray.Size = New System.Drawing.Size(126, 32)
        Me.btn_change_tray.TabIndex = 129
        Me.btn_change_tray.Text = "       Change Tray"
        Me.btn_change_tray.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "icons8-bin-100.png")
        '
        'pb_pallet_list
        '
        Me.pb_pallet_list.Location = New System.Drawing.Point(117, 193)
        Me.pb_pallet_list.Name = "pb_pallet_list"
        Me.pb_pallet_list.Size = New System.Drawing.Size(223, 23)
        Me.pb_pallet_list.TabIndex = 130
        Me.pb_pallet_list.Visible = False
        '
        'pb_serial_list
        '
        Me.pb_serial_list.Location = New System.Drawing.Point(117, 423)
        Me.pb_serial_list.Name = "pb_serial_list"
        Me.pb_serial_list.Size = New System.Drawing.Size(223, 23)
        Me.pb_serial_list.TabIndex = 131
        Me.pb_serial_list.Visible = False
        '
        'pb_serial_tray
        '
        Me.pb_serial_tray.Location = New System.Drawing.Point(548, 367)
        Me.pb_serial_tray.Name = "pb_serial_tray"
        Me.pb_serial_tray.Size = New System.Drawing.Size(223, 23)
        Me.pb_serial_tray.TabIndex = 132
        Me.pb_serial_tray.Visible = False
        '
        'pb_serial_pack
        '
        Me.pb_serial_pack.Location = New System.Drawing.Point(902, 366)
        Me.pb_serial_pack.Name = "pb_serial_pack"
        Me.pb_serial_pack.Size = New System.Drawing.Size(144, 23)
        Me.pb_serial_pack.TabIndex = 133
        Me.pb_serial_pack.Visible = False
        '
        'txt_pallet_pack
        '
        Me.txt_pallet_pack.Enabled = False
        Me.txt_pallet_pack.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet_pack.Location = New System.Drawing.Point(463, 176)
        Me.txt_pallet_pack.Name = "txt_pallet_pack"
        Me.txt_pallet_pack.Size = New System.Drawing.Size(143, 24)
        Me.txt_pallet_pack.TabIndex = 134
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.LightGray
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.Location = New System.Drawing.Point(463, 157)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(44, 16)
        Me.Label10.TabIndex = 135
        Me.Label10.Text = "Pallet"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.LightGray
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label11.Location = New System.Drawing.Point(612, 179)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(14, 16)
        Me.Label11.TabIndex = 136
        Me.Label11.Text = "-"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.LightGray
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label12.Location = New System.Drawing.Point(629, 157)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(37, 16)
        Me.Label12.TabIndex = 137
        Me.Label12.Text = "Tray"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.LightGray
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label13.Location = New System.Drawing.Point(852, 157)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(44, 16)
        Me.Label13.TabIndex = 138
        Me.Label13.Text = "Serial"
        '
        'btn_confirm_close
        '
        Me.btn_confirm_close.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_confirm_close.Enabled = False
        Me.btn_confirm_close.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_confirm_close.Image = CType(resources.GetObject("btn_confirm_close.Image"), System.Drawing.Image)
        Me.btn_confirm_close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_confirm_close.Location = New System.Drawing.Point(777, 550)
        Me.btn_confirm_close.Name = "btn_confirm_close"
        Me.btn_confirm_close.Size = New System.Drawing.Size(148, 32)
        Me.btn_confirm_close.TabIndex = 139
        Me.btn_confirm_close.Text = "       Confirm Close"
        Me.btn_confirm_close.UseVisualStyleBackColor = True
        Me.btn_confirm_close.Visible = False
        '
        'lb_pallet_status
        '
        Me.lb_pallet_status.AutoSize = True
        Me.lb_pallet_status.BackColor = System.Drawing.Color.LightGray
        Me.lb_pallet_status.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_pallet_status.Location = New System.Drawing.Point(463, 550)
        Me.lb_pallet_status.Name = "lb_pallet_status"
        Me.lb_pallet_status.Size = New System.Drawing.Size(161, 25)
        Me.lb_pallet_status.TabIndex = 140
        Me.lb_pallet_status.Text = "สถานะ Pallet : "
        '
        'btn_confirm_close_pallet
        '
        Me.btn_confirm_close_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_confirm_close_pallet.Enabled = False
        Me.btn_confirm_close_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_confirm_close_pallet.Image = CType(resources.GetObject("btn_confirm_close_pallet.Image"), System.Drawing.Image)
        Me.btn_confirm_close_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_confirm_close_pallet.Location = New System.Drawing.Point(931, 550)
        Me.btn_confirm_close_pallet.Name = "btn_confirm_close_pallet"
        Me.btn_confirm_close_pallet.Size = New System.Drawing.Size(165, 32)
        Me.btn_confirm_close_pallet.TabIndex = 141
        Me.btn_confirm_close_pallet.Text = "       Confirm Close Pallet"
        Me.btn_confirm_close_pallet.UseVisualStyleBackColor = True
        '
        'Frm_Boxed_Packing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 611)
        Me.Controls.Add(Me.btn_confirm_close_pallet)
        Me.Controls.Add(Me.lb_pallet_status)
        Me.Controls.Add(Me.btn_confirm_close)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txt_pallet_pack)
        Me.Controls.Add(Me.pb_serial_pack)
        Me.Controls.Add(Me.pb_serial_tray)
        Me.Controls.Add(Me.pb_serial_list)
        Me.Controls.Add(Me.pb_pallet_list)
        Me.Controls.Add(Me.btn_change_tray)
        Me.Controls.Add(Me.btn_change_pallet)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txt_serial)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_tray)
        Me.Controls.Add(Me.dg_serial_pack)
        Me.Controls.Add(Me.dg_serial_tray)
        Me.Controls.Add(Me.dg_serial_list)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btn_set_main_pallet)
        Me.Controls.Add(Me.dg_pallet_list)
        Me.Controls.Add(Me.txt_pallet_size)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_pallet_total)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btn_mix_pallet)
        Me.Controls.Add(Me.txt_main_pallet)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lb_project)
        Me.Controls.Add(Me.lb_emp_name)
        Me.Controls.Add(Me.pb_emp)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Boxed_Packing"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Boxed Packing"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dg_pallet_list, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dg_serial_list, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dg_serial_tray, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dg_serial_pack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lb_project As Label
    Friend WithEvents lb_emp_name As Label
    Friend WithEvents pb_emp As PictureBox
    Friend WithEvents lb_title_page As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_main_pallet As TextBox
    Friend WithEvents btn_mix_pallet As Button
    Friend WithEvents txt_pallet_total As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_pallet_size As TextBox
    Friend WithEvents dg_pallet_list As DataGridView
    Friend WithEvents btn_set_main_pallet As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dg_serial_list As DataGridView
    Friend WithEvents dg_serial_tray As DataGridView
    Friend WithEvents dg_serial_pack As DataGridView
    Friend WithEvents txt_tray As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_serial As TextBox
    Friend WithEvents btn_change_pallet As Button
    Friend WithEvents btn_change_tray As Button
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents pb_pallet_list As ProgressBar
    Friend WithEvents pb_serial_list As ProgressBar
    Friend WithEvents pb_serial_tray As ProgressBar
    Friend WithEvents pb_serial_pack As ProgressBar
    Friend WithEvents txt_pallet_pack As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents btn_confirm_close As Button
    Friend WithEvents lb_pallet_status As Label
    Friend WithEvents btn_confirm_close_pallet As Button
End Class
