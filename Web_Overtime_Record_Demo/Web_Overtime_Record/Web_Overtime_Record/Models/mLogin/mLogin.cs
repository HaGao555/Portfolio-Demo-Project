using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mLogin
{
    public class mLogin
    {
    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int mac_id { get; set; }
        public string mac_id_2 { get; set; }

    }

    public class TableLogin
    {
        public List<TableLogin> Table { get; set; }
        public List<CK_user_4> CK_user_4 { get; set; }
        public List<CK_user_57> CK_user_57 { get; set; }
        public List<get_student> get_student { get; set; }
    }

    public class CK_user_4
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

        public string PositionID { get; set; }
        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string group_id { get; set; }

        public string role_id { get; set; }
        public string role_name { get; set; }
        public string project_id { get; set; }
    }

    public class CK_user_57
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

        public string PositionID { get; set; }

    }

    public class get_student
    {
        public string emp_no { get; set; }
        public string emp_password { get; set; }
        public string prefix_th { get; set; }
        public string emp_name_th { get; set; }
        public string emp_surname_th { get; set; }
        public string prefix_en { get; set; }
        public string emp_name_en { get; set; }
        public string emp_surname_en { get; set; }
        public string emp_name_short { get; set; }
        public string emp_position { get; set; }
        public string emp_section { get; set; }
        public string emp_department { get; set; }
        public string emp_email { get; set; }
        public string status { get; set; }
        public string roles { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string department_short_name { get; set; }
        public string position_name { get; set; }
        public string section_short_name { get; set; }

    }

}