Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.Drawing.Imaging
Imports System.Drawing
Imports ZXing
Imports ZXing.Common
Module Packing_Method

    Public Function GetDataPacking(ByVal wo As String) As Boolean
        Return False
    End Function

    Public Function CheckRecordINFinal(ByVal pl As String) As Boolean
        Return False
    End Function

    Public Function CheckMatchModel(ByVal pl As String, ByVal mo As String) As Boolean

        Return False
    End Function

    Private Function GetPalletControlByWorkOrder() As String

        Dim rn As String = ""

        Return rn

    End Function

    Function CheckRecordGenesisControlBox() As Boolean
        Return False

    End Function

    Public Function CheckSerialGenesisProcessCheck() As Boolean

        Return False
    End Function

    Public Function CheckDuplicateSerialControlbox() As Boolean

        Return False

    End Function

    Public Function CheckDuplicateSerialHist() As Boolean

        Return False

    End Function

    Public Function CheckDuplicateSerialFinalserial() As Boolean
        Return False

    End Function

    Public Function InsertNewSerialPacking() As Boolean

        Return False


    End Function

    Public Sub GetUpdateQTYPacking()



    End Sub

    Public Function CheckUnitINPallet() As Boolean
        Return False
    End Function

    Public Function CheckPalletStatus() As String

        Return ""
    End Function

    Private Function CheckQTYINPalletForClosed() As Boolean

        Return False
    End Function

    Public Function CheckUnitINWorkOrder() As Boolean
        Return False
    End Function

    Public Function ClosePallet() As Boolean
        Return False
    End Function

    Public Function CheckUnitINPalletToClose() As Boolean
        Return False
    End Function


    Public Function Check_Alarm_Process() As Boolean

        Return False
    End Function

    Public Function Get_Alarm_Process() As AlarmInfo

        Dim result As New AlarmInfo()



        Return result

    End Function

    Public Function Check_Input_Fail(ByVal sr As String) As Boolean

        Return False

    End Function

    Public Function Check_Input_Fail_On_Repair(ByVal sr As String, ByVal DEFECT_NO As String) As Integer
        Return 0
    End Function

    Public Function Check_Product_Test_Change_Serial(ByVal sr As String) As Boolean

        Return False

    End Function

    Public Function Check_Repair(ByVal sr As String, ByVal df As String) As Boolean

        Return False
    End Function

    Public Function Check_Process_Test_adj(ByVal sr As String) As Boolean

        Return False

    End Function

    Private Sub GetSerialTestFromLog(ByVal sr As String, ByRef lse As String, ByRef lsrl As String, ByRef totalJudge As String)



    End Sub

    Private Function GetSerialPKGLOG(ByVal sr As String) As String

        Dim result As String = ""


        Return result
    End Function

    Private Function GetSerialPKG(ByVal sr As String) As String

        Dim result As String = ""

        Return result
    End Function

    Private Function GetResultTestPKG(ByVal sr As String) As String

        Dim result As String = ""


        Return result
    End Function

    Public Function Check_PKG_Test_adj(ByVal sr As String) As String



        Return ""

    End Function


    Public Function CheckMatchWorkOrder(ByVal wo As String, ByVal sr As String) As Boolean

        Return False

    End Function

    Public Function CheckPalletLineMatch(ByVal pl As String, ByVal ln As String) As Boolean

        Return False

    End Function

    Public Function InsertPalletCloseInockProdKBMatIssue(ByVal wo As String, ByVal wor As String, ByVal plr As String) As Boolean

        Return False

    End Function

    Function GetWOInPallet(ByVal plr As String) As List(Of Var_OCK)

        Dim result As New List(Of Var_OCK)


        Return result

    End Function

    Public Function StartPrintLabel(ByVal tray As Integer, ByVal wo As String, ByVal wor As String, ByVal plr As String, ByVal lineno As String) As Boolean
        Return False
    End Function

    Private Sub PrintPickingKanban(e As Printing.PrintPageEventArgs, ByVal tray As Integer, ByVal wo As String, ByVal wor As String, ByVal plr As String, ByVal lineno As String)

    End Sub

    Private Function GenerateBarcode(text As String, width As Integer, height As Integer) As Bitmap
        Dim writer As New BarcodeWriter()
        writer.Format = BarcodeFormat.CODE_128   ' เหมาะกับ Serial No.
        writer.Options = New EncodingOptions With {
        .width = width,
        .height = height,
        .Margin = 2
    }
        Return writer.Write(text)
    End Function

    Private Function GetWoInTray(ByVal tray As Integer, ByVal plr As String) As List(Of Model_wo_Print)

        Dim result As New List(Of Model_wo_Print)


        Return result

    End Function

    Private Function GetSerialInTray(ByVal tray As Integer, ByVal plr As String) As List(Of Model_Serial_Print)

        Dim result As New List(Of Model_Serial_Print)



        Return result

    End Function

    Public Function Get_Name_Line() As String

        Return ""

    End Function

    Public Function Get_Saction() As String

        Return ""

    End Function

    Public Function Get_printer_name() As String

        Return ""
    End Function

    Function GetTotalTray() As Integer



        Return 0
    End Function

    Function GetOutputByHrs(ByVal P_Date, ByVal P_HrsS, ByVal P_HrsN) As Integer


        Return 0
    End Function

    Function GetOutputByHrsPacking(ByVal P_Date, ByVal P_HrsS, ByVal P_HrsN) As Integer

        Return 0

    End Function














End Module

