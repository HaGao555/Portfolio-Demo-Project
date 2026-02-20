<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_FTA_Calculate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_FTA_Calculate))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_PARENT_PART_NO = New System.Windows.Forms.TextBox()
        Me.Btn_Export = New System.Windows.Forms.Button()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_Profit_Unit = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_Transportation_Cost = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_FOB_Price = New System.Windows.Forms.TextBox()
        Me.Chk_USD = New System.Windows.Forms.CheckBox()
        Me.Chk_THB = New System.Windows.Forms.CheckBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_LAST_APPROVE_DATE = New System.Windows.Forms.DateTimePicker()
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.Btn_Reset = New System.Windows.Forms.Button()
        Me.Btn_Reload = New System.Windows.Forms.Button()
        Me.Chk_LAST_APPROVE_DATE = New System.Windows.Forms.CheckBox()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Bth_IFS = New System.Windows.Forms.Button()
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
        Me.Label1.Size = New System.Drawing.Size(142, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "FTA Caculate"
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label5.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label5.Location = New System.Drawing.Point(-8, 30)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(294, 534)
        Me.Label5.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label4.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 46)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 18)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Parent Part No"
        '
        'txt_PARENT_PART_NO
        '
        Me.txt_PARENT_PART_NO.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_PARENT_PART_NO.Location = New System.Drawing.Point(12, 67)
        Me.txt_PARENT_PART_NO.Name = "txt_PARENT_PART_NO"
        Me.txt_PARENT_PART_NO.Size = New System.Drawing.Size(167, 29)
        Me.txt_PARENT_PART_NO.TabIndex = 9
        '
        'Btn_Export
        '
        Me.Btn_Export.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Export.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Export.Image = CType(resources.GetObject("Btn_Export.Image"), System.Drawing.Image)
        Me.Btn_Export.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Export.Location = New System.Drawing.Point(172, 395)
        Me.Btn_Export.Name = "Btn_Export"
        Me.Btn_Export.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Export.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Export.TabIndex = 13
        Me.Btn_Export.Text = "     Export"
        Me.Btn_Export.UseVisualStyleBackColor = False
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(550, 283)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(256, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 659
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
        Me.DG_Master.Location = New System.Drawing.Point(337, 55)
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
        Me.DG_Master.Size = New System.Drawing.Size(676, 485)
        Me.DG_Master.TabIndex = 658
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 161)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(74, 18)
        Me.Label3.TabIndex = 661
        Me.Label3.Text = "Profit / Unit"
        '
        'txt_Profit_Unit
        '
        Me.txt_Profit_Unit.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Profit_Unit.Location = New System.Drawing.Point(12, 182)
        Me.txt_Profit_Unit.Name = "txt_Profit_Unit"
        Me.txt_Profit_Unit.Size = New System.Drawing.Size(255, 29)
        Me.txt_Profit_Unit.TabIndex = 660
        Me.txt_Profit_Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label6.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 220)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(157, 18)
        Me.Label6.TabIndex = 663
        Me.Label6.Text = "Transportation Cost / Unit"
        '
        'txt_Transportation_Cost
        '
        Me.txt_Transportation_Cost.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Transportation_Cost.Location = New System.Drawing.Point(12, 241)
        Me.txt_Transportation_Cost.Name = "txt_Transportation_Cost"
        Me.txt_Transportation_Cost.Size = New System.Drawing.Size(255, 29)
        Me.txt_Transportation_Cost.TabIndex = 662
        Me.txt_Transportation_Cost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label7.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 278)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(69, 18)
        Me.Label7.TabIndex = 665
        Me.Label7.Text = "FOB Price"
        '
        'txt_FOB_Price
        '
        Me.txt_FOB_Price.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_FOB_Price.Location = New System.Drawing.Point(12, 299)
        Me.txt_FOB_Price.Name = "txt_FOB_Price"
        Me.txt_FOB_Price.Size = New System.Drawing.Size(255, 29)
        Me.txt_FOB_Price.TabIndex = 664
        Me.txt_FOB_Price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Chk_USD
        '
        Me.Chk_USD.BackColor = System.Drawing.SystemColors.Control
        Me.Chk_USD.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_USD.Location = New System.Drawing.Point(175, 341)
        Me.Chk_USD.Name = "Chk_USD"
        Me.Chk_USD.Size = New System.Drawing.Size(69, 37)
        Me.Chk_USD.TabIndex = 666
        Me.Chk_USD.Text = "USD"
        Me.Chk_USD.UseVisualStyleBackColor = False
        '
        'Chk_THB
        '
        Me.Chk_THB.BackColor = System.Drawing.SystemColors.Control
        Me.Chk_THB.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_THB.Location = New System.Drawing.Point(92, 341)
        Me.Chk_THB.Name = "Chk_THB"
        Me.Chk_THB.Size = New System.Drawing.Size(69, 37)
        Me.Chk_THB.TabIndex = 667
        Me.Chk_THB.Text = "THB"
        Me.Chk_THB.UseVisualStyleBackColor = False
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.SystemColors.Control
        Me.Label8.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.Image = CType(resources.GetObject("Label8.Image"), System.Drawing.Image)
        Me.Label8.Location = New System.Drawing.Point(14, 341)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 37)
        Me.Label8.TabIndex = 668
        '
        'Label9
        '
        Me.Label9.BackColor = System.Drawing.SystemColors.Control
        Me.Label9.Location = New System.Drawing.Point(12, 339)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(255, 42)
        Me.Label9.TabIndex = 669
        '
        'txt_LAST_APPROVE_DATE
        '
        Me.txt_LAST_APPROVE_DATE.CustomFormat = "yyyy/MM/dd"
        Me.txt_LAST_APPROVE_DATE.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_LAST_APPROVE_DATE.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_LAST_APPROVE_DATE.Location = New System.Drawing.Point(12, 124)
        Me.txt_LAST_APPROVE_DATE.Name = "txt_LAST_APPROVE_DATE"
        Me.txt_LAST_APPROVE_DATE.Size = New System.Drawing.Size(255, 29)
        Me.txt_LAST_APPROVE_DATE.TabIndex = 671
        Me.txt_LAST_APPROVE_DATE.Value = New Date(2024, 1, 1, 0, 0, 0, 0)
        '
        'Btn_Search
        '
        Me.Btn_Search.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Search.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(71, 395)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Search.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Search.TabIndex = 672
        Me.Btn_Search.Text = "     ค้นหา"
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'Btn_Reset
        '
        Me.Btn_Reset.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Reset.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Reset.Image = CType(resources.GetObject("Btn_Reset.Image"), System.Drawing.Image)
        Me.Btn_Reset.Location = New System.Drawing.Point(9, 395)
        Me.Btn_Reset.Name = "Btn_Reset"
        Me.Btn_Reset.Size = New System.Drawing.Size(47, 39)
        Me.Btn_Reset.TabIndex = 675
        Me.Btn_Reset.UseVisualStyleBackColor = False
        '
        'Btn_Reload
        '
        Me.Btn_Reload.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Reload.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Reload.Image = CType(resources.GetObject("Btn_Reload.Image"), System.Drawing.Image)
        Me.Btn_Reload.Location = New System.Drawing.Point(288, 53)
        Me.Btn_Reload.Name = "Btn_Reload"
        Me.Btn_Reload.Size = New System.Drawing.Size(47, 39)
        Me.Btn_Reload.TabIndex = 676
        Me.Btn_Reload.UseVisualStyleBackColor = False
        '
        'Chk_LAST_APPROVE_DATE
        '
        Me.Chk_LAST_APPROVE_DATE.AutoSize = True
        Me.Chk_LAST_APPROVE_DATE.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Chk_LAST_APPROVE_DATE.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_LAST_APPROVE_DATE.Location = New System.Drawing.Point(12, 102)
        Me.Chk_LAST_APPROVE_DATE.Name = "Chk_LAST_APPROVE_DATE"
        Me.Chk_LAST_APPROVE_DATE.Size = New System.Drawing.Size(135, 22)
        Me.Chk_LAST_APPROVE_DATE.TabIndex = 677
        Me.Chk_LAST_APPROVE_DATE.Text = "Last Approve Date"
        Me.Chk_LAST_APPROVE_DATE.UseVisualStyleBackColor = False
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "icons8-excel-26.png")
        Me.ImageList1.Images.SetKeyName(1, "icons8-trash-26.png")
        Me.ImageList1.Images.SetKeyName(2, "icons8-edit-26.png")
        '
        'Bth_IFS
        '
        Me.Bth_IFS.BackColor = System.Drawing.Color.MistyRose
        Me.Bth_IFS.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Bth_IFS.Image = CType(resources.GetObject("Bth_IFS.Image"), System.Drawing.Image)
        Me.Bth_IFS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Bth_IFS.Location = New System.Drawing.Point(185, 57)
        Me.Bth_IFS.Name = "Bth_IFS"
        Me.Bth_IFS.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Bth_IFS.Size = New System.Drawing.Size(95, 39)
        Me.Bth_IFS.TabIndex = 678
        Me.Bth_IFS.Text = "     IFS"
        Me.Bth_IFS.UseVisualStyleBackColor = False
        '
        'Frm_FTA_Calculate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 561)
        Me.ControlBox = False
        Me.Controls.Add(Me.Bth_IFS)
        Me.Controls.Add(Me.Chk_LAST_APPROVE_DATE)
        Me.Controls.Add(Me.Btn_Reload)
        Me.Controls.Add(Me.Btn_Reset)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.txt_LAST_APPROVE_DATE)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Chk_THB)
        Me.Controls.Add(Me.Chk_USD)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_FOB_Price)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txt_Transportation_Cost)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txt_Profit_Unit)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.Btn_Export)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_PARENT_PART_NO)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.DG_Master)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_FTA_Calculate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FTA Calculate"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_PARENT_PART_NO As TextBox
    Friend WithEvents Btn_Export As Button
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_Profit_Unit As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_Transportation_Cost As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_FOB_Price As TextBox
    Friend WithEvents Chk_USD As CheckBox
    Friend WithEvents Chk_THB As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_LAST_APPROVE_DATE As DateTimePicker
    Friend WithEvents Btn_Search As Button
    Friend WithEvents Btn_Reset As Button
    Friend WithEvents Btn_Reload As Button
    Friend WithEvents Chk_LAST_APPROVE_DATE As CheckBox
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents Bth_IFS As Button
End Class
