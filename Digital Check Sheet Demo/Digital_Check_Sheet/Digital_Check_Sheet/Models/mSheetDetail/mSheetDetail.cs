using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mSheetDetail
{
    public class mSheetDetail
    {
    }

    public class Data_SD
    {
        public List<Load_Detail_SD> Load_Detail_SDs { get; set; }
        public List<Load_SC_SD> Load_SC_SDs { get; set; }
        public List<ListO_name> ListO_Names { get; set; }
        public List<load_ListO> load_ListOs { get; set; }
        public List<Get_photos> Get_photoss { get; set; }
        public List<Get_LO_checkD> Get_LO_checkDs { get; set; }
        public List<DDL_listO> DDL_listOs { get; set; }
        public List<MethodD> Master_Select_Method_ListD { get; set; }
        public List<ShiftD> Master_Select_Shift_ListD { get; set; }
        public List<FrequencyD> Master_Select_Frequency_ListD { get; set; }
        public List<load_ListD> load_listDs { get; set; }
        public List<Get_Data_Main_LD_E> Get_Data_Main_LD_Es { get; set; }
        public List<Get_Data_Method_LD_E> Get_Data_Method_LD_Es { get; set; }
        public List<Get_Data_Option_LD_E> Get_Data_Option_LD_Es { get; set; }
        public List<Get_Data_Shift_LD_E> Get_Data_Shift_LD_Es { get; set; }
        public List<Get_ListD_For_Delete> Get_ListD_For_Deletes { get; set; }
        public List<Load_data_main_sheet> Load_data_main_sheets { get; set; }
        //public List<sort_update_list> sort_update_lists { get; set; }
    }
    public class ListODataViewModel
    {
        public m_ListO_edit modelE { get; set; }
        public m_ListO_save model { get; set; }
        public List<FileDataViewModel> FileList { get; set; }
    }

    public class ListDDataViewModel
    {
        public m_ListD_save model { get; set; }
        public List<method_listD> method_listDs { get; set; }
        public List<shift_listD> shift_listDs { get; set; }
        public List<Option_listD> Option_listDs { get; set; }
    }

    public class SortUpdateItem
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sort_app { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }

    }

    public class Load_data_main_sheet
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string sort_app { get; set; }
        public string listorderdetail_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string D_SC_status { get; set; }
        public string D_shape_id { get; set; }
        public string D_status { get; set; }

        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string O_SC_status { get; set; }
        public string O_shape_id { get; set; }
        public string O_status { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }
        public string sheet_name { get; set; }

        public string shapeD { get; set; }
        public string textsD { get; set; }
        public string colorD { get; set; }
        public string remarkD { get; set; }

        public string shapeO { get; set; }
        public string textsO { get; set; }
        public string colorO { get; set; }
        public string remarkO { get; set; }

        public string methods { get; set; }
        public string shifts { get; set; }

    }

    public class Get_ListD_For_Delete
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }

    }

    public class Get_Data_Shift_LD_E
    {
        public string detail_shift_id { get; set; }

        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }

        public string shift_id { get; set; }

    }

    public class Get_Data_Option_LD_E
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
        public string conditional { get; set; }

    }

    public class Get_Data_Method_LD_E
    {
        public string detail_method_id { get; set; }

        public string listorderdetail_id { get; set; }
        public string listorder_id { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }

        public string method_id { get; set; }

    }

    public class Get_Data_Main_LD_E
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string sort_app { get; set; }
        public string listorderdetail_name { get; set; }

        public string listorder_id { get; set; }

        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }

        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }

    }

    public class load_ListD
    {
        public string listorderdetail_run_id { get; set; }
        public string listorderdetail_id { get; set; }
        public string sort_app { get; set; }
        public string listorderdetail_name { get; set; }

        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string frequency_id { get; set; }
        public string type_status { get; set; }
        public string stock_no { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string status_text { get; set; }

        public string listorder_id { get; set; }
        public string listorder_name { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }

        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        
        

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
        public string control_no_ListD { get; set; }
        public string revision_ListD { get; set; }

        public string listorderdetail_run_id_ListD { get; set; }
        public string listorderdetail_id_ListD { get; set; }
        public string sort_app_ListD { get; set; }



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
        public string conditional { get; set; }
    }

    public class Return_Result_listD
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int dr_id { get; set; }
        public string dr_id_2 { get; set; }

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
        public string project_id { get; set; }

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
        public string project_id { get; set; }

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
        public string project_id { get; set; }

    }

    public class DDL_listO
    {
        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string status { get; set; }

    }

    public class Get_LO_checkD
    {
        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }

    }

    public class m_ListO_edit
    {
        public string name_ListO_E { get; set; }
        public string sheet_id_ListO_E { get; set; }
        public string SC_status_ListO_E { get; set; }
        public string shape_id_ListO_E { get; set; }
        public string status_ListO_E { get; set; }
        public string update_by_ListO_E { get; set; }
        public string listorder_run_id_ListO_E { get; set; }
        public string listorder_id_ListO_E { get; set; }
        public string control_no_ListO_E { get; set; }
        public string revision_ListO_E { get; set; }
        public string old_image_name { get; set; }
        public string old_image_type { get; set; }
    }

    public class Get_photos
    {
        public string listorder_upload_id { get; set; }

        public string sheet_id { get; set; }
        public string listorder_id { get; set; }
        public string revision { get; set; }

        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string file_path { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class load_ListO
    {
        public string file_type { get; set; }
        public string file_name { get; set; }
        public string listorder_upload_id { get; set; }
        public string revision { get; set; }
        public string listorder_run_id { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string SC_status { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }


    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int or_id { get; set; }
        public string or_id_2 { get; set; }

        public string revision_id_f { get; set; }
        public string listO_id_f { get; set; }
        public string sheet_id_f { get; set; }

    }

    public class FileDataViewModel
    {
        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string create_by { get; set; }
    }
  
    public class m_ListO_save
    {
        public string name_ListO { get; set; }
        public string sheet_id_ListO { get; set; }
        public string SC_status_ListO { get; set; }
        public string shape_id_ListO { get; set; }
        public string status_ListO { get; set; }
        public string create_by_ListO { get; set; }
        public string control_no_ListO { get; set; }
        public string revision_ListO { get; set; }

    }

    public class ListO_name
    {
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }

    }

    public class Load_SC_SD
    {
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string project_id { get; set; }
        public string remark { get; set; }
        public string status { get; set; }
    }

    public class Load_Detail_SD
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



}