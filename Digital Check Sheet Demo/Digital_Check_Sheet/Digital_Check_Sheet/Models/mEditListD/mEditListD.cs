using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mEditListD
{
    public class mEditListD
    {
    }

    public class Model_Data_Edit_ListD
    {
        public List<ListD_data_Edit> ListD_data_Edits { get; set; }
        public List<ListD_data_Edit_method> ListD_data_Edit_methods { get; set; }
        public List<ListD_data_Edit_option> ListD_data_Edit_options { get; set; }
        public List<ListD_data_Edit_shift> ListD_data_Edit_shifts { get; set; }
        public List<MethodDE> Master_Select_Method_ListDE { get; set; }
        public List<ShiftDE> Master_Select_Shift_ListDE { get; set; }
        public List<FrequencyDE> Master_Select_Frequency_ListDE { get; set; }
        public List<SCListDE> SCListDEs { get; set; }
        public List<CListDE_name> CListDE_names { get; set; }
    }

    public class CListDE_name
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string listorder_id { get; set; }

    }

    public class SCListDE
    {
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string project_id { get; set; }
        public string remark { get; set; }
        public string status { get; set; }

    }

    public class ShiftDE
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }
    public class FrequencyDE
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class MethodDE
    {
        public string method_id { get; set; }
        public string method_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class ListD_data_Edit_shift
    {
        public string detail_shift_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string shift_id { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
    }

    public class ListD_data_Edit_option
    {
        public string detail_option_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
    }

    public class ListD_data_Edit_method
    {
        public string detail_method_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string method_id { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
    }

    public class ListD_data_Edit
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }

    }


    public class ListDEDataViewModel
    {
        public m_ListDE_save model { get; set; }
        public List<method_listDE> method_listDEs { get; set; }
        public List<shift_listDE> shift_listDEs { get; set; }
        public List<Option_listDE> Option_listDEs { get; set; }
    }

    public class m_ListDE_save
    {
        public string id_listD { get; set; }
        public string status_ListDE { get; set; }
        public string Name_ListDE { get; set; }
        public string frequency_ListDE { get; set; }
        public string type_in_ListDE { get; set; }
        public string min_val_ListDE { get; set; }
        public string max_val_ListDE { get; set; }
        public string shape_id_ListDE { get; set; }
        public string SC_status_ListDE { get; set; }
        public string create_by_ListDE { get; set; }
        public string type_status_ListDE { get; set; }
        public string stock_no_ListDE { get; set; }

    }
    public class method_listDE
    {
        public string method_id { get; set; }
    }
    public class shift_listDE
    {
        public string shift_id { get; set; }
    }
    public class Option_listDE
    {
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
    }

    public class Return_Result_listDE
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int dr_id { get; set; }
        public string dr_id_2 { get; set; }

    }

}