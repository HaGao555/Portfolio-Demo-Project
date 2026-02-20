using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mCheckSheetFilter
{
    public class mCheckSheetFilter
    {
    }

    public class Model_Master_CSD
    {
        public List<DDL_PJ_CSD> DDL_PJ_CSDsFF { get; set; }
        public List<DDL_PJ_CSD> DDL_PJ_CSDs { get; set; }
        public List<DDL_PL_CSD> DDL_PL_CSDs { get; set; }
        public List<DDL_PT_CSD> DDL_PT_CSDs { get; set; }
        public List<LOAD_DATA_TC> LOAD_DATA_TCs { get; set; }
        public List<DDL_PST_CSD> DDL_PST_CSDs { get; set; }
        public List<LOAD_DATA_frequency> LOAD_DATA_frequencys { get; set; }

        public List<stock_list> stock_lists { get; set; }
        public List<timeCheck_list> timeCheck_lists { get; set; }
        public List<LOAD_DATA_ProdL> LOAD_DATA_ProdLs { get; set; }
        public List<LOAD_DATA_pattern> LOAD_DATA_patterns { get; set; }
        public List<LOAD_DATA_position> LOAD_DATA_positions { get; set; }
        public List<LOAD_DATA_sheet> LOAD_DATA_sheets { get; set; }
        public List<LOAD_DATA_time_Check> LOAD_DATA_time_Checks { get; set; }
        public List<DDL_shift> DDL_shifts { get; set; }
        public List<SHOP_ORDER_STOCK> SHOP_ORDER_STOCKs { get; set; }
        public List<LOAD_DATA_status> LOAD_DATA_statuss { get; set; }
    }

    public class LOAD_DATA_status
    {
        public string header_daily_check_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string control_no { get; set; }
        public string check_date { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
        public string stock_no { get; set; }
        public string condition_stock { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string total_checks { get; set; }
        public string ok_status { get; set; }
        public string ng_status { get; set; }
        public string daily_status { get; set; }
        public string daily_status_text { get; set; }
    }

    public class SHOP_ORDER_STOCK
    {
        public string WORK_ORDER { get; set; }
        public string MODEL_NO { get; set; }

    }


    public class DDL_shift
    {
        public string working_shift_id { get; set; }
        public string working_shift_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }

    }


    public class LOAD_DATA_frequency
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }

    }

    public class LOAD_DATA_sheet
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string control_no { get; set; }
        public string prod_line_id { get; set; }
        public string pattern_line { get; set; }
        public string position_line { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string header_check_sheet_id { get; set; }
        public string machine_no { get; set; }
        public string daily_status { get; set; }
        public string equipment_id { get; set; }
        public string check_date { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string stock_no { get; set; }
        public string condition_stock { get; set; }
        public string frequency_id { get; set; }
    }

    public class LOAD_DATA_time_Check
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }

        public string condition_stock { get; set; }
    }

    public class LOAD_DATA_position
    {
        public string position_line { get; set; }

    }

    public class LOAD_DATA_pattern
    {
        public string pattern_line { get; set; }

    }
    public class LOAD_DATA_ProdL
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }


    }

    public class stock_list
    {
        public string stock_no { get; set; }

    }

    public class timeCheck_list
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }


    }

    public class LOAD_DATA_TC
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string project_id { get; set; }


    }

    public class DDL_PST_CSD
    {
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string position_line { get; set; }
        public string pattern_line { get; set; }


    }

    public class DDL_PT_CSD
    {
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string pattern_line { get; set; }

    }

    public class DDL_PL_CSD
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }


    }

    public class DDL_PJ_CSD
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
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

    public class OBJ_DELETE_DX
    {
        public string header_check_sheet_id { get; set; }
        public DateTime check_date { get; set; }
        public string equipment_id { get; set; }
        public string machine_no { get; set; }
        public string pattern_line { get; set; }
        public string position_line { get; set; }
        public string prod_line_id { get; set; }
        public string project_id { get; set; }
        public string revision { get; set; }
        public string sheet_id { get; set; }
        public string shift_work { get; set; }
        public string shift_id { get; set; }
        public string frequency_id { get; set; }
        public string stock_no { get; set; }
        public string condition_stock { get; set; }
    }

  


}