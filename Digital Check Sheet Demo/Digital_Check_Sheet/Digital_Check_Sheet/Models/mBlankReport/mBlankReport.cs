using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mBlankReport
{
    public class mBlankReport
    {
    }

    public class Model_Resaults_Sheet
    {
        public List<GET_DATA_HEADER> GET_DATA_HEADERs { get; set; }
        public List<GET_DATA_BODY> GET_DATA_BODYs { get; set; }
        public List<GET_DATA_Options> GET_DATA_Optionss { get; set; }
        public List<GET_DATA_TIME_CHECK> GET_DATA_TIME_CHECKs { get; set; }
        public List<GET_DDL_FQ> GET_DDL_FQs { get; set; }
        public List<GET_DDL_SF> GET_DDL_SFs { get; set; }
        public List<GET_DATA_TIME_CHECK_PRINT> GET_DATA_TIME_CHECK_PRINTs { get; set; }



    }

    public class GET_DATA_TIME_CHECK_PRINT
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string condition_stock { get; set; }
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

    public class GET_DATA_TIME_CHECK
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string condition_stock { get; set; }
        public string timey { get; set; }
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
        public string effective_date_val { get; set; }
    }
    public class PARAMETER_BLANK_REPORT
    {
        public string header_check_sheet_id { get; set; }
        public string revision { get; set; }
        public string project_id { get; set; }
        public string sheet_id { get; set; }
        public string shift_id { get; set; }
        public string frequency_id { get; set; }

    }

}