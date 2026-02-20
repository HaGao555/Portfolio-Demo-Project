using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mEquipment
{
    public class mEquipment
    {
    }

    public class Model_Master_Select_DropDown_EQ
    {
        public List<ProjectEQ> Master_Select_Project_EQ { get; set; }
        public List<load_Equipment> load_Equipments { get; set; }
        public List<LoadProdLine> LoadProdLines { get; set; }
        public List<CEName> CENames { get; set; }
        public List<CENameCC> CENameCCs { get; set; }
        public List<CEQ_name> CEQ_names { get; set; }
        public List<EquipmentProdLine> Master_Select_Equipment_ProdL { get; set; }

    }

    public class CEQ_name
    {
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string project_id { get; set; }

    }

    public class LoadProdLine
    {
        public string equip_on_productline_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string status_text { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }

    }
    public class CENameCC
    {
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }

    }

    public class CEName
    {
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }

    }
    public class EquipmentProdLine
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }

    }

    public class load_Equipment
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string sheet_id { get; set; }
        public string sheet_name { get; set; }


    }

    public class ProjectEQ
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }


    public class MacDataViewModel
    {
        public m_Equipment_eqs model { get; set; }
        public List<prodL_List> prodL_Lists { get; set; }

    }

    public class prodL_List
    {
        public string prod_line_id { get; set; }

    }

    public class m_Equipment_eqs
    {
        public string pjName { get; set; }
        public string eqName { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }

    }

    public class Return_Result_mac
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int pl_id { get; set; }
        public string pl_id_2 { get; set; }

    }


}