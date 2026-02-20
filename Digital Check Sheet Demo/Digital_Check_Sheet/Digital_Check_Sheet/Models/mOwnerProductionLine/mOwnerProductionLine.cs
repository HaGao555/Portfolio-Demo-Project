using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mOwnerProductionLine
{
    public class mOwnerProductionLine
    {
    }


    public class Model_DATA_OPL
    {
        public List<DDL_PJ_OPL> DDL_PJ_OPLs { get; set; }
        public List<DDL_PL_OPL> DDL_PL_OPLs { get; set; }
        public List<DDL_LD_OPL> DDL_LD_OPLs { get; set; }
        public List<PL_List> prodL_Lists { get; set; }
        public List<GET_DATA_OWNER> GET_DATA_OWNERs { get; set; }
        public List<Set_data_Owner> Set_data_Owners { get; set; }
        public List<Set_Data_Edit_Owner> Set_Data_Edit_Owners { get; set; }
    }
    public class Set_Data_Edit_Owner
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }
        public string Emp_No { get; set; }
        public string project_name { get; set; }
        public string fullname { get; set; }
    }

    public class Set_data_Owner
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }
        public string Emp_No { get; set; }
        public string project_name { get; set; }
    }

    public class GET_DATA_OWNER
    {
        public string owner_line_id { get; set; }
        public string project_id { get; set; }
        public string Emp_No { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_name { get; set; }
        public string fullname { get; set; }
    }

    public class DDL_LD_OPL
    {
        public string Emp_No { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
        public string Emp_Email { get; set; }
        public string point { get; set; }
        public string Position_Id { get; set; }
        public string Position_Name { get; set; }
        public string project_id { get; set; }

    }

    public class DDL_PL_OPL
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }

    }

    public class DDL_PJ_OPL
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class PL_List
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string Emp_No { get; set; }
        public string create_by { get; set; }

    }

    public class Return_Result_PL
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }


    }



}