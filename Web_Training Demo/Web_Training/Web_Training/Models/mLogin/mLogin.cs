using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Training.Models.mLogin
{
    public class mLogin
    {
    }

    public class TableLogin
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Session_Status { get; set; }
        public string CodeCheck { get; set; }
        public string ExceptionText { get; set; }
        public List<TableLogin> Table { get; set; }
        public List<CK_user_pass> CK_userss { get; set; }
        public List<CK_user_detail> CK_userDT { get; set; }
    }

    public class CK_user_pass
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

    public class CK_user_detail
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

    }

}