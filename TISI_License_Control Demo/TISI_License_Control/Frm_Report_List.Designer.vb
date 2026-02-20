<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Report_List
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Report_List))
        Me.txt_Report_Name = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.all_input_box = New System.Windows.Forms.Label()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.DG_Master = New System.Windows.Forms.DataGridView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.txt_Part_No = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Chk_Im_Date = New System.Windows.Forms.CheckBox()
        Me.txt_Im_Date = New System.Windows.Forms.DateTimePicker()
        Me.btn_Reload = New System.Windows.Forms.Button()
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'txt_Report_Name
        '
        Me.txt_Report_Name.Location = New System.Drawing.Point(25, 39)
        Me.txt_Report_Name.Name = "txt_Report_Name"
        Me.txt_Report_Name.Size = New System.Drawing.Size(271, 20)
        Me.txt_Report_Name.TabIndex = 675
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Location = New System.Drawing.Point(22, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 20)
        Me.Label3.TabIndex = 676
        Me.Label3.Text = "Report Name"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'all_input_box
        '
        Me.all_input_box.BackColor = System.Drawing.SystemColors.ControlLight
        Me.all_input_box.Location = New System.Drawing.Point(12, 9)
        Me.all_input_box.Name = "all_input_box"
        Me.all_input_box.Size = New System.Drawing.Size(876, 59)
        Me.all_input_box.TabIndex = 677
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(243, 249)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(430, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 711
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
        Me.DG_Master.Location = New System.Drawing.Point(12, 82)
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
        Me.DG_Master.Size = New System.Drawing.Size(876, 373)
        Me.DG_Master.TabIndex = 710
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "delete_icon.ico")
        Me.ImageList1.Images.SetKeyName(1, "edit.png")
        Me.ImageList1.Images.SetKeyName(2, "EXX.png")
        '
        'Btn_Search
        '
        Me.Btn_Search.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Search.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(797, 7)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 714
        Me.Btn_Search.Text = "      SEARCH"
        Me.Btn_Search.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'txt_Part_No
        '
        Me.txt_Part_No.Location = New System.Drawing.Point(302, 39)
        Me.txt_Part_No.Name = "txt_Part_No"
        Me.txt_Part_No.Size = New System.Drawing.Size(117, 20)
        Me.txt_Part_No.TabIndex = 715
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label1.Location = New System.Drawing.Point(299, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 20)
        Me.Label1.TabIndex = 716
        Me.Label1.Text = "Part No"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.GroupBox2.Controls.Add(Me.Chk_Im_Date)
        Me.GroupBox2.Controls.Add(Me.txt_Im_Date)
        Me.GroupBox2.Location = New System.Drawing.Point(425, 19)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox2.TabIndex = 717
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = " "
        '
        'Chk_Im_Date
        '
        Me.Chk_Im_Date.AutoSize = True
        Me.Chk_Im_Date.Location = New System.Drawing.Point(10, 0)
        Me.Chk_Im_Date.Name = "Chk_Im_Date"
        Me.Chk_Im_Date.Size = New System.Drawing.Size(88, 17)
        Me.Chk_Im_Date.TabIndex = 533
        Me.Chk_Im_Date.Text = "Month Import"
        Me.Chk_Im_Date.UseVisualStyleBackColor = True
        '
        'txt_Im_Date
        '
        Me.txt_Im_Date.CustomFormat = "yyyy/MM"
        Me.txt_Im_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Im_Date.Location = New System.Drawing.Point(10, 20)
        Me.txt_Im_Date.Name = "txt_Im_Date"
        Me.txt_Im_Date.Size = New System.Drawing.Size(132, 20)
        Me.txt_Im_Date.TabIndex = 531
        Me.txt_Im_Date.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'btn_Reload
        '
        Me.btn_Reload.BackColor = System.Drawing.Color.LightGray
        Me.btn_Reload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_Reload.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_Reload.Image = CType(resources.GetObject("btn_Reload.Image"), System.Drawing.Image)
        Me.btn_Reload.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Reload.Location = New System.Drawing.Point(797, 39)
        Me.btn_Reload.Name = "btn_Reload"
        Me.btn_Reload.Size = New System.Drawing.Size(91, 31)
        Me.btn_Reload.TabIndex = 718
        Me.btn_Reload.Text = "      RELOAD"
        Me.btn_Reload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_Reload.UseVisualStyleBackColor = False
        '
        'Frm_Report_List
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 462)
        Me.Controls.Add(Me.btn_Reload)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.txt_Part_No)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.DG_Master)
        Me.Controls.Add(Me.txt_Report_Name)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.all_input_box)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Report_List"
        Me.Text = "Report List"
        CType(Me.DG_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_Report_Name As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents all_input_box As Label
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents DG_Master As DataGridView
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents Btn_Search As Button
    Friend WithEvents txt_Part_No As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Chk_Im_Date As CheckBox
    Friend WithEvents txt_Im_Date As DateTimePicker
    Friend WithEvents btn_Reload As Button
End Class
