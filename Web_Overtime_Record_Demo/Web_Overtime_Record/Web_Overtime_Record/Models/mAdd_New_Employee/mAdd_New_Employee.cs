using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mAdd_New_Employee
{
    public class mAdd_New_Employee
    {
    }

    public class Model_addemp
    {
        public List<ddl_ep_dept> ddl_ep_dept { get; set; }
        public List<ddl_ep_sec> ddl_ep_sec { get; set; }
        public List<ddl_ep_post> ddl_ep_post { get; set; }
        public List<load_user_57> load_user_57 { get; set; }
        public List<load_user_4> load_user_4 { get; set; }
    }

    public class load_user_4
    {
        public string User_Name { get; set; }
        public string Password { get; set; }
        public string Employee_No { get; set; }
        public string User_Name_Eng { get; set; }
        public string User_Name_Thai { get; set; }
        public string User_Name_Short { get; set; }
        public string User_Position { get; set; }
        public string Department { get; set; }
        public string LastLogin_DateTime { get; set; }
        public string LastIPAddress { get; set; }
        public string Create_Date { get; set; }
        public string PwdChange_DateTime { get; set; }
        public string Pwd_Period { get; set; }
        public string Lock_Status { get; set; }
        public string PwdMistake_Count { get; set; }
        public string LastPwdMistake_DateTime { get; set; }
        public string UnLock_Period { get; set; }
        public string Email { get; set; }
        public string Priority { get; set; }

    }

    public class load_user_57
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

    }

    public class param_addNew
    {
        public string p_emp_no { get; set; }
        public string p_lock_user { get; set; }
        public string p_prefix_th { get; set; }
        public string p_name_th { get; set; }
        public string p_lastname_th { get; set; }
        public string p_prefix_en { get; set; }
        public string p_name_en { get; set; }
        public string p_lastname_en { get; set; }
        public string p_short_name { get; set; }
        public string p_email { get; set; }
        public string p_password { get; set; }
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_post { get; set; }
        public string p_unlock_period { get; set; }
        public string p_change_period { get; set; }
        public string p_cerate_by { get; set; }
        public HttpPostedFileBase p_file_upload { get; set; }
        public string p_status { get; set; }
        public string p_ID { get; set; }
        public string p_act { get; set; }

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
    }

    public class ddl_ep_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

}