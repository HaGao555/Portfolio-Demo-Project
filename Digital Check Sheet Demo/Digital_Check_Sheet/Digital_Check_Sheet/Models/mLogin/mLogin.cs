using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.Login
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
        public string point { get; set; }

        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Position_Name { get; set; }
        public string Section_Full_Name { get; set; }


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

    public class Model_crg_User
    {
        public List<CRG_User> CRG_Users { get; set; }

    }
    public class CRG_User
    {
        public string Emp_No { get; set; }

    }

    public class Model_rp_email
    {
        public List<C_Email_rp> Email_rps { get; set; }

    }
    public class C_Email_rp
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