using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mEmployee
{
    public class mEmployee
    {
    }

    public class Model_Master_ep
    {
        public List<load_ep> load_ep { get; set; }
        public List<ddl_ep_empno> ddl_ep_empno { get; set; }
        public List<ddl_ep_dept> ddl_ep_dept { get; set; }
        public List<ddl_ep_sec> ddl_ep_sec { get; set; }
        public List<ddl_ep_post> ddl_ep_post { get; set; }
    }

    public class ddl_ep_post
    {
        public string Position_Id { get; set; }
        public string Position_Name { get; set; }
    }

    public class ddl_ep_sec
    {
        public string Section_Id { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class ddl_ep_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class ddl_ep_empno
    {
        public string Emp_No { get; set; }
    }

    public class load_ep
    {
        public string Emp_No { get; set; }
        public string Prefix { get; set; }
        public string Emp_Sur_Name { get; set; }
        public string Emp_Last_Name { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
        public string Emp_Email { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string full_name_eng { get; set; }
        public string full_name_th { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string Position_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }

    }

    public class param_ep
    {
        public string p_ep_empno { get; set; }
        public string p_ep_name { get; set; }
        public string p_status { get; set; }
        public string p_ep_dept { get; set; }
        public string p_ep_sec { get; set; }
        public string p_ep_post { get; set; }
    }





}