using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mCheckSheetList
{
    public class mCheckSheetList
    {
    }

    public class Model_Master_APP
    {
        public List<load_DARA_APP> load_DARA_APPs { get; set; }
        public List<SET_LIST_CHECK_APP> SET_LIST_CHECK_APPs { get; set; }
        public List<SET_LIST_CHECK_APP_options> SET_LIST_CHECK_APP_optionss { get; set; }
        public List<GET_DDL_PJ_APP> GET_DDL_PJ_APPs { get; set; }
        public List<GET_DDL_PL_APP> GET_DDL_PL_APPs { get; set; }
        public List<GET_DDL_POS_APP> GET_DDL_POS_APPs { get; set; }
        public List<GET_DDL_STATUS_APP> GET_DDL_STATUS_APPs { get; set; }
    }

    public class GET_DDL_STATUS_APP
    {
        public string project_id { get; set; }
        public string daily_status { get; set; }
        public string daily_status_text { get; set; }


    }

    public class GET_DDL_POS_APP
    {
        public string position_line { get; set; }
        public string project_id { get; set; }
        public string prod_line_id { get; set; }


    }

    public class GET_DDL_PL_APP
    {
        public string owner_line_id { get; set; }
        public string project_id { get; set; }
        public string Emp_No { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }

    }
    public class GET_DDL_PJ_APP
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }
    public class SET_LIST_CHECK_APP_options
    {
        public string daily_check_option_id { get; set; }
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
        public string check_date { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }


    }

    public class SET_LIST_CHECK_APP
    {
        public string check_date_para { get; set; }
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
        public string status_noti { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
    }



    public class load_DARA_APP
    {
        public string check_date_para { get; set; }
        public string header_daily_check_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }
        public string control_no { get; set; }
        public string check_date { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
        public string daily_status { get; set; }
        public string stock_no { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string daily_status_text { get; set; }

        public string sort_sheet_no { get; set; }
        public string position_line { get; set; }
        public string pattern_line { get; set; }
    }

    public class param_DELETE
    {
        public string header_daily_check_id { get; set; }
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

    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int or_id { get; set; }
        public string or_id_2 { get; set; }

    }



}