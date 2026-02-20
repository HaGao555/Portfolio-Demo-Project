Imports System.Data.OleDb
Module Module_Boxed_Packing


    Public Function CheckBoxedPackPallet(ByVal pln As String) As Boolean

        Return False

    End Function

    Public Sub InsertNewMainPallet(ByVal pln As String)


    End Sub

    Public Sub InsertNewMixPallet(ByVal mix_pallet As String, ByVal Main_Pallet As String, ByRef MaxSizePallet As Integer, ByRef TotalPallet As Integer, ByRef SumMaxSizePallet As Integer)



    End Sub

    Public Function GetBoxPackingQTY(ByVal Main_Pallet As String) As Integer

        Dim result As Integer = 0

        Return result

    End Function

    Public Function SumMaxPallet(ByVal Main_Pallet As String) As Integer

        Dim result As Integer = 0

        Return result

    End Function

    Public Function GetMixPalletSize(ByVal mix_pallet As String) As Integer

        Dim result As Integer = 0



        Return result

    End Function

    Public Function CheckPackingBoxControl(ByVal pln As String) As Boolean
        Return False

    End Function

    Public Sub InsertNewPackingBoxControl(ByVal pln As String, ByRef Total_Pallet As Integer)


    End Sub

    Public Function GetPalletSize(ByVal pln As String) As Integer

        Dim result As Integer = 0



        Return result

    End Function

    Public Function GetMaxPalletSize(ByVal pln As String) As Integer

        Dim result As Integer = 0

        Return result

    End Function

    Public Function CheckPalletInProcessPack(ByVal pln As String) As Boolean

        Return False

    End Function

    Public Function CheckPalletMain(ByVal s_Pallet As String, ByVal m_Pallet As String) As Boolean

        Return False
    End Function

    Public Function CheckPalletSecondaryInMain(ByVal s_Pallet As String, ByVal m_Pallet As String) As Boolean

        Return False

    End Function

    Public Function CheckPalletPacked(ByVal s_Pallet As String, ByVal m_Pallet As String) As Boolean
        Return False
    End Function

    Public Sub DeleteParentPallet(ByVal s_Pallet As String, ByVal m_Pallet As String)


    End Sub

    Public Function CheckStatusPallet(ByVal mix_pallet As String) As Boolean

        Return False

    End Function

    Public Function CheckSizeBeforMixPallet(ByVal mix_pallet As String, ByVal Size_Pallet As Integer) As Boolean
        Return False

    End Function

    Public Function CheckSecondaryUseMixPallet(ByVal mix_pallet As String) As Boolean
        Return False
    End Function

    Public Function CheckUseRefPallet(ByVal pln As String) As Boolean
        Return False
    End Function

    Public Function GetListPalletRef(ByVal pln As String) As String()
        Dim result As New List(Of String)()

        Return result.ToArray()
    End Function

    Public Sub UpdateSizePallet(ByVal pln As String)


    End Sub

    Public Function CheckPalletUseInMain(ByVal pl As String, ByVal ty As String, ByVal MainPallet As String) As Boolean

        Return False

    End Function

    Public Function CheckPalletInShopfloor(ByVal pl As String) As Boolean
        Return False

    End Function

    Public Function CheckPalletTrayInShopfloor(ByVal pl As String, ByVal ty As String) As Boolean

        Return False

    End Function

    Public Function CheckSeiralInPalletTray(ByVal pl As String, ByVal ty As String, ByVal sr As String) As Boolean

        Return False

    End Function

    Public Function CheckUseSeiralInPalletTray(ByVal pl As String, ByVal ty As String, ByVal sr As String) As Boolean

        Return False

    End Function

    Public Sub UpdateSerialPackedBox(ByVal pl As String, ByRef ty As String, ByRef sr As String, ByRef mpl As String)


    End Sub

    Public Function GetPalletTotalPackQTY(ByVal mpl As String) As Integer

        Return 0

    End Function

    Public Function GetPalletTotalPalletQTY(ByVal mpl As String) As Integer

        Return 0

    End Function

    Public Function CheckTotalPalletQTY(ByVal pl As String, ByVal ty As String) As Boolean

        Return False

    End Function

    Public Function InsertTruncateOCK(ByVal mpl As String) As Boolean

        Return False
    End Function

    Private Function InsertOCKByWorkOrder(ByVal ck_wo As List(Of Var_OCK)) As Boolean
        Return False

    End Function

    Public Function CheckTotalFullQTYPallet(ByVal mpl As String) As Boolean

        Return False
    End Function

    Public Function CheckStatusClosePallet(ByVal mpl As String) As Boolean

        Return False

    End Function

    Public Sub UpdateStatusClosePalletMain(ByRef mpl As String)


    End Sub

    Public Function CheckPalletCloseOnPacking(ByVal mpl As String) As Boolean

        Return False

    End Function






End Module
