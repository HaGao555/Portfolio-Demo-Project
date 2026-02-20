using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mManage_Operator
{
    public class mManage_Operator
    {
    }

    public class Model_Master_mo
    {
        public List<ddl_sec> ddl_sec { get; set; }
        public List<ddl_pl> ddl_pl { get; set; }
        public List<ddl_g> ddl_g { get; set; }
        public List<load_emp> load_emp { get; set; }
        public List<load_empduty> load_empduty { get; set; }
        public List<ddl_dept> ddl_dept { get; set; }
        public List<ddl_pj> ddl_pj { get; set; }
    }

    public class selectedEmp
    {
        public string Emp_No { get; set; }

    }
    public class removeEmp
    {
        public string Emp_No { get; set; }

    }

    public class load_empduty
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
    }

    public class load_emp
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
    }

    public class param_mo
    {
        public string p_search { get; set; }
        public string p_section { get; set; }
        public string p_project { get; set; }
        public string p_dept { get; set; }
        public string p_line { get; set; }
        public string p_pj { get; set; }
        public string p_emp_no { get; set; }
        public string create_by { get; set; }
        public List<selectedEmp> selectedEmp { get; set; }
        public List<removeEmp> removeEmp { get; set; }
    }

    public class ddl_sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class ddl_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class ddl_pl
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
    }

    public class ddl_pj
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
    }

    public class ddl_g
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
    }




}