Imports System.Data.OleDb

Module ModuleFunction

    Public QTY_EDIT As String = ""
    Public TRANSACTION_ID_EDIT As String = ""
    Public INVOICE_TYPE_EDIT As String = ""


    Public INVOICE_NO_SMN As String = ""
    Public PART_NO_SMN As String = ""
    Public TRANSACTION_ID_SMN As String = ""
    Public TISI_SUBMIT_NO_SMN As String = ""
    Public TISI_LICENSE_NO_SMN As String = ""
    Public TISI_SUBMIT_DATE_SMN As DateTime

    Public INVOICE_NO_CEN As String = ""
    Public CUSTOMS_ENTRY_NO_CEN As String = ""

    Public TISI_Data_CALCULATE As New List(Of IFSData)

    Public TISI_Data_OERETURN As New List(Of IFSData)

    Dim OLEDB_Conn_1 As OleDbConnection
    Dim OLEDB_Comm_1 As OleDbCommand
    Dim OLEDB_Dr_1 As OleDbDataReader

    Public PART_NO_SCP As String = ""
    Public PART_DESCRIPTION_SCP As String = ""
    Public PART_SPEC_NO_SCP As String = ""
    Public PART_CATEGORY_SCP As String = ""
    Public DATED_SCP As DateTime = Get_DateNow_From_Server()
    Public DATED2_SCP As DateTime
    Public QUANTITY_SCP As String = ""
    Public QTY_SCP As String = ""
    Public BALANCE_SCP As String = ""
    Public INVOICE_TYPE_SCP As String = ""
    Public INVOICE_NO_SCP As String = ""
    Public CUSTOMS_ENTRY_NO_SCP As String = ""
    Public TISI_SUBMIT_NO_SCP As String = ""
    Public TISI_SUBMIT_DATE_SCP As String = ""
    Public TISI_LICENSE_NO_SCP As String = ""
    Public PARENT_PART_NO_SCP As String = ""
    Public PARENT_CATEGORY_SCP As String = ""
    Public TRANSACTION_ID_SCP As String = ""
    Public CREATE_DATE_SCP As DateTime = Get_DateNow_From_Server()

    Public PARTNO_SD As String
    Public MI_SD As String
    Public Re_SD As String
    Public Report_SD As DateTime

    Public TRAN_ID As String = ""
    Public IN_NO As String = ""
    Public PPN As String = ""
    Public QUAN As String = ""

    Public dDateEmpty As DateTime
    Public C_Status As String
    Public RP_Names As String
    Public RP_Codes As String
    Public RP_PartNo As String
    Public RP_MI As String
    Public dt_TISI_Data As New DataTable()

    Public sSql_Export_Excel_REPORT As String
    Public sSql_Export_Excel_REPORT_Count As String

    Public sSql_Export_Master_Excel As String
    Public sSql_Export_Master_Excel_Count As String

    Public sSql_Export_Summary As String
    Public sSql_Export_Summary_Count As String

    Public sSql_Export_Excel_IFS_Data As String
    Public sSql_Export_Excel_IFS_Data_Count As String

    Public sSql_Export_Excel_Double As String
    Public sSql_Export_Excel_Double_Count As String

    Function Get_DateNow_From_Server() As DateTime



    End Function

    Function Create_NewDateTime(ByVal year_ As String, ByVal month_ As String, ByVal day_ As String, ByVal hour_ As String, ByVal minute_ As String, ByVal secound_ As String) As DateTime

        Return New DateTime(year_, month_, day_, hour_, minute_, secound_)

    End Function

    Function Convert_Date(ByVal sDate_Format As String) As DateTime

        Dim aryDate() As String

        Dim sDD As String
        Dim sMM As String
        Dim sYY As String

        aryDate = Split(sDate_Format, "/")
        sDD = aryDate(2)
        sMM = aryDate(1)
        sYY = aryDate(0)

        Try
            sDD = Format(CInt(sDD), "00")
            sMM = Format(CInt(sMM), "00")
            sYY = Format(CInt(sYY), "0000")
            Convert_Date = Create_NewDateTime(sYY, sMM, sDD, "00", "00", "00")
        Catch ex As Exception
            Convert_Date = Create_DateEmpty()
        End Try


    End Function

    Function Create_DateEmpty() As DateTime

        Return New DateTime("1900", "01", "01", "00", "00", "00")

    End Function

    Function Get_Replace_SingleQuote(ByVal sReplace_Text As String) As String

        Get_Replace_SingleQuote = sReplace_Text.Replace("'", "''")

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
