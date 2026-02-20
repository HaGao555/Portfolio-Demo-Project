<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_History_Import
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
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_History_Import))
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Chk_From_Date = New System.Windows.Forms.CheckBox()
        Me.txt_From_Date = New System.Windows.Forms.DateTimePicker()
        Me.His_Im_Master = New System.Windows.Forms.DataGridView()
        Me.ProgressBar_DGV_Header = New System.Windows.Forms.ProgressBar()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Btn_Search = New System.Windows.Forms.Button()
        Me.GroupBox2.SuspendLayout()
        CType(Me.His_Im_Master, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox2.Controls.Add(Me.Chk_From_Date)
        Me.GroupBox2.Controls.Add(Me.txt_From_Date)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(154, 48)
        Me.GroupBox2.TabIndex = 699
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = " "
        '
        'Chk_From_Date
        '
        Me.Chk_From_Date.AutoSize = True
        Me.Chk_From_Date.Location = New System.Drawing.Point(10, 0)
        Me.Chk_From_Date.Name = "Chk_From_Date"
        Me.Chk_From_Date.Size = New System.Drawing.Size(88, 17)
        Me.Chk_From_Date.TabIndex = 533
        Me.Chk_From_Date.Text = "Month Import"
        Me.Chk_From_Date.UseVisualStyleBackColor = True
        '
        'txt_From_Date
        '
        Me.txt_From_Date.CustomFormat = "yyyy/MM"
        Me.txt_From_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_From_Date.Location = New System.Drawing.Point(10, 20)
        Me.txt_From_Date.Name = "txt_From_Date"
        Me.txt_From_Date.Size = New System.Drawing.Size(132, 20)
        Me.txt_From_Date.TabIndex = 531
        Me.txt_From_Date.Value = New Date(2024, 8, 1, 0, 0, 0, 0)
        '
        'His_Im_Master
        '
        Me.His_Im_Master.AllowUserToAddRows = False
        Me.His_Im_Master.AllowUserToDeleteRows = False
        Me.His_Im_Master.AllowUserToResizeRows = False
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.Black
        Me.His_Im_Master.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle16
        Me.His_Im_Master.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.His_Im_Master.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.His_Im_Master.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.His_Im_Master.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.LightGray
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle17.Padding = New System.Windows.Forms.Padding(0, 1, 0, 1)
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.GradientInactiveCaption
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.His_Im_Master.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.His_Im_Master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.His_Im_Master.Cursor = System.Windows.Forms.Cursors.Hand
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.His_Im_Master.DefaultCellStyle = DataGridViewCellStyle18
        Me.His_Im_Master.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.His_Im_Master.EnableHeadersVisualStyles = False
        Me.His_Im_Master.GridColor = System.Drawing.Color.Gainsboro
        Me.His_Im_Master.Location = New System.Drawing.Point(12, 66)
        Me.His_Im_Master.Name = "His_Im_Master"
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.ActiveCaption
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        DataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.His_Im_Master.RowHeadersDefaultCellStyle = DataGridViewCellStyle19
        Me.His_Im_Master.RowHeadersVisible = False
        Me.His_Im_Master.RowHeadersWidth = 50
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle20.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle20.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.His_Im_Master.RowsDefaultCellStyle = DataGridViewCellStyle20
        Me.His_Im_Master.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.His_Im_Master.Size = New System.Drawing.Size(452, 539)
        Me.His_Im_Master.TabIndex = 709
        '
        'ProgressBar_DGV_Header
        '
        Me.ProgressBar_DGV_Header.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ProgressBar_DGV_Header.Location = New System.Drawing.Point(129, 298)
        Me.ProgressBar_DGV_Header.Name = "ProgressBar_DGV_Header"
        Me.ProgressBar_DGV_Header.Size = New System.Drawing.Size(219, 20)
        Me.ProgressBar_DGV_Header.TabIndex = 712
        Me.ProgressBar_DGV_Header.Visible = False
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "delete.png")
        '
        'Btn_Search
        '
        Me.Btn_Search.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Btn_Search.BackColor = System.Drawing.Color.LightGray
        Me.Btn_Search.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn_Search.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Search.Image = CType(resources.GetObject("Btn_Search.Image"), System.Drawing.Image)
        Me.Btn_Search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.Location = New System.Drawing.Point(172, 29)
        Me.Btn_Search.Name = "Btn_Search"
        Me.Btn_Search.Size = New System.Drawing.Size(91, 31)
        Me.Btn_Search.TabIndex = 713
        Me.Btn_Search.Text = "      SEARCH"
        Me.Btn_Search.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Search.UseVisualStyleBackColor = False
        '
        'Frm_History_Import
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(476, 617)
        Me.Controls.Add(Me.Btn_Search)
        Me.Controls.Add(Me.ProgressBar_DGV_Header)
        Me.Controls.Add(Me.His_Im_Master)
        Me.Controls.Add(Me.GroupBox2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_History_Import"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "History Import"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.His_Im_Master, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Chk_From_Date As CheckBox
    Friend WithEvents txt_From_Date As DateTimePicker
    Friend WithEvents His_Im_Master As DataGridView
    Friend WithEvents ProgressBar_DGV_Header As ProgressBar
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents Btn_Search As Button
End Class
