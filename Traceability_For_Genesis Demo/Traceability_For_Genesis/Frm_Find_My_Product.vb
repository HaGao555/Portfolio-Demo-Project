Imports System.Drawing
Imports System.Drawing.Imaging

Public Class Frm_Find_My_Product

    Private Sub Frm_Find_My_Product_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        Application.Exit()
    End Sub


    Private Sub Frm_Find_My_Product_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Call ClearPage()

        ForwardToolStripMenuItem.Text = ModuleVariableFixed.next_text
        BackToolStripMenuItem.Text = ModuleVariableFixed.back_text
        ModuleFunction.currentForm = New Frm_Find_My_Product()
        ForwardToolStripMenuItem.Enabled = (forwardStack.Count > 0)
        BackToolStripMenuItem.Enabled = (backStack.Count > 0)

        Call InitializeTimer()
        Call InitializeStatusStrip()

        Timer1.Interval = 100
        Timer1.Start()

        For i As Integer = 1 To 12
            Dim btn As PictureBox =
                DirectCast(Me.Controls("btn_box" & i), PictureBox)

            AddHandler btn.Click, AddressOf Box_Click
        Next

    End Sub

    Private Sub InitializeTimer()
        Timer1 = New Timer()
        Timer1.Interval = 1000
        AddHandler Timer1.Tick, AddressOf Timer_Tick
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
    End Sub
    Private Sub InitializeStatusStrip()

        ' ตัวซ้าย
        toolStripStatusLabelVersion.Text = ModuleVariableFixed.Version
        toolStripStatusLabelVersion.Spring = False
        toolStripStatusLabelVersion.TextAlign = ContentAlignment.MiddleLeft

        ' ตัวคั่นกลาง
        toolStripStatusLabelSpacer.Spring = True   ' ดันซ้าย–ขวา

        ' ตัวขวา
        toolStripStatusLabelTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss     ")
        toolStripStatusLabelTime.Spring = False
        toolStripStatusLabelTime.TextAlign = ContentAlignment.MiddleRight

    End Sub

    Private Sub BackToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BackToolStripMenuItem.Click
        ModuleFunction.HistoryBack()
        Me.Hide()
    End Sub

    Private Sub ForwardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ForwardToolStripMenuItem.Click
        ModuleFunction.HistoryForward()
        Me.Hide()
    End Sub

    Private Sub GetDataPallet()

        Dim PalletNo As String = txt_pallet.Text.Trim()
        Dim PalletData As New List(Of Variable_Find_My_Product)
        PalletData = Module_Find_My_Product.GetDataPallet(PalletNo)

        Dim lb_box_ As New List(Of Label) From {
            lb_box_1, lb_box_2, lb_box_3, lb_box_4, lb_box_5,
            lb_box_6, lb_box_7, lb_box_8, lb_box_9, lb_box_10,
            lb_box_11, lb_box_12
        }

        Dim btn_box As New List(Of PictureBox) From {
            btn_box1, btn_box2, btn_box3, btn_box4, btn_box5,
            btn_box6, btn_box7, btn_box8, btn_box9, btn_box10,
            btn_box11, btn_box12
        }

        Dim originalImage As Image = ImageList1.Images(0)

        If PalletData.Count > 0 Then
            For index = 0 To PalletData.Count - 1
                lb_box_(index).Text = PalletData(index).TRAY_QTY & " / 5"
                btn_box(index).Enabled = True
                btn_box(index).SizeMode = PictureBoxSizeMode.AutoSize
                btn_box(index).Image = originalImage
            Next
        End If

    End Sub

    Private Sub btn_find_Click(sender As Object, e As EventArgs) Handles btn_find.Click
        Call ClearPage()
        Call GetDataPallet()
    End Sub

    Private Sub ClearPage()

        Dim lb_box_ As New List(Of Label) From {
            lb_box_1, lb_box_2, lb_box_3, lb_box_4, lb_box_5,
            lb_box_6, lb_box_7, lb_box_8, lb_box_9, lb_box_10,
            lb_box_11, lb_box_12
        }

        Dim btn_box As New List(Of PictureBox) From {
            btn_box1, btn_box2, btn_box3, btn_box4, btn_box5,
            btn_box6, btn_box7, btn_box8, btn_box9, btn_box10,
            btn_box11, btn_box12
        }

        For index = 0 To lb_box_.Count - 1
            lb_box_(index).Text = "0 / 5"
            btn_box(index).Enabled = False
            If btn_box(index).Image IsNot Nothing Then
                btn_box(index).Image = ConvertToGrayscale(btn_box(index).Image)
            End If
        Next

    End Sub

    Private Function ConvertToGrayscale(original As Image) As Bitmap
        Dim bmp As New Bitmap(original.Width, original.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            ' สร้าง matrix สำหรับ grayscale
            Dim colorMatrix As New ColorMatrix(New Single()() {
            New Single() {0.3, 0.3, 0.3, 0, 0},
            New Single() {0.59, 0.59, 0.59, 0, 0},
            New Single() {0.11, 0.11, 0.11, 0, 0},
            New Single() {0, 0, 0, 1, 0},
            New Single() {0, 0, 0, 0, 1}
        })

            Dim attributes As New ImageAttributes()
            attributes.SetColorMatrix(colorMatrix)

            ' วาดภาพใหม่เป็น grayscale
            g.DrawImage(original, New Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height,
                    GraphicsUnit.Pixel, attributes)
        End Using
        Return bmp
    End Function

    Private Sub Box_Click(sender As Object, e As EventArgs)

        Dim btn As PictureBox = DirectCast(sender, PictureBox)

        Dim boxNo As String = btn.Name.Replace("btn_box", "")

        Dim pln As String = txt_pallet.Text.Trim()
        Dim f As New Frm_Serial_Intray(boxNo, pln)
        f.ShowDialog()

    End Sub


End Class