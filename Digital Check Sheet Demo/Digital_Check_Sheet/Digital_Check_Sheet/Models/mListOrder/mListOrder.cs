using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mListOrder
{
    public class mListOrder
    {
    }

    public class Model_Master_Select_DropDown_ListO
    {
        public List<ProjectO> Master_Select_Project_ListO { get; set; }
        public List<ConnoListO> Master_Select_Conno_ListO { get; set; }
        public List<SCListO> Master_Select_SC_ListO { get; set; }
        public List<ListO_name> ListO_Names { get; set; }
        public List<load_ListO> load_listOs { get; set; }
        public List<Get_photos> Get_photoss { get; set; }

    }

    public class Get_photos
    {
        public string listorder_upload_id { get; set; }
        public string listorder_id { get; set; }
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

    public class ListO_name
    {
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }

    }

    public class SCListO
    {
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string project_id { get; set; }
        public string remark { get; set; }
        public string status { get; set; }

    }

    public class ConnoListO
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }

    }



    public class ProjectO
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class m_ListO_save
    {
        public string name_ListO { get; set; }
        public string sheet_id_ListO { get; set; }
        public string SC_status_ListO { get; set; }
        public string shape_id_ListO { get; set; }
        public string status_ListO { get; set; }
        public string create_by_ListO { get; set; }

    }

    public class FileDataViewModel
    {
        public string file_name { get; set; }
        public string file_type { get; set; }
        public string file_size { get; set; }
        public string create_by { get; set; }
    }

    public class ListODataViewModel
    {
        public m_ListO_save model { get; set; }
        public List<FileDataViewModel> FileList { get; set; }
    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int or_id { get; set; }
        public string or_id_2 { get; set; }

    }

}