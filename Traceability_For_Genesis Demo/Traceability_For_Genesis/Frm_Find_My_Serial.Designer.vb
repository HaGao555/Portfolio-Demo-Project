<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Find_My_Serial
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Find_My_Serial))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ForwardToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BackToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_wo = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_serial_no = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btn_find = New System.Windows.Forms.Button()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pb_serial = New System.Windows.Forms.ProgressBar()
        Me.dg_serial = New System.Windows.Forms.DataGridView()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.dg_serial, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ForwardToolStripMenuItem, Me.BackToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 24)
        Me.MenuStrip1.TabIndex = 137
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
        Me.Label1.Size = New System.Drawing.Size(800, 62)
        Me.Label1.TabIndex = 143
        '
        'txt_wo
        '
        Me.txt_wo.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_wo.Location = New System.Drawing.Point(12, 51)
        Me.txt_wo.Name = "txt_wo"
        Me.txt_wo.Size = New System.Drawing.Size(187, 24)
        Me.txt_wo.TabIndex = 148
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(9, 32)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 16)
        Me.Label2.TabIndex = 147
        Me.Label2.Text = "Work Order : "
        '
        'txt_serial_no
        '
        Me.txt_serial_no.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_serial_no.Location = New System.Drawing.Point(205, 51)
        Me.txt_serial_no.Name = "txt_serial_no"
        Me.txt_serial_no.Size = New System.Drawing.Size(187, 24)
        Me.txt_serial_no.TabIndex = 146
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(202, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 16)
        Me.Label4.TabIndex = 145
        Me.Label4.Text = "Serial : "
        '
        'btn_find
        '
        Me.btn_find.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_find.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_find.Image = CType(resources.GetObject("btn_find.Image"), System.Drawing.Image)
        Me.btn_find.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_find.Location = New System.Drawing.Point(398, 43)
        Me.btn_find.Name = "btn_find"
        Me.btn_find.Size = New System.Drawing.Size(79, 32)
        Me.btn_find.TabIndex = 144
        Me.btn_find.Text = "       Find"
        Me.btn_find.UseVisualStyleBackColor = True
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 428)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(800, 22)
        Me.StatusStrip1.TabIndex = 149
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
        'pb_serial
        '
        Me.pb_serial.Location = New System.Drawing.Point(217, 243)
        Me.pb_serial.Name = "pb_serial"
        Me.pb_serial.Size = New System.Drawing.Size(362, 23)
        Me.pb_serial.TabIndex = 151
        Me.pb_serial.Visible = False
        '
        'dg_serial
        '
        Me.dg_serial.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_serial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_serial.Location = New System.Drawing.Point(12, 89)
        Me.dg_serial.Name = "dg_serial"
        Me.dg_serial.Size = New System.Drawing.Size(776, 336)
        Me.dg_serial.TabIndex = 150
        '
        'Frm_Find_My_Serial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.pb_serial)
        Me.Controls.Add(Me.dg_serial)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.txt_wo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_serial_no)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btn_find)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Find_My_Serial"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Find My Serial"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.dg_serial, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ForwardToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents BackToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_wo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_serial_no As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btn_find As Button
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents pb_serial As ProgressBar
    Friend WithEvents dg_serial As DataGridView
    Friend WithEvents Timer1 As Timer
End Class
