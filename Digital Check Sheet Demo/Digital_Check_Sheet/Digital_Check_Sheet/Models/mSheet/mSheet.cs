using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mSheet
{
    public class mSheet
    {
    }

    public class Model_Master_Select_Sheet
    {
        public List<ProjectSheet> Master_Select_Project_Sheet { get; set; }
        public List<EquipmentSheet> Master_Select_Equipment_Sheet { get; set; }
        public List<Sheet_name> Sheet_names { get; set; }
        public List<load_Sheet> load_Sheets { get; set; }
        public List<prodlineDDL> prodlineDDLs { get; set; }
        public List<para_prod_line> para_prod_lines { get; set; }
    }

    public class para_prod_line
    {

        public string prod_line_id { get; set; }

    }

    public class prodlineDDL
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }

    }
    public class load_Sheet
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class Sheet_name
    {
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }


    }

    public class ProjectSheet
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }
    public class EquipmentSheet
    {
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }


    }

    public class Return_Result_mac
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int pl_id { get; set; }
        public string pl_id_2 { get; set; }

    }
    public class ConnoDataViewModel
    {
        public m_Sheet_save model { get; set; }
        public List<prodL_List> prodL_Lists { get; set; }

    }

    public class prodL_List
    {
        public string prod_line_id { get; set; }

    }
    public class m_Sheet_save
    {
        public string sheetname_Sheet { get; set; }
        public string conno_Sheet { get; set; }
        public string project_Sheet { get; set; }
        public string equipment_Sheet { get; set; }
        public string status_Sheet { get; set; }
        public string create_by_Sheet { get; set; }
 

    }

}