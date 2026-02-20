Module ModuleWoStatus
    Public PRO_CODE As String
    Public WORK_ORDER As String
    Public WORK_ORDER_REF As String
    Public LOT_NO As String
    Public STATUS As String
    Public CREATE_DATE As String
    Public UPDATE_DATE As String
    Public USER_ID As String
    Public VCCI_DRAW As String

    Public Sub Clear()

        ModuleWoStatus.PRO_CODE = String.Empty
        ModuleWoStatus.WORK_ORDER = String.Empty
        ModuleWoStatus.WORK_ORDER_REF = String.Empty
        ModuleWoStatus.LOT_NO = String.Empty
        ModuleWoStatus.STATUS = String.Empty
        ModuleWoStatus.CREATE_DATE = String.Empty
        ModuleWoStatus.UPDATE_DATE = String.Empty
        ModuleWoStatus.USER_ID = String.Empty
        ModuleWoStatus.VCCI_DRAW = String.Empty

    End Sub

End Module
