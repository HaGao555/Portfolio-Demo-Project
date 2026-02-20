Module ModuleVariable

    Public Class Check_Dup
        Public Property INVOICE_NO As String
        Public Property DECLARATION_NO As String
        Public Property IMPORT_DATE As String
        Public Property TARIFF_CODE As String
        Public Property DESC_EN As String
    End Class

    Public Class Vender
        Public Property VENDER_NO As String
        Public Property VENDER_NAME As String
        Public Property COLUM_INVOICE_NO As String
        Public Property COLUM_INVOICE_NO_NAME As String
        Public Property COLUM_DESC_EN As String
        Public Property COLUM_DESC_EN_NAME As String
        Public Property COLUM_TARIFF_CODE As String
        Public Property COLUM_TARIFF_CODE_NAME As String
        Public Property COLUM_DECLARATION_NO As String
        Public Property COLUM_DECLARATION_NO_NAME As String
        Public Property COLUM_IMPORT_DATE As String
        Public Property COLUM_IMPORT_DATE_NAME As String
        Public Property COLUM_IMPORT_DATE_FORMAT As String
        Public Property CREATE_DATE As DateTime
        Public Property UPDATE_DATE As DateTime
    End Class

    Public Class MR
        Public Property Report_No As Decimal
    End Class

    Public Class EXC_RATE
        Public Property EXCHANGE_RATE As Decimal
    End Class

    Public Class UOM
        Public Property No As String
        Public Property IFS_UOM_TH As String
        Public Property IFS_UOM_EN As String
    End Class

    Public Class IFS_M
        Public Property PARENT_PART_NO As String
        Public Property LAST_APPROVE_DATE As DateTime
        Public Property PART_NO As String
        Public Property COMPANY_MATERIAL_NAME As String
        Public Property HARMONIZE_CODE As String
        Public Property COUNTRY_OF_ORIGIN As String
        Public Property UNIT_MEAS As String
        Public Property UNIT_MEAS_TH As String
        Public Property INVOICE_PRICE_USD As Decimal
        Public Property QTY_PER_ASSEMBLY As Decimal
    End Class

    Public Class IFS_B
        Public Property SESSION_ID As String
        Public Property REQUEST_DATE As DateTime
        Public Property LAST_APPROVE_DATE As DateTime
        Public Property CONTRACT As String
        Public Property PARENT_PART_NO As String
        Public Property PARENT_DESC As String
        Public Property COUNTRY_OF_ORIGIN As String
        Public Property COO_FACTORY_LICENSE As String
        Public Property INVOICE_CURRENCY As String
        Public Property QTY_PER_ASSEMBLY As String
        Public Property INVOICE_PRICE As String
        Public Property INVOICE_PRICE_USD As String
        Public Property MAT_COST As String
        Public Property HS_CODE_4DIGIT_MATCH As String
        Public Property HS_CODE_4DIGIT_UNMATCH As String
    End Class


End Module
