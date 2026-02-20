using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mRegister
{
    public class mRegister
    {
    }

    public class Model_rg_User
    {
        public List<Cs_User> User_Cs { get; set; }
        public List<Cs_User_ct> User_Cs_ct { get; set; }
        public List<personal_data> personal_datas { get; set; }

    }

    public class personal_data
    {
        public string Emp_No { get; set; }
        public string Prefix { get; set; }
        public string Emp_Sur_Name { get; set; }
        public string Emp_Last_Name { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string staEmp_Last_Name_THtus { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
        public string Emp_Email { get; set; }
        public string Level_Id { get; set; }
        public string Level_Name { get; set; }

    }
    public class Cs_User_ct
    {
        public string Emp_No { get; set; }

    }

    public class Cs_User
    {
        public string Emp_No { get; set; }
        public string Password { get; set; }

    }

    public class rg_User
    {
        public string rg_emp_no { get; set; }
        public string rg_password { get; set; }
        public string rg_create_by { get; set; }
        public string encode_sPassLogin { get; set; }

    }


}