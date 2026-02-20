Module Packing_Variable

    Public PRO_CODE As String
    Public WORK_ORDER As String
    Public WORK_ORDER_REF As String
    Public SPEC_NO As String
    Public MODEL_NO As String
    Public MODEL_DESC As String
    Public ORDER_QTY As String

    Public PALLET_SIZE As String
    Public TRAY_SIZE As String
    Public TRAY_BOX As String
    Public PALLET_REF As String
    Public PALLET_CTL As String

    Public Order As Integer
    Public Unit As Integer
    Public Tray As Integer
    Public Pallet_Count As Integer

    Public SERIAL_NO As String
    Public SERIAL_PACKET As String
    Public SERIAL_LENS As String

    Public LINE_NO As String
    Public SACTION As String
    Public PRINTER As String

    Public Sub Clear()

        Packing_Variable.PRO_CODE = "OTM"
        Packing_Variable.WORK_ORDER = String.Empty
        Packing_Variable.WORK_ORDER_REF = String.Empty
        Packing_Variable.SPEC_NO = String.Empty
        Packing_Variable.MODEL_NO = String.Empty
        Packing_Variable.MODEL_DESC = String.Empty
        Packing_Variable.ORDER_QTY = String.Empty
        Packing_Variable.PALLET_SIZE = String.Empty
        Packing_Variable.TRAY_BOX = String.Empty
        Packing_Variable.TRAY_SIZE = String.Empty
        Packing_Variable.PALLET_REF = String.Empty
        Packing_Variable.SERIAL_NO = String.Empty
        Packing_Variable.PALLET_CTL = String.Empty
        Packing_Variable.SERIAL_PACKET = String.Empty
        Packing_Variable.SERIAL_LENS = String.Empty

        Packing_Variable.Order = 0
        Packing_Variable.Unit = 0
        Packing_Variable.Tray = 0
        Packing_Variable.Pallet_Count = 0

        Packing_Variable.SACTION = Packing_Method.Get_Saction()
        Packing_Variable.LINE_NO = Packing_Method.Get_Name_Line()
        Packing_Variable.PRINTER = Packing_Method.Get_printer_name()
    End Sub
End Module
