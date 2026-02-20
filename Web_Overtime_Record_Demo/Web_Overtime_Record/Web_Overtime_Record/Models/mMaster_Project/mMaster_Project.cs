using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Project
{
    public class mMaster_Project
    {
    }

    public class Model_Master_pj
    {
        public List<DDL_DEPARTMENT> DDL_DEPARTMENT { get; set; }
        public List<DDL_SECTION> DDL_SECTION { get; set; }
        public List<DDL_PROJECT> DDL_PROJECT { get; set; }
        public List<LOAD_DATA_PROJECT> LOAD_DATA_PROJECT { get; set; }
    }

    public class DDL_DEPARTMENT
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
        public string status { get; set; }
    }

    public class DDL_SECTION
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
        public string status { get; set; }
        public string Dept_Id { get; set; }
    }

    public class DDL_PROJECT
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string section_id { get; set; }
    }

    public class param_pj
    {
        public string p_project_id { get; set; }
        public string p_project { get; set; }
        public string p_create_by { get; set; }
        public string p_update_by{ get; set; }
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_status { get; set; }
        public string edit_no { get; set; }
    }

    public class LOAD_DATA_PROJECT
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string dept_id { get; set; }
        public string Dept_Full_Name { get; set; }
        public string section_id { get; set; }
        public string Section_Full_Name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }


    }


}