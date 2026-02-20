using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mCreateForm
{
    public class mCreateForm
    {
    }

    public class Model_Master_DDL
    {
        public List<PJ_DDL_CF> PJ_DDL_CFs { get; set; }
        public List<Conno_DDL_CF> Conno_DDL_CFs { get; set; }
        public List<Load_Data_CF> Load_Data_CFs { get; set; }
        public List<add_Data_CF> add_Data_CFs { get; set; }
        public List<ListD_Method> ListD_Methods { get; set; }
        public List<ListD_Option> ListD_Options { get; set; }
        public List<ListD_Shift> ListD_Shifts { get; set; }
        public List<Conno_Revision_CF> Conno_Revision_CFs { get; set; }
        public List<Load_header_RV> Load_header_RVs { get; set; }
        public List<Load_detail_RV> Load_detail_RVs { get; set; }
        public List<Current_Rivision> Current_Rivisions { get; set; }
    }

    public class Current_Rivision
    {
        public string header_check_sheet_id { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
    }

    public class Load_detail_RV
    {
        public string detail_check_sheet_id { get; set; }
        public string header_check_sheet_id { get; set; }
        public string sort_app { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string stock_no { get; set; }
        public string listo_SC_status { get; set; }
        public string listo_shape_id { get; set; }
        public string type_status { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string listd_SC_status { get; set; }
        public string listd_shape_id { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
    }

    public class Load_header_RV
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
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class Conno_Revision_CF
    {
        public string revision { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string effective_date { get; set; }
        public string header_check_sheet_id { get; set; }

    }

    public class ListD_Shift
    {
        public string detail_shift_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string shift_id { get; set; }
        public string detail_check_sheet_id { get; set; }
    }

    public class ListD_Option
    {
        public string detail_option_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string detail_check_sheet_id { get; set; }
    }

    public class ListD_Method
    {
        public string detail_method_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string method_id { get; set; }
        public string detail_check_sheet_id { get; set; }

    }

    public class add_Data_CF
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string sheet_status { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }
        public string project_status { get; set; }

        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string equip_status { get; set; }

        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string stock_no { get; set; }
        public string listo_SC_status { get; set; }
        public string listo_shape_id { get; set; }
        public string listo_status { get; set; }
        public string type_status { get; set; }

        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string listd_SC_status { get; set; }
        public string listd_shape_id { get; set; }
        public string listd_status { get; set; }
    }

    public class Load_Data_CF
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string sheet_status { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }
        public string project_status { get; set; }

        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string equip_status { get; set; }

        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string stock_no { get; set; }
        public string listo_SC_status { get; set; }
        public string listo_shape_id { get; set; }
        public string listo_status { get; set; }
        public string type_status { get; set; }

        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string listd_SC_status { get; set; }
        public string listd_shape_id { get; set; }
        public string listd_status { get; set; }
    }

    public class Conno_DDL_CF
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }

    }

    public class PJ_DDL_CF
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class Return_Result_CF
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int CF_id { get; set; }
        public string CF_id_2 { get; set; }

    }

    public class ListDataRevision
    {
        public Data_Header_Revision model { get; set; }
        public List<List_Detail_CheckSheet> List_Detail_CheckSheets { get; set; }

    }

    public class Data_Header_Revision
    {
        public string project_id_CF { get; set; }
        public string project_name_CF { get; set; }
        public string equipment_id_CF { get; set; }
        public string equipment_name_CF { get; set; }
        public string control_no_CF { get; set; }
        public string sheet_id_CF { get; set; }
        public string sheet_name_CF { get; set; }
        public string status_CF { get; set; }
        public string revision_CF { get; set; }
        public string effective_date_CF { get; set; }
        public string create_by_CF { get; set; }
        public string header_id_CF { get; set; }
    }

    public class List_Detail_CheckSheet
    {
        public string sort_app { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string stock_no { get; set; }
        public string listo_SC_status { get; set; }
        public string listo_shape_id { get; set; }
        public string type_status { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string listd_SC_status { get; set; }
        public string listd_shape_id { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }

    }



}