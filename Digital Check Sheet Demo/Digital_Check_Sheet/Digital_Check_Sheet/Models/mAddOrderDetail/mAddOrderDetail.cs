using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mAddOrderDetail
{
    public class mAddOrderDetail
    {
    }

    public class Model_Master_Select_DropDown_ListD
    {
        public List<ProjectD> Master_Select_Project_ListD { get; set; }
        public List<MethodD> Master_Select_Method_ListD { get; set; }
        public List<ShiftD> Master_Select_Shift_ListD { get; set; }
        public List<FrequencyD> Master_Select_Frequency_ListD { get; set; }
        public List<ConnoListD> Master_Select_Conno_ListD { get; set; }
        public List<SCListD> Master_Select_SC_ListD { get; set; }
        public List<ListOListD> Master_Select_ListOListD { get; set; }
        public List<CListD_name> CListD_names { get; set; }
        public List<load_ListD> load_listDs { get; set; }

    }


    public class load_ListD
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }

    }


    public class CListD_name
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string listorder_id { get; set; }

    }


    public class ListOListD
    {
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }

    }


    public class SCListD
    {
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string project_id { get; set; }
        public string remark { get; set; }
        public string status { get; set; }

    }

    public class ConnoListD
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }

    }


    public class ShiftD
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }
    public class FrequencyD
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class MethodD
    {
        public string method_id { get; set; }
        public string method_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class ProjectD
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class ListDDataViewModel
    {
        public m_ListD_save model { get; set; }
        public List<method_listD> method_listDs { get; set; }
        public List<shift_listD> shift_listDs { get; set; }
        public List<Option_listD> Option_listDs { get; set; }
    }


    public class m_ListD_save
    {
        public string project_ListD { get; set; }
        public string sheetID_ListD { get; set; }
        public string ListO_Name_ListD { get; set; }
        public string status_ListD { get; set; }
        public string Name_ListD { get; set; }
        public string frequency_ListD { get; set; }
        public string type_in_ListD { get; set; }
        public string min_val_ListD { get; set; }
        public string max_val_ListD { get; set; }
        public string shape_id_ListD { get; set; }
        public string SC_status_ListD { get; set; }
        public string create_by_ListD { get; set; }
        public string stock_no_ListD { get; set; }
        public string type_status_ListD { get; set; }
    }
    public class method_listD
    {
        public string method_id { get; set; }
    }
    public class shift_listD
    {
        public string shift_id { get; set; }
    }
    public class Option_listD
    {
        public string option_head { get; set; }
        public string option_foot { get; set; }
        public string option_type { get; set; }
    }

    public class Return_Result_listD
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int dr_id { get; set; }
        public string dr_id_2 { get; set; }

    }


}