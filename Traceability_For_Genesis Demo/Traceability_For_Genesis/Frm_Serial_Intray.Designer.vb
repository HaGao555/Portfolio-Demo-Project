<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Serial_Intray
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Serial_Intray))
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.toolStripStatusLabelVersion = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelSpacer = New System.Windows.Forms.ToolStripStatusLabel()
        Me.toolStripStatusLabelTime = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_pallet = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_tray = New System.Windows.Forms.TextBox()
        Me.pb_serial = New System.Windows.Forms.ProgressBar()
        Me.dg_serial = New System.Windows.Forms.DataGridView()
        Me.btn_find = New System.Windows.Forms.Button()
        Me.btn_insert_serial = New System.Windows.Forms.Button()
        Me.btn_print_tag = New System.Windows.Forms.Button()
        Me.StatusStrip1.SuspendLayout()
        CType(Me.dg_serial, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.toolStripStatusLabelVersion, Me.toolStripStatusLabelSpacer, Me.toolStripStatusLabelTime})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 428)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(800, 22)
        Me.StatusStrip1.TabIndex = 3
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
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(800, 62)
        Me.Label1.TabIndex = 116
        '
        'txt_pallet
        '
        Me.txt_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_pallet.Location = New System.Drawing.Point(22, 27)
        Me.txt_pallet.Name = "txt_pallet"
        Me.txt_pallet.Size = New System.Drawing.Size(212, 24)
        Me.txt_pallet.TabIndex = 118
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(19, 8)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(57, 16)
        Me.Label5.TabIndex = 117
        Me.Label5.Text = "Pallet : "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(237, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(50, 16)
        Me.Label2.TabIndex = 119
        Me.Label2.Text = "Tray : "
        '
        'txt_tray
        '
        Me.txt_tray.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_tray.Location = New System.Drawing.Point(240, 27)
        Me.txt_tray.Name = "txt_tray"
        Me.txt_tray.Size = New System.Drawing.Size(77, 24)
        Me.txt_tray.TabIndex = 120
        '
        'pb_serial
        '
        Me.pb_serial.Location = New System.Drawing.Point(209, 230)
        Me.pb_serial.Name = "pb_serial"
        Me.pb_serial.Size = New System.Drawing.Size(362, 23)
        Me.pb_serial.TabIndex = 123
        Me.pb_serial.Visible = False
        '
        'dg_serial
        '
        Me.dg_serial.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dg_serial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_serial.Location = New System.Drawing.Point(12, 65)
        Me.dg_serial.Name = "dg_serial"
        Me.dg_serial.Size = New System.Drawing.Size(776, 360)
        Me.dg_serial.TabIndex = 122
        '
        'btn_find
        '
        Me.btn_find.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_find.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_find.Image = CType(resources.GetObject("btn_find.Image"), System.Drawing.Image)
        Me.btn_find.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_find.Location = New System.Drawing.Point(323, 19)
        Me.btn_find.Name = "btn_find"
        Me.btn_find.Size = New System.Drawing.Size(79, 32)
        Me.btn_find.TabIndex = 121
        Me.btn_find.Text = "       Find"
        Me.btn_find.UseVisualStyleBackColor = True
        '
        'btn_insert_serial
        '
        Me.btn_insert_serial.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_insert_serial.Enabled = False
        Me.btn_insert_serial.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_insert_serial.Image = CType(resources.GetObject("btn_insert_serial.Image"), System.Drawing.Image)
        Me.btn_insert_serial.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_insert_serial.Location = New System.Drawing.Point(408, 19)
        Me.btn_insert_serial.Name = "btn_insert_serial"
        Me.btn_insert_serial.Size = New System.Drawing.Size(163, 32)
        Me.btn_insert_serial.TabIndex = 124
        Me.btn_insert_serial.Text = "       Insert New Serial"
        Me.btn_insert_serial.UseVisualStyleBackColor = True
        '
        'btn_print_tag
        '
        Me.btn_print_tag.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_print_tag.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_print_tag.Image = CType(resources.GetObject("btn_print_tag.Image"), System.Drawing.Image)
        Me.btn_print_tag.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_print_tag.Location = New System.Drawing.Point(625, 19)
        Me.btn_print_tag.Name = "btn_print_tag"
        Me.btn_print_tag.Size = New System.Drawing.Size(163, 32)
        Me.btn_print_tag.TabIndex = 125
        Me.btn_print_tag.Text = "       Print Tag Label"
        Me.btn_print_tag.UseVisualStyleBackColor = True
        '
        'Frm_Serial_Intray
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btn_print_tag)
        Me.Controls.Add(Me.btn_insert_serial)
        Me.Controls.Add(Me.pb_serial)
        Me.Controls.Add(Me.dg_serial)
        Me.Controls.Add(Me.btn_find)
        Me.Controls.Add(Me.txt_tray)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_pallet)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Serial_Intray"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Genesis | Serial In Tray"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        CType(Me.dg_serial, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents toolStripStatusLabelVersion As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelSpacer As ToolStripStatusLabel
    Friend WithEvents toolStripStatusLabelTime As ToolStripStatusLabel
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_pallet As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_tray As TextBox
    Friend WithEvents pb_serial As ProgressBar
    Friend WithEvents dg_serial As DataGridView
    Friend WithEvents btn_find As Button
    Friend WithEvents btn_insert_serial As Button
    Friend WithEvents btn_print_tag As Button
End Class
