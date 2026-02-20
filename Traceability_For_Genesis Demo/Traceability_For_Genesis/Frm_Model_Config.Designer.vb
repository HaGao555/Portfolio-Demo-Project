<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Model_Config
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Model_Config))
        Me.dg_model_ifs = New System.Windows.Forms.DataGridView()
        Me.btn_add_config = New System.Windows.Forms.Button()
        Me.txt_search = New System.Windows.Forms.TextBox()
        Me.pb_model = New System.Windows.Forms.ProgressBar()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.btn_search = New System.Windows.Forms.Button()
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dg_model_ifs
        '
        Me.dg_model_ifs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dg_model_ifs.Location = New System.Drawing.Point(12, 48)
        Me.dg_model_ifs.Name = "dg_model_ifs"
        Me.dg_model_ifs.Size = New System.Drawing.Size(1040, 571)
        Me.dg_model_ifs.TabIndex = 0
        '
        'btn_add_config
        '
        Me.btn_add_config.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_add_config.Image = CType(resources.GetObject("btn_add_config.Image"), System.Drawing.Image)
        Me.btn_add_config.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_add_config.Location = New System.Drawing.Point(12, 6)
        Me.btn_add_config.Name = "btn_add_config"
        Me.btn_add_config.Size = New System.Drawing.Size(205, 36)
        Me.btn_add_config.TabIndex = 26
        Me.btn_add_config.Text = "       Add New Model Config"
        Me.btn_add_config.UseVisualStyleBackColor = True
        '
        'txt_search
        '
        Me.txt_search.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txt_search.Location = New System.Drawing.Point(715, 6)
        Me.txt_search.Name = "txt_search"
        Me.txt_search.Size = New System.Drawing.Size(337, 36)
        Me.txt_search.TabIndex = 27
        Me.txt_search.Tag = ""
        '
        'pb_model
        '
        Me.pb_model.Location = New System.Drawing.Point(367, 322)
        Me.pb_model.Name = "pb_model"
        Me.pb_model.Size = New System.Drawing.Size(329, 23)
        Me.pb_model.TabIndex = 29
        Me.pb_model.Visible = False
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "icons8-bin-100.png")
        Me.ImageList1.Images.SetKeyName(1, "icons8-cut-100.png")
        '
        'btn_search
        '
        Me.btn_search.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.btn_search.Image = CType(resources.GetObject("btn_search.Image"), System.Drawing.Image)
        Me.btn_search.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_search.Location = New System.Drawing.Point(617, 6)
        Me.btn_search.Name = "btn_search"
        Me.btn_search.Size = New System.Drawing.Size(92, 36)
        Me.btn_search.TabIndex = 30
        Me.btn_search.Text = "       Search"
        Me.btn_search.UseVisualStyleBackColor = True
        '
        'Frm_Model_Config
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 631)
        Me.ControlBox = False
        Me.Controls.Add(Me.btn_search)
        Me.Controls.Add(Me.pb_model)
        Me.Controls.Add(Me.txt_search)
        Me.Controls.Add(Me.btn_add_config)
        Me.Controls.Add(Me.dg_model_ifs)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Frm_Model_Config"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Model Config"
        CType(Me.dg_model_ifs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dg_model_ifs As DataGridView
    Friend WithEvents btn_add_config As Button
    Friend WithEvents txt_search As TextBox
    Friend WithEvents pb_model As ProgressBar
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btn_search As Button
End Class
