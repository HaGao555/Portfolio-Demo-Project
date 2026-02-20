<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Frm_Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Main))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MasterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Menu_Unit_Meas = New System.Windows.Forms.ToolStripMenuItem()
        Me.VenderToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateFormatToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FTACaculeteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConvertFTADataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MasterToolStripMenuItem, Me.FTACaculeteToolStripMenuItem, Me.ConvertFTADataToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1064, 29)
        Me.MenuStrip1.TabIndex = 9
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MasterToolStripMenuItem
        '
        Me.MasterToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Menu_Unit_Meas, Me.VenderToolStripMenuItem, Me.DateFormatToolStripMenuItem})
        Me.MasterToolStripMenuItem.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MasterToolStripMenuItem.Image = CType(resources.GetObject("MasterToolStripMenuItem.Image"), System.Drawing.Image)
        Me.MasterToolStripMenuItem.Name = "MasterToolStripMenuItem"
        Me.MasterToolStripMenuItem.Size = New System.Drawing.Size(86, 25)
        Me.MasterToolStripMenuItem.Text = "Master"
        '
        'Menu_Unit_Meas
        '
        Me.Menu_Unit_Meas.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Menu_Unit_Meas.Image = CType(resources.GetObject("Menu_Unit_Meas.Image"), System.Drawing.Image)
        Me.Menu_Unit_Meas.Name = "Menu_Unit_Meas"
        Me.Menu_Unit_Meas.Size = New System.Drawing.Size(180, 22)
        Me.Menu_Unit_Meas.Text = "Unit Meas"
        '
        'VenderToolStripMenuItem
        '
        Me.VenderToolStripMenuItem.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VenderToolStripMenuItem.Image = CType(resources.GetObject("VenderToolStripMenuItem.Image"), System.Drawing.Image)
        Me.VenderToolStripMenuItem.Name = "VenderToolStripMenuItem"
        Me.VenderToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.VenderToolStripMenuItem.Text = "Vender"
        '
        'DateFormatToolStripMenuItem
        '
        Me.DateFormatToolStripMenuItem.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateFormatToolStripMenuItem.Image = CType(resources.GetObject("DateFormatToolStripMenuItem.Image"), System.Drawing.Image)
        Me.DateFormatToolStripMenuItem.Name = "DateFormatToolStripMenuItem"
        Me.DateFormatToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.DateFormatToolStripMenuItem.Text = "Date Format"
        '
        'FTACaculeteToolStripMenuItem
        '
        Me.FTACaculeteToolStripMenuItem.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FTACaculeteToolStripMenuItem.Image = CType(resources.GetObject("FTACaculeteToolStripMenuItem.Image"), System.Drawing.Image)
        Me.FTACaculeteToolStripMenuItem.Name = "FTACaculeteToolStripMenuItem"
        Me.FTACaculeteToolStripMenuItem.Size = New System.Drawing.Size(136, 25)
        Me.FTACaculeteToolStripMenuItem.Text = "FTA Caculate"
        '
        'ConvertFTADataToolStripMenuItem
        '
        Me.ConvertFTADataToolStripMenuItem.Font = New System.Drawing.Font("Arial Unicode MS", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ConvertFTADataToolStripMenuItem.Image = CType(resources.GetObject("ConvertFTADataToolStripMenuItem.Image"), System.Drawing.Image)
        Me.ConvertFTADataToolStripMenuItem.Name = "ConvertFTADataToolStripMenuItem"
        Me.ConvertFTADataToolStripMenuItem.Size = New System.Drawing.Size(167, 25)
        Me.ConvertFTADataToolStripMenuItem.Text = "Convert FTA Data"
        '
        'Frm_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1064, 661)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Arial Unicode MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Frm_Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FTA"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MasterToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Menu_Unit_Meas As ToolStripMenuItem
    Friend WithEvents FTACaculeteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents VenderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DateFormatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ConvertFTADataToolStripMenuItem As ToolStripMenuItem
End Class
