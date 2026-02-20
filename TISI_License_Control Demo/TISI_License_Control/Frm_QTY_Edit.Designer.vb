<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_QTY_Edit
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_QTY_Edit))
        Me.txt_QUANTITY = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.txt_TRANSACTION_ID = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_INVOICE_TYPE = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'txt_QUANTITY
        '
        Me.txt_QUANTITY.Location = New System.Drawing.Point(158, 38)
        Me.txt_QUANTITY.Name = "txt_QUANTITY"
        Me.txt_QUANTITY.Size = New System.Drawing.Size(89, 20)
        Me.txt_QUANTITY.TabIndex = 628
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.SystemColors.Control
        Me.Label8.Location = New System.Drawing.Point(155, 20)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 20)
        Me.Label8.TabIndex = 629
        Me.Label8.Text = "Quantity"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btn_update
        '
        Me.btn_update.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btn_update.BackColor = System.Drawing.Color.LightGray
        Me.btn_update.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_update.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_update.ForeColor = System.Drawing.Color.MediumBlue
        Me.btn_update.Image = CType(resources.GetObject("btn_update.Image"), System.Drawing.Image)
        Me.btn_update.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_update.Location = New System.Drawing.Point(139, 79)
        Me.btn_update.MaximumSize = New System.Drawing.Size(94, 31)
        Me.btn_update.MinimumSize = New System.Drawing.Size(94, 31)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        Me.btn_update.Size = New System.Drawing.Size(94, 31)
        Me.btn_update.TabIndex = 652
        Me.btn_update.Text = "UPDATE "
        Me.btn_update.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'txt_TRANSACTION_ID
        '
        Me.txt_TRANSACTION_ID.Enabled = False
        Me.txt_TRANSACTION_ID.Location = New System.Drawing.Point(23, 38)
        Me.txt_TRANSACTION_ID.Name = "txt_TRANSACTION_ID"
        Me.txt_TRANSACTION_ID.Size = New System.Drawing.Size(129, 20)
        Me.txt_TRANSACTION_ID.TabIndex = 653
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.SystemColors.Control
        Me.Label10.Location = New System.Drawing.Point(20, 20)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(87, 20)
        Me.Label10.TabIndex = 654
        Me.Label10.Text = "TransactioID"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txt_INVOICE_TYPE
        '
        Me.txt_INVOICE_TYPE.Enabled = False
        Me.txt_INVOICE_TYPE.Location = New System.Drawing.Point(253, 38)
        Me.txt_INVOICE_TYPE.Name = "txt_INVOICE_TYPE"
        Me.txt_INVOICE_TYPE.Size = New System.Drawing.Size(101, 20)
        Me.txt_INVOICE_TYPE.TabIndex = 655
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.SystemColors.Control
        Me.Label11.Location = New System.Drawing.Point(250, 20)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(87, 20)
        Me.Label11.TabIndex = 656
        Me.Label11.Text = "Invoice Type"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Frm_QTY_Edit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(379, 132)
        Me.Controls.Add(Me.txt_INVOICE_TYPE)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txt_TRANSACTION_ID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.btn_update)
        Me.Controls.Add(Me.txt_QUANTITY)
        Me.Controls.Add(Me.Label8)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_QTY_Edit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "QUANTITY EDIT"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txt_QUANTITY As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btn_update As Button
    Friend WithEvents txt_TRANSACTION_ID As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_INVOICE_TYPE As TextBox
    Friend WithEvents Label11 As Label
End Class
