using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Reason
{
    public class mMaster_Reason
    {
    }

    public class Model_Master_rs
    {
        public List<DDL_DEPARTMENT> DDL_DEPARTMENT { get; set; }
        public List<DDL_SECTION> DDL_SECTION { get; set; }
        public List<DDL_GROUP> DDL_GROUP { get; set; }
        public List<DDL_REASON> DDL_REASON { get; set; }
        public List<LOAD_DATA_RASON> LOAD_DATA_RASON { get; set; }
    }

    public class LOAD_DATA_RASON
    {
        public string reason_id { get; set; }
        public string reason_description { get; set; }
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string dept_id { get; set; }
        public string section_id { get; set; }

        public string dept_name { get; set; }
        public string section_name { get; set; }

    }

    public class DDL_DEPARTMENT
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }

    }

    public class DDL_SECTION
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }

    }

    public class DDL_GROUP
    {
        public string group_id { get; set; }
        public string group_name { get; set; }

    }

    public class DDL_REASON
    {
        public string reason_id { get; set; }
        public string reason_description { get; set; }

    }

    public class param_rs
    {
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_group { get; set; }
        public string p_reason { get; set; }
        public string p_status { get; set; }
        public string p_create_by { get; set; }
        public string edit_no { get; set; }
    }

}