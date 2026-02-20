<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Quantity_Cutting_Report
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Quantity_Cutting_Report))
        Me.lb_emp_name = New System.Windows.Forms.Label()
        Me.pb_emp = New System.Windows.Forms.PictureBox()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_work_order = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btn_find = New System.Windows.Forms.Button()
        Me.dg_cut = New System.Windows.Forms.DataGridView()
        Me.pb_cut = New System.Windows.Forms.ProgressBar()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_cuted = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_cut_yet = New System.Windows.Forms.TextBox()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.dg_cut, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lb_emp_name
        '
        Me.lb_emp_name.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lb_emp_name.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_emp_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_emp_name.ForeColor = System.Drawing.Color.White
        Me.lb_emp_name.Location = New System.Drawing.Point(360, 27)
        Me.lb_emp_name.Name = "lb_emp_name"
        Me.lb_emp_name.Size = New System.Drawing.Size(700, 40)
        Me.lb_emp_name.TabIndex = 77
        Me.lb_emp_name.Text = "Patiphan  K."
        Me.lb_emp_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb_emp
        '
        Me.pb_emp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pb_emp.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.pb_emp.Location = New System.Drawing.Point(1066, 26)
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
        Me.lb_title_page.Location = New System.Drawing.Point(12, 36)
        Me.lb_title_page.Name = "lb_title_page"
        Me.lb_title_page.Size = New System.Drawing.Size(243, 23)
        Me.lb_title_page.TabIndex = 75
        Me.lb_title_page.Text = "Quantity-Cutting Report"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 676)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1108, 22)
        Me.StatusStrip1.TabIndex = 78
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
        Me.MenuStrip1.TabIndex = 79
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
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1108, 44)
        Me.Label1.TabIndex = 80
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightGray
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(22, 75)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 81
        Me.Label2.Text = "Search"
        '
        'Label3
        '
        Me.Label3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label3.Location = New System.Drawing.Point(12, 81)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(1084, 59)
        Me.Label3.TabIndex = 82
        '
        'txt_work_order
        '
        Me.txt_work_order.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_work_order.Location = New System.Drawing.Point(124, 101)
        Me.txt_work_order.Name = "txt_work_order"
        Me.txt_work_order.Size = New System.Drawing.Size(212, 24)
        Me.txt_work_order.TabIndex = 84
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(22, 104)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 16)
        Me.Label5.TabIndex = 83
        Me.Label5.Text = "Work Order : "
        '
        'btn_find
        '
        Me.btn_find.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_find.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_find.Image = CType(resources.GetObject("btn_find.Image"), System.Drawing.Image)
        Me.btn_find.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_find.Location = New System.Drawing.Point(342, 96)
        Me.btn_find.Name = "btn_find"
        Me.btn_find.Size = New System.Drawing.Size(79, 32)
        Me.btn_find.TabIndex = 128
        Me.btn_find.Text = "       Find"
        Me.btn_find.UseVisualStyleBackColor = True
        '
        'dg_cut
        '
        Me.dg_cut.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_cut.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_cut.Location = New System.Drawing.Point(12, 147)
        Me.dg_cut.Name = "dg_cut"
        Me.dg_cut.Size = New System.Drawing.Size(1084, 482)
        Me.dg_cut.TabIndex = 129
        '
        'pb_cut
        '
        Me.pb_cut.Location = New System.Drawing.Point(373, 377)
        Me.pb_cut.Name = "pb_cut"
        Me.pb_cut.Size = New System.Drawing.Size(362, 23)
        Me.pb_cut.TabIndex = 130
        Me.pb_cut.Visible = False
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label4.Location = New System.Drawing.Point(0, 632)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(1108, 44)
        Me.Label4.TabIndex = 131
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(8, 643)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(142, 23)
        Me.Label6.TabIndex = 132
        Me.Label6.Text = "จำนวนที่ตัดแล้ว"
        '
        'txt_cuted
        '
        Me.txt_cuted.Enabled = False
        Me.txt_cuted.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_cuted.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.txt_cuted.Location = New System.Drawing.Point(156, 640)
        Me.txt_cuted.Name = "txt_cuted"
        Me.txt_cuted.Size = New System.Drawing.Size(86, 30)
        Me.txt_cuted.TabIndex = 133
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.White
        Me.Label7.Location = New System.Drawing.Point(297, 643)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(177, 23)
        Me.Label7.TabIndex = 134
        Me.Label7.Text = "จำนวนที่ยังไม่ได้ตัด"
        '
        'txt_cut_yet
        '
        Me.txt_cut_yet.Enabled = False
        Me.txt_cut_yet.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_cut_yet.ForeColor = System.Drawing.Color.Red
        Me.txt_cut_yet.Location = New System.Drawing.Point(480, 640)
        Me.txt_cut_yet.Name = "txt_cut_yet"
        Me.txt_cut_yet.Size = New System.Drawing.Size(86, 30)
        Me.txt_cut_yet.TabIndex = 135
        '
        'Frm_Quantity_Cutting_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 698)
        Me.Controls.Add(Me.txt_cut_yet)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_cuted)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.pb_cut)
        Me.Controls.Add(Me.dg_cut)
        Me.Controls.Add(Me.btn_find)
        Me.Controls.Add(Me.txt_work_order)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lb_emp_name)
        Me.Controls.Add(Me.pb_emp)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Quantity_Cutting_Report"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Quantity-Cutting Report"
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.dg_cut, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lb_emp_name As Label
    Friend WithEvents pb_emp As PictureBox
    Friend WithEvents lb_title_page As Label
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_work_order As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btn_find As Button
    Friend WithEvents dg_cut As DataGridView
    Friend WithEvents pb_cut As ProgressBar
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_cuted As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_cut_yet As TextBox
End Class
