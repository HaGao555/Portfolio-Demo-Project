using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mRole_Management
{
    public class mRole_Management
    {
    }

    public class Model_Master_rm
    {
        public List<ddl_r> ddl_r { get; set; }
        public List<ddl_dm> ddl_dm { get; set; }
        public List<load_rme> load_rme { get; set; }
        public List<load_rmr> load_rmr { get; set; }
        public List<load_ur> load_ur { get; set; }
    }

    public class load_ur
    {
        public string emp_no { get; set; }
        public string role_id { get; set; }
    }

    public class load_rmr
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
    }

    public class load_rme
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
    }

    public class param_rme
    {
        public string p_search { get; set; }
        public string p_department { get; set; }
        public string p_role { get; set; }
        public string p_emp_no { get; set; }
        public string create_by { get; set; }
    }

    public class ddl_r
    {
        public string role_id { get; set; }
        public string role_name { get; set; }
    }

    public class ddl_dm
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }


}