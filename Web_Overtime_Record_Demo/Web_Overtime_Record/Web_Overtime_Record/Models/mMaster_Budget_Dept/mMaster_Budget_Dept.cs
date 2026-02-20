using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Budget_Dept
{
    public class mMaster_Budget_Dept
    {
    }

    public class Model_Master_bg
    {
        public List<ddl_dept> ddl_dept { get; set; }
        public List<ddl_getdept> ddl_getdept { get; set; }
        public List<load_bg> load_bg { get; set; }
    }

    public class ddl_getdept
    {
        public string department_id { get; set; }
        public string status { get; set; }
        public string department_name { get; set; }
    }

    public class ddl_dept
    {
        public string department_id { get; set; }
        public string status { get; set; }
        public string department_name { get; set; }
    }

    public class load_bg
    {
        public string budget_id { get; set; }
        public string budget { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string department_id { get; set; }
        public string Dept_Full_Name { get; set; }
        public string type { get; set; }
        public string type_text { get; set; }
    }

    public class param_bg
    {
        public string p_dept { get; set; }
        public string p_status { get; set; }
        public string p_create_by { get; set; }
        public string p_budget { get; set; }
        public string edit_no { get; set; }
        public string p_type { get; set; }
    }


}