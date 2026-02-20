using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mCheckSheetRevision
{
    public class mCheckSheetRevision
    {
    }

    public class DDL_GCSR
    {
        public List<Load_data_sheet_GCSR> Load_data_sheet_GCSRs { get; set; }
        public List<C_Rev> C_Revs { get; set; }
        public List<C_EFF> C_EFFs { get; set; }
        public List<LOAD_SHEET_NAME> LOAD_SHEET_NAMEs { get; set; }
        public List<LOAD_REVISION> LOAD_REVISIONs { get; set; }
        public List<load_table_ED> load_table_EDs { get; set; }
        public List<Get_data_copy> Get_data_copys { get; set; }
        public List<Get_max_rev> Get_max_revs { get; set; }
        public List<Get_listO_copy> Get_listO_copys { get; set; }
        public List<Get_listD_copy> Get_listD_copys { get; set; }
        public List<Get_Method_copy> Get_Method_copys { get; set; }
        public List<Get_Option_copy> Get_Option_copys { get; set; }
        public List<Get_Shift_copy> Get_Shift_copys { get; set; }
        public List<CheckListRev> CheckListRevs { get; set; }
    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int or_id { get; set; }
        public string or_id_2 { get; set; }

    }

    public class CheckListRev
    {
        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }

    }

    public class Get_Shift_copy
    {
        public string detail_shift_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string shift_id { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }

    }

    public class Get_Option_copy
    {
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
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string conditional { get; set; }

    }

    public class Get_Method_copy
    {
        public string detail_method_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string method_id { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }

    }

    public class Get_listD_copy
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string sort_app { get; set; }
        public string listorderdetail_name { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string control_no { get; set; }
        public string frequency_id { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }

    }

    public class Get_listO_copy
    {
        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string listorder_upload_id { get; set; }
        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string file_path { get; set; }


    }

    public class Get_max_rev
    {
        public string header_check_sheet_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }

    }

    public class Get_data_copy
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

    }

    public class load_table_ED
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

    public class C_EFF
    {
        public string effective_date { get; set; }

    }

    public class LOAD_REVISION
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
        public string status { get; set; }

    }

    public class LOAD_SHEET_NAME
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
        public string status { get; set; }

    }

    public class C_Rev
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
    }

    public class Load_data_sheet_GCSR
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string status { get; set; }
        public string equipment_name { get; set; }
        public string project_name { get; set; }
    }


    public class data_S_GCSR
    {
        public string project_id_SR { get; set; }
        public string project_name_SR { get; set; }
        public string equipment_id_SR { get; set; }
        public string equipment_name_SR { get; set; }
        public string sheet_id_SR { get; set; }
        public string control_no_SR { get; set; }
        public string status_SR { get; set; }
        public string sheet_name_SR { get; set; }
        public string revision_SR { get; set; }
        public string effective_date_SR { get; set; }
        public string create_by_SR { get; set; }


    }

    public class Return_Result_GCSR
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int GCSR_id { get; set; }
        public string GCSR_id_2 { get; set; }

    }

    public class data_S_Copy_rev
    {
        public string control_no { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string sheet_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string sheet_id { get; set; }
        public string create_by { get; set; }

        public string old_rev { get; set; }


    }

    
}