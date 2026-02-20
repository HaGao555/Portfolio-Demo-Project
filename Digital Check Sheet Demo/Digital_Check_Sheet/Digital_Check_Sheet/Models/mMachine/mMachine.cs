using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mMachine
{
    public class mMachine
    {
    }

    public class Model_Master_Select_Mac
    {
        public List<ProjectMac> Master_Select_Project_Mac { get; set; }
        public List<CMAC_name> CMAC_names { get; set; }
        public List<CMAC_Serial> CMAC_Serials { get; set; }
        public List<load_Mac> load_Macc { get; set; }
        public List<DDLEquip_Mac> DDLEquip_Macs { get; set; }
        public List<DDLProdLine_Mac> DDLProdLine_Macs { get; set; }
        public List<load_EquipmentMC> load_EquipmentMCs { get; set; }
        public List<LoadMac> LoadMacs { get; set; }
    }

    public class LoadMac
    {
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string status_text { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
    }

    public class load_EquipmentMC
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

    }

    public class CMAC_Serial
    {
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }

    }

    public class CMAC_name
    {
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }

    }

    public class DDLEquip_Mac
    {
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }
        public string prod_line_id { get; set; }

    }

    public class DDLProdLine_Mac
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }

    }



    public class load_Mac
    {
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

 
    public class m_Mac_save
    {
        public string pjName { get; set; }
        public string eqName { get; set; }
        public string MacName { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }

    }

    
    public class ProjectMac
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class MacDataSave
    {
        public m_Mac_eqs model { get; set; }
        public List<MacL_List> MacL_Lists { get; set; }

    }
    public class MacL_List
    {
        public string machine_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }
        public string status { get; set; }
    }

    public class m_Mac_eqs
    {
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string Create_by { get; set; }

    }
    public class Return_Result_macs
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int mac_id { get; set; }
        public string mac_id_2 { get; set; }

    }

    public class MacDataSaveEdit
    {
        public m_Mac_SE model { get; set; }

    }

    public class m_Mac_SE
    {
        public string machine_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }
        public string status { get; set; }
        public string update_by { get; set; }
        public string machine_id { get; set; }
        public string prod_line_id { get; set; }
    }

}