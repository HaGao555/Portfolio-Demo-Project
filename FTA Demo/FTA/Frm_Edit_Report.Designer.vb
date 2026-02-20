<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Edit_Report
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Edit_Report))
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_PARENT_PART_NO = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_LAST_APPROVE_DATE = New System.Windows.Forms.DateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txt_Report_Date = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_Report_Name = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_Profit_Unit = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_Transportation_Cost = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_FOB_Price = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Chk_THB = New System.Windows.Forms.CheckBox()
        Me.Chk_USD = New System.Windows.Forms.CheckBox()
        Me.Btn_Edit = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label4.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label4.Location = New System.Drawing.Point(534, 43)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(94, 18)
        Me.Label4.TabIndex = 12
        Me.Label4.Text = "Parent Part No"
        '
        'txt_PARENT_PART_NO
        '
        Me.txt_PARENT_PART_NO.Enabled = False
        Me.txt_PARENT_PART_NO.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_PARENT_PART_NO.Location = New System.Drawing.Point(534, 64)
        Me.txt_PARENT_PART_NO.Name = "txt_PARENT_PART_NO"
        Me.txt_PARENT_PART_NO.Size = New System.Drawing.Size(255, 29)
        Me.txt_PARENT_PART_NO.TabIndex = 11
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MistyRose
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(808, 35)
        Me.Panel1.TabIndex = 13
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Unicode MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.WindowFrame
        Me.Label1.Location = New System.Drawing.Point(4, 5)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(119, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Edit Report"
        '
        'Label5
        '
        Me.Label5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label5.Location = New System.Drawing.Point(-3, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(811, 191)
        Me.Label5.TabIndex = 14
        '
        'txt_LAST_APPROVE_DATE
        '
        Me.txt_LAST_APPROVE_DATE.CustomFormat = "yyyy/MM/dd"
        Me.txt_LAST_APPROVE_DATE.Enabled = False
        Me.txt_LAST_APPROVE_DATE.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_LAST_APPROVE_DATE.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_LAST_APPROVE_DATE.Location = New System.Drawing.Point(273, 64)
        Me.txt_LAST_APPROVE_DATE.Name = "txt_LAST_APPROVE_DATE"
        Me.txt_LAST_APPROVE_DATE.Size = New System.Drawing.Size(255, 29)
        Me.txt_LAST_APPROVE_DATE.TabIndex = 672
        Me.txt_LAST_APPROVE_DATE.Value = New Date(2024, 1, 1, 0, 0, 0, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label2.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label2.Location = New System.Drawing.Point(270, 43)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(116, 18)
        Me.Label2.TabIndex = 673
        Me.Label2.Text = "Last Approve Date"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label3.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label3.Location = New System.Drawing.Point(9, 43)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 18)
        Me.Label3.TabIndex = 675
        Me.Label3.Text = "Report Date"
        '
        'txt_Report_Date
        '
        Me.txt_Report_Date.CustomFormat = "yyyy/MM/dd"
        Me.txt_Report_Date.Enabled = False
        Me.txt_Report_Date.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Report_Date.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txt_Report_Date.Location = New System.Drawing.Point(12, 64)
        Me.txt_Report_Date.Name = "txt_Report_Date"
        Me.txt_Report_Date.Size = New System.Drawing.Size(255, 29)
        Me.txt_Report_Date.TabIndex = 674
        Me.txt_Report_Date.Value = New Date(2024, 1, 1, 0, 0, 0, 0)
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label6.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 159)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(84, 18)
        Me.Label6.TabIndex = 677
        Me.Label6.Text = "Report Name"
        '
        'txt_Report_Name
        '
        Me.txt_Report_Name.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Report_Name.Location = New System.Drawing.Point(12, 180)
        Me.txt_Report_Name.Name = "txt_Report_Name"
        Me.txt_Report_Name.Size = New System.Drawing.Size(255, 29)
        Me.txt_Report_Name.TabIndex = 676
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label7.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 101)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(74, 18)
        Me.Label7.TabIndex = 679
        Me.Label7.Text = "Profit / Unit"
        '
        'txt_Profit_Unit
        '
        Me.txt_Profit_Unit.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Profit_Unit.Location = New System.Drawing.Point(12, 122)
        Me.txt_Profit_Unit.Name = "txt_Profit_Unit"
        Me.txt_Profit_Unit.Size = New System.Drawing.Size(255, 29)
        Me.txt_Profit_Unit.TabIndex = 678
        Me.txt_Profit_Unit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label8.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.Location = New System.Drawing.Point(273, 101)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(157, 18)
        Me.Label8.TabIndex = 681
        Me.Label8.Text = "Transportation Cost / Unit"
        '
        'txt_Transportation_Cost
        '
        Me.txt_Transportation_Cost.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_Transportation_Cost.Location = New System.Drawing.Point(273, 122)
        Me.txt_Transportation_Cost.Name = "txt_Transportation_Cost"
        Me.txt_Transportation_Cost.Size = New System.Drawing.Size(255, 29)
        Me.txt_Transportation_Cost.TabIndex = 680
        Me.txt_Transportation_Cost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label9.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label9.Location = New System.Drawing.Point(534, 101)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 18)
        Me.Label9.TabIndex = 683
        Me.Label9.Text = "FOB Price"
        '
        'txt_FOB_Price
        '
        Me.txt_FOB_Price.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_FOB_Price.Location = New System.Drawing.Point(534, 122)
        Me.txt_FOB_Price.Name = "txt_FOB_Price"
        Me.txt_FOB_Price.Size = New System.Drawing.Size(255, 29)
        Me.txt_FOB_Price.TabIndex = 682
        Me.txt_FOB_Price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Label10.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label10.Image = CType(resources.GetObject("Label10.Image"), System.Drawing.Image)
        Me.Label10.Location = New System.Drawing.Point(282, 178)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(43, 37)
        Me.Label10.TabIndex = 686
        '
        'Chk_THB
        '
        Me.Chk_THB.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Chk_THB.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_THB.Location = New System.Drawing.Point(333, 178)
        Me.Chk_THB.Name = "Chk_THB"
        Me.Chk_THB.Size = New System.Drawing.Size(69, 37)
        Me.Chk_THB.TabIndex = 685
        Me.Chk_THB.Text = "THB"
        Me.Chk_THB.UseVisualStyleBackColor = False
        '
        'Chk_USD
        '
        Me.Chk_USD.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Chk_USD.Font = New System.Drawing.Font("Arial Unicode MS", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Chk_USD.Location = New System.Drawing.Point(408, 178)
        Me.Chk_USD.Name = "Chk_USD"
        Me.Chk_USD.Size = New System.Drawing.Size(69, 37)
        Me.Chk_USD.TabIndex = 684
        Me.Chk_USD.Text = "USD"
        Me.Chk_USD.UseVisualStyleBackColor = False
        '
        'Btn_Edit
        '
        Me.Btn_Edit.BackColor = System.Drawing.Color.MistyRose
        Me.Btn_Edit.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Btn_Edit.Image = CType(resources.GetObject("Btn_Edit.Image"), System.Drawing.Image)
        Me.Btn_Edit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Edit.Location = New System.Drawing.Point(694, 176)
        Me.Btn_Edit.Name = "Btn_Edit"
        Me.Btn_Edit.Padding = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.Btn_Edit.Size = New System.Drawing.Size(95, 39)
        Me.Btn_Edit.TabIndex = 687
        Me.Btn_Edit.Text = "     แก้ไข"
        Me.Btn_Edit.UseVisualStyleBackColor = False
        '
        'Frm_Edit_Report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(808, 225)
        Me.Controls.Add(Me.Btn_Edit)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Chk_THB)
        Me.Controls.Add(Me.Chk_USD)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txt_FOB_Price)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txt_Transportation_Cost)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_Profit_Unit)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txt_Report_Name)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txt_Report_Date)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txt_LAST_APPROVE_DATE)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_PARENT_PART_NO)
        Me.Controls.Add(Me.Label5)
        Me.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(824, 264)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(824, 264)
        Me.Name = "Frm_Edit_Report"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Edit Report"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label4 As Label
    Friend WithEvents txt_PARENT_PART_NO As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_LAST_APPROVE_DATE As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_Report_Date As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_Report_Name As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_Profit_Unit As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_Transportation_Cost As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_FOB_Price As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Chk_THB As CheckBox
    Friend WithEvents Chk_USD As CheckBox
    Friend WithEvents Btn_Edit As Button
End Class
