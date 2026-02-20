using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mResultsSheet
{
    public class mResultsSheet
    {
    }

    public class Model_Resaults_Sheet
    {
        public List<GET_DATA_HEADER> GET_DATA_HEADERs { get; set; }
        public List<GET_DATA_BODY> GET_DATA_BODYs { get; set; }
        public List<GET_DATA_Options> GET_DATA_Optionss { get; set; }
        public List<GET_DDL_FQ> GET_DDL_FQs { get; set; }
        public List<GET_DDL_SF> GET_DDL_SFs { get; set; }
        public List<GET_DATA_TIME_CHECK> GET_DATA_TIME_CHECKs { get; set; }
        public List<GET_DATA_VALUE_DAILY> GET_DATA_VALUE_DAILYs { get; set; }
        public List<GET_DATA_DAILY_CHECK> GET_DATA_DAILY_CHECKs { get; set; }
        public List<REMARK_HISTORY> REMARK_HISTORYs { get; set; }
        public List<Monthly_Approval_LD> Monthly_Approval_LDs { get; set; }
        public List<Monthly_Approval_SV> Monthly_Approval_SVs { get; set; }
        public List<GET_DATA_Daily_app> GET_DATA_Daily_apps { get; set; }
        public List<GET_DATA_count_stock> GET_DATA_count_stocks { get; set; }
        public List<GET_DATA_TIME_CHECK_PRINT> GET_DATA_TIME_CHECK_PRINTs { get; set; }
        public List<GET_REMARK_SHEET> GET_REMARK_SHEETs { get; set; }
    }

    public class GET_REMARK_SHEET
    {
        public string remark_sheet_id { get; set; }
        public string remark_value { get; set; }
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string sheet_month { get; set; }
        public string sheet_years { get; set; }

    }

    public class Monthly_Remark_in
    {
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string years { get; set; }
        public string month { get; set; }
        public string remark_value { get; set; }
    }

    public class GET_DATA_TIME_CHECK_PRINT
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string condition_stock { get; set; }
    }
    public class GET_DATA_count_stock
    {
        public string shift_id { get; set; }
        public string stock_no { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string check_date_val { get; set; }
        public string timey { get; set; }

    }

    public class GET_DATA_Daily_app
    {
        public string daily_approval_id { get; set; }
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string shift_id { get; set; }
        public string machine_no { get; set; }
        public string sheet_day { get; set; }
        public string sheet_month { get; set; }
        public string sheet_years { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
        public string approved_date_val { get; set; }
        public string condition_stock { get; set; }
        public string stock_no { get; set; }
        public string timey { get; set; }
    }

    public class Monthly_Approval_LD
    {
        public string monthly_approval_id_LD { get; set; }
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string sheet_month { get; set; }
        public string sheet_years { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
        public string approved_date_val { get; set; }
    }

    public class Monthly_Approval_SV
    {
        public string monthly_approval_id_SV { get; set; }
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string sheet_month { get; set; }
        public string sheet_years { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
        public string approved_date_val { get; set; }
    }


    public class REMARK_HISTORY
    {
        public string daily_check_id_HS { get; set; }
        public string sort_app { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string effective_date { get; set; }
        public string machine_no { get; set; }
        public string type_input { get; set; }
        public string value_input { get; set; }
        public string type_status { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string frequency_id { get; set; }
        public string stock_no { get; set; }
        public string condition_stock { get; set; }
        public string method_ids { get; set; }
        public string method_names { get; set; }
        public string check_date { get; set; }
        public string remark_check_daily { get; set; }
        public string status { get; set; }
        public string status_noti { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string check_date_val { get; set; }
    }


    public class GET_DATA_DAILY_CHECK
    {
        public string header_daily_check_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string condition_stock { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string control_no { get; set; }
        public string check_date { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
        public string daily_status { get; set; }
        public string stock_no { get; set; }
        public string daily_approval_by { get; set; }
        public string daily_approval_date { get; set; }
        public string remark_approval { get; set; }
        public string remark_rejeck { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string check_date_val { get; set; }
    }

    public class GET_DATA_VALUE_DAILY
    {
        public string daily_check_id { get; set; }
        public string sort_app { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string effective_date { get; set; }
        public string machine_no { get; set; }
        public string type_input { get; set; }
        public string value_input { get; set; }
        public string type_status { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string frequency_id { get; set; }
        public string stock_no { get; set; }
        public string condition_stock { get; set; }
        public string method_ids { get; set; }
        public string method_names { get; set; }
        public string check_date { get; set; }
        public string remark_check_daily { get; set; }
        public string status { get; set; }
        public string status_noti { get; set; }
        public string check_date_val { get; set; }
    }


    public class GET_DATA_TIME_CHECK
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string condition_stock { get; set; }
        public string timey { get; set; }
    }

    public class GET_DDL_SF
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
    }

    public class GET_DDL_FQ
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }
    }

    public class GET_DATA_Options
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string detail_option_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string revision { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string conditional { get; set; }

        public string option_value_text { get; set; }
        public string option_value_int { get; set; }
        public string option_value_date { get; set; }
        public string option_value_date_val { get; set; }
        public string check_date_val { get; set; }
        public string machine_no { get; set; }
    }


    public class GET_DATA_BODY
        {
            public string sheet_id { get; set; }
            public string prod_line_id { get; set; }
            public string machine_no { get; set; }
            public string revision { get; set; }
            public string control_no { get; set; }
            public string project_id { get; set; }
            public string frequency_id { get; set; }
            public string frequency_name { get; set; }
            public string shift_id { get; set; }
            public string shift_name { get; set; }
            public string shape_id_LD { get; set; }
            public string shape_LD { get; set; }
            public string texts_LD { get; set; }
            public string color_LD { get; set; }
            public string remark_LD { get; set; }
            public string listorder_id { get; set; }
            public string listorder_name { get; set; }
            public string shape_id_LO { get; set; }
            public string shape_LO { get; set; }
            public string texts_LO { get; set; }
            public string color_LO { get; set; }
            public string remark_LO { get; set; }
            public string method_ids { get; set; }
            public string method_names { get; set; }
            public string sort_app { get; set; }
            public string type_input { get; set; }
            public string listorderdetail_id { get; set; }
            public string listorderdetail_name { get; set; }

            public string SC_status_LD { get; set; }
            public string SC_status_LO { get; set; }

            public string listorder_upload_id { get; set; }
            public string file_name { get; set; }
            public string file_type { get; set; }
            public string file_size { get; set; }
            public string file_path { get; set; }
    }




    public class GET_DATA_HEADER
    {
        public string check_date_val { get; set; }
        public string check_date { get; set; }
        public string header_check_sheet_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string effective_date_val { get; set; }
        public string shift_work { get; set; }
    }

    public class PARAMETER_RESAULT_SHEET
    {
        public string project_id { get; set; }
        public string shift_work { get; set; }
        public string sheet_id { get; set; }
        public string prod_line_id { get; set; }
        public string machine_no { get; set; }
        public string years { get; set; }
        public string month { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string shift_id { get; set; }
    }

    public class Monthly_Approval_LD_in
    {
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string years { get; set; }
        public string month { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
    }

    public class Monthly_Approval_SV_in
    {
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string years { get; set; }
        public string month { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
    }

    public class Return_Result_macs
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int mac_id { get; set; }
        public string mac_id_2 { get; set; }

    }

    public class Daily_Approval_in
    {
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string shift_id { get; set; }
        public string revision { get; set; }
        public string machine_no { get; set; }
        public string years { get; set; }
        public string month { get; set; }
        public string sheet_day { get; set; }
        public string approved_date { get; set; }
        public string approved_by { get; set; }
        public string timey { get; set; }
        public string condition_stock { get; set; }
        public string stock_no { get; set; }
    }




}