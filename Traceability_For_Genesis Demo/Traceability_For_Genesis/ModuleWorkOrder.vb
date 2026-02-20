Module ModuleWorkOrder
    Public PRO_CODE As String
    Public WORK_ORDER As String
    Public WORK_ORDER_REF As String
    Public SPEC_NO As String
    Public MODEL_NO As String
    Public MODEL_DESC As String
    Public ORDER_QTY As String
    Public START_DATE As String
    Public DUE_DATE As String
    Public FLAG As String
    Public CREATE_DATE As String
    Public UPDATE_DATE As String
    Public USER_ID As String
    Public GREEN_FLAG As String
    Public IFS_Status As String

    Public Sub Clear()

        PRO_CODE = String.Empty
        WORK_ORDER = String.Empty
        WORK_ORDER_REF = String.Empty
        SPEC_NO = String.Empty
        MODEL_NO = String.Empty
        MODEL_DESC = String.Empty
        ORDER_QTY = String.Empty
        START_DATE = String.Empty
        DUE_DATE = String.Empty
        FLAG = String.Empty
        CREATE_DATE = String.Empty
        UPDATE_DATE = String.Empty
        USER_ID = String.Empty
        GREEN_FLAG = String.Empty
        IFS_Status = String.Empty

    End Sub


End Module
