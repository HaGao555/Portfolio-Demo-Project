<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Confirm_Close_Pallet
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Confirm_Close_Pallet))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lb_title_page = New System.Windows.Forms.Label()
        Me.tbl_confirm_close = New System.Windows.Forms.TableLayoutPanel()
        Me.btn_confirm_close_pallet = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(1098, 44)
        Me.Label1.TabIndex = 80
        '
        'lb_title_page
        '
        Me.lb_title_page.AutoSize = True
        Me.lb_title_page.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.lb_title_page.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lb_title_page.ForeColor = System.Drawing.Color.White
        Me.lb_title_page.Location = New System.Drawing.Point(12, 9)
        Me.lb_title_page.Name = "lb_title_page"
        Me.lb_title_page.Size = New System.Drawing.Size(122, 23)
        Me.lb_title_page.TabIndex = 82
        Me.lb_title_page.Text = "ยืนยัน Pallet"
        '
        'tbl_confirm_close
        '
        Me.tbl_confirm_close.AutoSize = True
        Me.tbl_confirm_close.ColumnCount = 4
        Me.tbl_confirm_close.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.28596!))
        Me.tbl_confirm_close.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.71404!))
        Me.tbl_confirm_close.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 251.0!))
        Me.tbl_confirm_close.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240.0!))
        Me.tbl_confirm_close.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tbl_confirm_close.Location = New System.Drawing.Point(0, 44)
        Me.tbl_confirm_close.Name = "tbl_confirm_close"
        Me.tbl_confirm_close.RowCount = 2
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
        Me.tbl_confirm_close.Size = New System.Drawing.Size(1098, 110)
        Me.tbl_confirm_close.TabIndex = 84
        '
        'btn_confirm_close_pallet
        '
        Me.btn_confirm_close_pallet.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_confirm_close_pallet.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_confirm_close_pallet.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_confirm_close_pallet.Image = CType(resources.GetObject("btn_confirm_close_pallet.Image"), System.Drawing.Image)
        Me.btn_confirm_close_pallet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_confirm_close_pallet.Location = New System.Drawing.Point(990, 6)
        Me.btn_confirm_close_pallet.Name = "btn_confirm_close_pallet"
        Me.btn_confirm_close_pallet.Size = New System.Drawing.Size(96, 32)
        Me.btn_confirm_close_pallet.TabIndex = 142
        Me.btn_confirm_close_pallet.Text = "       Confirm"
        Me.btn_confirm_close_pallet.UseVisualStyleBackColor = True
        '
        'Frm_Confirm_Close_Pallet
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1098, 154)
        Me.Controls.Add(Me.btn_confirm_close_pallet)
        Me.Controls.Add(Me.tbl_confirm_close)
        Me.Controls.Add(Me.lb_title_page)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Confirm_Close_Pallet"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Confirm Close Pallet"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lb_title_page As Label
    Friend WithEvents tbl_confirm_close As TableLayoutPanel
    Friend WithEvents btn_confirm_close_pallet As Button
End Class
