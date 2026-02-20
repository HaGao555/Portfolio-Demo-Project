using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mOPmanagement
{
    public class mOPmanagement
    {
    }

    public class Model_Master_Select_UP
    {
        public List<DDL_PJ_UP> DDL_PJ_UPs { get; set; }
        public List<DDL_PS_UP> DDL_PS_UPs { get; set; }
        public List<load_free_emp> load_free_emps { get; set; }
        public List<select_emp> select_emps { get; set; }
        public List<load_emp_on_PJ> load_emp_on_PJs { get; set; }
    }

    public class select_emp
    {
        public string user_project_permission_id { get; set; }
        public string emp_no { get; set; }
        public string project_id { get; set; }

    }

    public class load_emp_on_PJ
    {
        public string Emp_No { get; set; }
        public string Password { get; set; }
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
        public string Point { get; set; }
        public string Create_By { get; set; }
        public string Create_Date { get; set; }
        public string Update_By { get; set; }
        public string Update_Date { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Position_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class load_free_emp
    {
        public string Emp_No { get; set; }
        public string Password { get; set; }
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
        public string Point { get; set; }
        public string Create_By { get; set; }
        public string Create_Date { get; set; }
        public string Update_By { get; set; }
        public string Update_Date { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Position_Name { get; set; }
        public string Section_Full_Name { get; set; }

    }


    public class DDL_PJ_UP
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class DDL_PS_UP
    {
        public string Position_Id { get; set; }
        public string Position_Name { get; set; }
        public string Level_Id { get; set; }

    }

    public class add_emp_on_pj
    {
        public string emp_no { get; set; }
        public string project_id { get; set; }
        public string create_by { get; set; }

    }



}