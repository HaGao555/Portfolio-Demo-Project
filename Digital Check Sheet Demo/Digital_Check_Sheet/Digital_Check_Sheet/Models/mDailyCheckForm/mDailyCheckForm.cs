using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mDailyCheckForm
{
    public class mDailyCheckForm
    {
    }

    public class Model_Daily_Check
    {
        public List<LOAD_DATA_CHECK_LIST> LOAD_DATA_CHECK_LISTs { get; set; }
        public List<Option_Check_List> Option_Check_Lists { get; set; }
        public List<Header_Check_List> Header_Check_Lists { get; set; }
        public List<deatail_check_daily> deatail_check_dailys { get; set; }
        public List<detail_check_daily_option> detail_check_daily_options { get; set; }
        public List<History_record> History_records { get; set; }
        public List<GET_OPTIONS_VAL> GET_OPTIONS_VALs { get; set; }
    }

    public class GET_OPTIONS_VAL
    {
        public string detail_option_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string listorder_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string machine_no { get; set; }
        public string conditional { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string option_value_text { get; set; }
        public string option_value_int { get; set; }
        public string option_value_date { get; set; }
        public string stock_no { get; set; }
        public string status { get; set; }
        public string create_date { get; set; }
        public string check_date { get; set; }

    }

    public class History_record
    {
        public string status_noti { get; set; }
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
        public string listorder_upload_id { get; set; }
        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string file_path { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string method_ids { get; set; }
        public string method_names { get; set; }
        public string check_date { get; set; }
        public string remark_check_daily { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string shop_order { get; set; }
    }

    public class detail_check_daily_option
    {
        public string daily_check_option_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string listorder_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string machine_no { get; set; }
        public string conditional { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string option_value_text { get; set; }
        public string option_value_int { get; set; }
        public string option_value_date { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string stock_no { get; set; }
        public string detail_option_id { get; set; }
    }


    public class deatail_check_daily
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
        public string listorder_upload_id { get; set; }
        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string file_path { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string method_ids { get; set; }
        public string method_names { get; set; }
        public string check_date { get; set; }
        public string remark_check_daily { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
    }


    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int or_id { get; set; }
        public string or_id_2 { get; set; }

    }
    public class Header_Check_List
    {
        public string header_daily_check_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string control_no { get; set; }
        public string check_date { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
        public string daily_status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string stock_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }

    }

    public class Option_Check_List
    {
        public string stock_no { get; set; }
        public string detail_option_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string option_value_text { get; set; }
        public string option_value_int { get; set; }
        public string option_value_date { get; set; }
        public string conditional { get; set; }
    }

    public class LOAD_DATA_CHECK_LIST
    {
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
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string shift_id { get; set; }
        public string shift_name { get; set; }

        public string sort_app { get; set; }
        public string frequency_id { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }

        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string shape { get; set; }

        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string file_path { get; set; }
        public string listorder_upload_id { get; set; }

        public string method_ids { get; set; }
        public string method_names { get; set; }

    }

    public class Parameter_Check_List
    {
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string pattern_line { get; set; }
        public string position_line { get; set; }
        public string time_check { get; set; }
        public string check_date { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }

        public string stock_no { get; set; }
        public string shift { get; set; }
        public string condition_stock { get; set; }
        public string create_by { get; set; }
        public string machine_no { get; set; }
        public string shop_order { get; set; }
    }

    public class Parameter_update_status
    {
        public string condition_stock { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string machine_no { get; set; }
        public string check_date { get; set; }
        public string stock_no { get; set; }
        public string daily_check_id { get; set; }
        public string header_daily_check_id { get; set; }
        public string update_by { get; set; }
    }



}