using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mNGNEngineer
{
    public class mNGNEngineer
    {
    }

    public class Model_Master_CSD
    {
        public List<GET_DDL_PJ_NGN> GET_DDL_PJ_NGNs { get; set; }
        public List<load_DARA_NGN> load_DARA_NGNs { get; set; }
        public List<SET_DATA_NG_LIST> SET_DATA_NG_LISTs { get; set; }
        public List<SET_DATA_NG_LIST_options> SET_DATA_NG_LIST_optionss { get; set; }

        public List<GET_DDL_PL_NGN> GET_DDL_PL_NGNs { get; set; }
        public List<GET_DDL_FQ_NGN> GET_DDL_FQ_NGNs { get; set; }
        public List<GET_DDL_REV_NGN> GET_DDL_REV_NGNs { get; set; }
        public List<GET_DDL_CONNO_NGN> GET_DDL_CONNO_NGNs { get; set; }
        public List<GET_DDL_SHIFT_NGN> GET_DDL_SHIFT_NGNs { get; set; }
    }

    public class GET_DDL_SHIFT_NGN
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }

    }
    public class GET_DDL_CONNO_NGN
    {
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }

    }

    public class GET_DDL_REV_NGN
    {
        public string revision { get; set; }

    }

    public class GET_DDL_FQ_NGN
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }

    }

    public class GET_DDL_PL_NGN
    {
        public string owner_line_id { get; set; }
        public string project_id { get; set; }
        public string Emp_No { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }

    }

    public class SET_DATA_NG_LIST_options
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

    public class SET_DATA_NG_LIST
    {
        public string header_daily_check_id { get; set; }
        public string check_date_para { get; set; }
        public string status_noti { get; set; }
        public string prod_line_name { get; set; }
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
    public class load_DARA_NGN
    {
        public string status_noti { get; set; }
        public string prod_line_name { get; set; }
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


    public class GET_DDL_PJ_NGN
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }



}




