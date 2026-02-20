Imports System.Data.OleDb
Imports System.Collections.Generic

Module ModuleFunction

    '<------------------------------- Get Detail IFS Data  --------------------------------->

    Public PARENT_PART_NO_IFS As String

    '<------------------------------- Edit Report  --------------------------------->
    Public Report_No_E As String
    Public Report_Date_E As DateTime
    Public Report_Name_E As String
    Public PARENT_PART_NO_E As String
    Public LAST_APPROVE_DATE_E As DateTime
    Public PROFIT_UNIT_E As String
    Public TRANSPORTATION_COST_E As String
    Public FOB_PRICE_E As String
    Public Exchange_Rate_Type_E As String

    '<------------------------------- FTA  --------------------------------->
    Public Import_Status As String = ""
    Public Data_IFS_M As New List(Of IFS_M)
    Public Data_IFS_B As New List(Of IFS_B)
    Public IFS_M_JOIN_UOM As New List(Of IFS_M)

    Public Profit_Unit_P As String
    Public Transportation_Cost_P As String
    Public FOB_Price_P As String
    Public PARENT_PART_NO_P As String
    Public LAST_APPROVE_DATE_P As DateTime
    Public Exchange_Rate_Text As String
    Public Exchange_Rate_V As Decimal
    '<------------------------------- Master UOM  --------------------------------->
    Public sSql_Export_Master_UOM_Excel As String
    Public sSql_Export_Master_UOM_Excel_Count As String
    Public dDateEmpty As DateTime

    '<------------------------------- ModuleFunction  --------------------------------->
    Dim OLEDB_Conn_1 As OleDbConnection
    Dim OLEDB_Comm_1 As OleDbCommand
    Dim OLEDB_Dr_1 As OleDbDataReader

    Function Get_DateNow_From_Server() As DateTime



    End Function

    Function Create_DateEmpty() As DateTime

        Return New DateTime("1900", "01", "01", "00", "00", "00")

    End Function

    Function Calculator_To_PerCen(ByVal iQtyFull As Integer, ByVal iQtyNow As Integer) As Integer

        Calculator_To_PerCen = Math.Round((iQtyNow * 100) / iQtyFull)

    End Function

    Function Calculator_Time_To_Second(ByVal dTime_Rank_Start As DateTime, ByVal dTime_Rank_End As DateTime) As Integer

        Calculator_Time_To_Second = DateDiff(DateInterval.Second, dTime_Rank_Start, dTime_Rank_End)

    End Function

    Function Get_Time_Format(ByVal sSumsecond_stop_Cal As Integer) As String


        Dim sSum_second_Interval As Integer = 0
        Dim sSum_Interval As String = ""
        Dim sSum_Interval_min As Double = 0
        Dim sSum_Interval_hour As Double = 0

        Dim sTime_split As String = ""
        Dim sTime_split_array() As String

        Dim sGet_round_to_string As Integer = 0

        Dim sSed_Tem As Integer = 0

        sSum_second_Interval = sSumsecond_stop_Cal

        If sSum_second_Interval = 0 Then
            sSum_Interval = "00:00"
        Else

            If sSum_second_Interval > 59 Then

                sSum_Interval_min = Math.Round((sSum_second_Interval / 60), 2)

                If sSum_Interval_min > 59 Then

                    sSum_Interval_hour = Math.Round((sSum_Interval_min / 60), 2)

                    sTime_split_array = Split(sSum_Interval_hour, ".")

                    If UBound(sTime_split_array) > 0 Then

                        If Len(sTime_split_array(1)) = 1 Then
                            sGet_round_to_string = CInt(sTime_split_array(1) & "0")
                        Else
                            sGet_round_to_string = CInt(sTime_split_array(1))
                        End If

                        If Len(sTime_split_array(0)) = 1 Then
                            sSum_Interval = "0" & sTime_split_array(0) & ":"
                        Else
                            sSum_Interval = sTime_split_array(0) & ":"
                        End If

                        sSed_Tem = Math.Round(sGet_round_to_string / 100 * 60)
                        If Len(CStr(sSed_Tem)) < 2 Then
                            sSum_Interval &= "0" & sSed_Tem & " Hour "
                        Else
                            sSum_Interval &= sSed_Tem & " Hour "
                        End If

                    Else
                        sSum_Interval = sTime_split_array(0) & " Hour "
                    End If

                Else

                    sTime_split_array = Split(sSum_Interval_min, ".")

                    If UBound(sTime_split_array) > 0 Then

                        If Len(sTime_split_array(1)) = 1 Then
                            sGet_round_to_string = CInt(sTime_split_array(1) & "0")
                        Else
                            sGet_round_to_string = CInt(sTime_split_array(1))
                        End If

                        If Len(sTime_split_array(0)) = 1 Then
                            sSum_Interval = "0" & sTime_split_array(0) & ":"
                        Else
                            sSum_Interval = sTime_split_array(0) & ":"
                        End If

                        sSed_Tem = Math.Round(sGet_round_to_string / 100 * 60)
                        If Len(CStr(sSed_Tem)) < 2 Then
                            sSum_Interval &= "0" & sSed_Tem & " Minute"
                        Else
                            sSum_Interval &= sSed_Tem & " Minute"
                        End If

                    Else
                        sSum_Interval = sTime_split_array(0) & " Minute"
                    End If

                End If

            Else
                sSum_Interval = sSum_second_Interval & " Seconds"
            End If

        End If

        Return sSum_Interval


    End Function

End Module














