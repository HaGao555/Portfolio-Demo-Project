<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Main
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_Main))
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.IFS_Data_Menu = New System.Windows.Forms.ToolStripMenuItem()
        Me.TISI_Report = New System.Windows.Forms.ToolStripMenuItem()
        Me.SummaryReport_Menu = New System.Windows.Forms.ToolStripMenuItem()
        Me.Double_Menu = New System.Windows.Forms.ToolStripMenuItem()
        Me.Scrap_Menu = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.IFS_Data_Menu, Me.TISI_Report, Me.SummaryReport_Menu, Me.Double_Menu, Me.Scrap_Menu})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1264, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'IFS_Data_Menu
        '
        Me.IFS_Data_Menu.Name = "IFS_Data_Menu"
        Me.IFS_Data_Menu.Size = New System.Drawing.Size(61, 20)
        Me.IFS_Data_Menu.Text = "IFS Data"
        '
        'TISI_Report
        '
        Me.TISI_Report.Name = "TISI_Report"
        Me.TISI_Report.Size = New System.Drawing.Size(75, 20)
        Me.TISI_Report.Text = "TISI Report"
        '
        'SummaryReport_Menu
        '
        Me.SummaryReport_Menu.Name = "SummaryReport_Menu"
        Me.SummaryReport_Menu.Size = New System.Drawing.Size(108, 20)
        Me.SummaryReport_Menu.Text = "Summary Report"
        '
        'Double_Menu
        '
        Me.Double_Menu.Name = "Double_Menu"
        Me.Double_Menu.Size = New System.Drawing.Size(132, 20)
        Me.Double_Menu.Text = "Double Export Report"
        '
        'Scrap_Menu
        '
        Me.Scrap_Menu.Name = "Scrap_Menu"
        Me.Scrap_Menu.Size = New System.Drawing.Size(48, 20)
        Me.Scrap_Menu.Text = "Scrap"
        '
        'Frm_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1264, 641)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Frm_Main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "TISI License Control"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents TISI_Report As ToolStripMenuItem
    Friend WithEvents SummaryReport_Menu As ToolStripMenuItem
    Friend WithEvents Double_Menu As ToolStripMenuItem
    Friend WithEvents Scrap_Menu As ToolStripMenuItem
    Friend WithEvents IFS_Data_Menu As ToolStripMenuItem
End Class
