<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Master_Line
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Master_Line))
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txt_line = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_status = New System.Windows.Forms.ComboBox()
        Me.btn_save = New System.Windows.Forms.Button()
        Me.btn_search = New System.Windows.Forms.Button()
        Me.dg_model_ifs = New System.Windows.Forms.DataGridView()
        Me.btn_save_edit = New System.Windows.Forms.Button()
        Me.pb_line = New System.Windows.Forms.ProgressBar()
        Me.lb_alert_line = New System.Windows.Forms.Label()
        Me.lb_alert_status = New System.Windows.Forms.Label()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btn_cancel = New System.Windows.Forms.Button()
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Left
        Me.Label5.Location = New System.Drawing.Point(0, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(301, 631)
        Me.Label5.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 23)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Line : "
        '
        'txt_line
        '
        Me.txt_line.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_line.Location = New System.Drawing.Point(16, 35)
        Me.txt_line.Name = "txt_line"
        Me.txt_line.Size = New System.Drawing.Size(269, 30)
        Me.txt_line.TabIndex = 11
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(12, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(90, 23)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Status : "
        '
        'txt_status
        '
        Me.txt_status.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_status.FormattingEnabled = True
        Me.txt_status.Items.AddRange(New Object() {" ", "Active", "Inactive"})
        Me.txt_status.Location = New System.Drawing.Point(16, 108)
        Me.txt_status.Name = "txt_status"
        Me.txt_status.Size = New System.Drawing.Size(269, 31)
        Me.txt_status.TabIndex = 15
        '
        'btn_save
        '
        Me.btn_save.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_save.Image = CType(resources.GetObject("btn_save.Image"), System.Drawing.Image)
        Me.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_save.Location = New System.Drawing.Point(99, 587)
        Me.btn_save.Name = "btn_save"
        Me.btn_save.Size = New System.Drawing.Size(83, 32)
        Me.btn_save.TabIndex = 26
        Me.btn_save.Text = "       Save"
        Me.btn_save.UseVisualStyleBackColor = True
        '
        'btn_search
        '
        Me.btn_search.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_search.Image = CType(resources.GetObject("btn_search.Image"), System.Drawing.Image)
        Me.btn_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_search.Location = New System.Drawing.Point(188, 587)
        Me.btn_search.Name = "btn_search"
        Me.btn_search.Size = New System.Drawing.Size(97, 32)
        Me.btn_search.TabIndex = 27
        Me.btn_search.Text = "       Search"
        Me.btn_search.UseVisualStyleBackColor = True
        '
        'dg_model_ifs
        '
        Me.dg_model_ifs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_model_ifs.Location = New System.Drawing.Point(310, 9)
        Me.dg_model_ifs.Name = "dg_model_ifs"
        Me.dg_model_ifs.Size = New System.Drawing.Size(745, 610)
        Me.dg_model_ifs.TabIndex = 28
        '
        'btn_save_edit
        '
        Me.btn_save_edit.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_save_edit.Image = CType(resources.GetObject("btn_save_edit.Image"), System.Drawing.Image)
        Me.btn_save_edit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_save_edit.Location = New System.Drawing.Point(69, 587)
        Me.btn_save_edit.Name = "btn_save_edit"
        Me.btn_save_edit.Size = New System.Drawing.Size(113, 32)
        Me.btn_save_edit.TabIndex = 29
        Me.btn_save_edit.Text = "       Save Edit"
        Me.btn_save_edit.UseVisualStyleBackColor = True
        Me.btn_save_edit.Visible = False
        '
        'pb_line
        '
        Me.pb_line.Location = New System.Drawing.Point(550, 302)
        Me.pb_line.Name = "pb_line"
        Me.pb_line.Size = New System.Drawing.Size(262, 23)
        Me.pb_line.TabIndex = 30
        Me.pb_line.Visible = False
        '
        'lb_alert_line
        '
        Me.lb_alert_line.AutoSize = True
        Me.lb_alert_line.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_alert_line.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_alert_line.ForeColor = System.Drawing.Color.Red
        Me.lb_alert_line.Location = New System.Drawing.Point(87, 12)
        Me.lb_alert_line.Name = "lb_alert_line"
        Me.lb_alert_line.Size = New System.Drawing.Size(155, 19)
        Me.lb_alert_line.TabIndex = 31
        Me.lb_alert_line.Text = "Please fill in the line."
        Me.lb_alert_line.Visible = False
        '
        'lb_alert_status
        '
        Me.lb_alert_status.AutoSize = True
        Me.lb_alert_status.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_alert_status.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.lb_alert_status.ForeColor = System.Drawing.Color.Red
        Me.lb_alert_status.Location = New System.Drawing.Point(108, 85)
        Me.lb_alert_status.Name = "lb_alert_status"
        Me.lb_alert_status.Size = New System.Drawing.Size(171, 19)
        Me.lb_alert_status.TabIndex = 32
        Me.lb_alert_status.Text = "Please fill in the status."
        Me.lb_alert_status.Visible = False
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "icons8-bin-100.png")
        Me.ImageList1.Images.SetKeyName(1, "icons8-cut-100.png")
        '
        'btn_cancel
        '
        Me.btn_cancel.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_cancel.Image = CType(resources.GetObject("btn_cancel.Image"), System.Drawing.Image)
        Me.btn_cancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_cancel.Location = New System.Drawing.Point(201, 145)
        Me.btn_cancel.Name = "btn_cancel"
        Me.btn_cancel.Size = New System.Drawing.Size(84, 32)
        Me.btn_cancel.TabIndex = 33
        Me.btn_cancel.Text = "       Cancel"
        Me.btn_cancel.UseVisualStyleBackColor = True
        Me.btn_cancel.Visible = False
        '
        'Frm_Master_Line
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 631)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_cancel)
        Me.Controls.Add(Me.lb_alert_status)
        Me.Controls.Add(Me.lb_alert_line)
        Me.Controls.Add(Me.pb_line)
        Me.Controls.Add(Me.dg_model_ifs)
        Me.Controls.Add(Me.btn_search)
        Me.Controls.Add(Me.txt_status)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txt_line)
        Me.Controls.Add(Me.btn_save)
        Me.Controls.Add(Me.btn_save_edit)
        Me.Controls.Add(Me.Label5)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Master_Line"
        Me.Text = "Master Line"
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_line As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_status As ComboBox
    Friend WithEvents btn_save As Button
    Friend WithEvents btn_search As Button
    Friend WithEvents dg_model_ifs As DataGridView
    Friend WithEvents btn_save_edit As Button
    Friend WithEvents pb_line As ProgressBar
    Friend WithEvents lb_alert_line As Label
    Friend WithEvents lb_alert_status As Label
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btn_cancel As Button
End Class
