<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Model_Config_Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Model_Config_Main))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ModelConfigToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.LineToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.lb_emp_name = New System.Windows.Forms.Label()
        Me.pb_emp = New System.Windows.Forms.PictureBox()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.StatusStrip1.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 699)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(1064, 22)
        Me.StatusStrip1.TabIndex = 0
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
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ModelConfigToolStripMenuItem, Me.MasterToolStripMenuItem, Me.ForwardToolStripMenuItem, Me.BackToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1064, 24)
        Me.MenuStrip1.TabIndex = 2
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ModelConfigToolStripMenuItem
        '
        Me.ModelConfigToolStripMenuItem.Image = CType(resources.GetObject("ModelConfigToolStripMenuItem.Image"), System.Drawing.Image)
        Me.ModelConfigToolStripMenuItem.Name = "ModelConfigToolStripMenuItem"
        Me.ModelConfigToolStripMenuItem.Size = New System.Drawing.Size(108, 20)
        Me.ModelConfigToolStripMenuItem.Text = "Model Config"
        '
        'MasterToolStripMenuItem
        '
        Me.MasterToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LineToolStripMenuItem})
        Me.MasterToolStripMenuItem.Image = CType(resources.GetObject("MasterToolStripMenuItem.Image"), System.Drawing.Image)
        Me.MasterToolStripMenuItem.Name = "MasterToolStripMenuItem"
        Me.MasterToolStripMenuItem.Size = New System.Drawing.Size(71, 20)
        Me.MasterToolStripMenuItem.Text = "Master"
        '
        'LineToolStripMenuItem
        '
        Me.LineToolStripMenuItem.Image = CType(resources.GetObject("LineToolStripMenuItem.Image"), System.Drawing.Image)
        Me.LineToolStripMenuItem.Name = "LineToolStripMenuItem"
        Me.LineToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.LineToolStripMenuItem.Text = "Line"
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
        'lb_emp_name
        '
        Me.lb_emp_name.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_emp_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_emp_name.ForeColor = System.Drawing.Color.White
        Me.lb_emp_name.Location = New System.Drawing.Point(309, 26)
        Me.lb_emp_name.Name = "lb_emp_name"
        Me.lb_emp_name.Size = New System.Drawing.Size(700, 40)
        Me.lb_emp_name.TabIndex = 36
        Me.lb_emp_name.Text = "Patiphan  K."
        Me.lb_emp_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pb_emp
        '
        Me.pb_emp.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.pb_emp.Location = New System.Drawing.Point(1015, 27)
        Me.pb_emp.Name = "pb_emp"
        Me.pb_emp.Size = New System.Drawing.Size(40, 40)
        Me.pb_emp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pb_emp.TabIndex = 35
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
        Me.lb_title_page.Size = New System.Drawing.Size(136, 23)
        Me.lb_title_page.TabIndex = 34
        Me.lb_title_page.Text = "Model Config"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1064, 44)
        Me.Label1.TabIndex = 33
        '
        'Frm_Model_Config_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 721)
        Me.Controls.Add(Me.lb_emp_name)
        Me.Controls.Add(Me.pb_emp)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "Frm_Model_Config_Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Model Config Main"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.pb_emp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents Timer1 As Timer
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ModelConfigToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LineToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lb_emp_name As Label
    Friend WithEvents pb_emp As PictureBox
    Friend WithEvents lb_title_page As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
End Class
