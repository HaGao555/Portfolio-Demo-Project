Module ModuleParameterModel
    Public ACTION As String

    Public P1 As String
    Public P2 As String
    Public P3 As String

    Public MODEL_NO As String
    Public SPEC_NO As String
    Public PALLET_SIZE As Integer
    Public TRAY_SIZE As Integer
    Public TRAY_BOX As Integer
    Public DESCRIPTION As String
    Public LINE As String
    Public WORK_ORDER As String
    Public SERIAL_LENGTH_PACKET As Integer
    Public PREFIX_START_PACKET As Integer
    Public PREFIX_END_PACKET As Integer
    Public PREFIX_SPEC_PACKET As String
    Public SERIAL_LENGTH_LEN As Integer
    Public PREFIX_START_LEN As Integer
    Public PREFIX_END_LEN As Integer
    Public PREFIX_SPEC_LEN As String
    Public SERIAL_LENGTH As Integer
    Public PREFIX_START_SERIAL As Integer
    Public PREFIX_END_SERIAL As Integer
    Public PREFIX_SPEC_SERIAL As String

    Public SEQ_SERIAL As Integer
    Public SEQ_PACKET As Integer
    Public SEQ_LEN As Integer



    Public Sub Clear()
        ACTION = String.Empty
        P1 = String.Empty
        P2 = String.Empty
        P3 = String.Empty
        MODEL_NO = String.Empty
        SPEC_NO = String.Empty
        PALLET_SIZE = 0
        TRAY_SIZE = 0
        TRAY_BOX = 0
        DESCRIPTION = String.Empty
        LINE = String.Empty
        WORK_ORDER = String.Empty
        SERIAL_LENGTH_PACKET = 0
        PREFIX_START_PACKET = 0
        PREFIX_END_PACKET = 0
        PREFIX_SPEC_PACKET = String.Empty
        SERIAL_LENGTH_LEN = 0
        PREFIX_START_LEN = 0
        PREFIX_END_LEN = 0
        PREFIX_SPEC_LEN = String.Empty
        SERIAL_LENGTH = 0
        PREFIX_START_SERIAL = 0
        PREFIX_END_SERIAL = 0
        PREFIX_SPEC_SERIAL = String.Empty
        SEQ_SERIAL = 1
        SEQ_PACKET = 2
        SEQ_LEN = 3
    End Sub

End Module
