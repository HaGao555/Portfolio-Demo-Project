using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Digital_Check_Sheet.Database;
using Digital_Check_Sheet.Models.Login;
using System.Data.OleDb;
using System.Web.Mail;

namespace Digital_Check_Sheet.Models.mGetForm
{
    public class mGetForm
    {
    }


    public class dataUser
    {
        public List<UserPassType> CK_userss { get; set; }
        public List<UserDetailType> CK_userDT { get; set; }
        

    }

    public class Conno_DDL_GF
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }

    }

    public class REVI_DDL_GF
    {
        public string sheet_id { get; set; }
        public string revision { get; set; }

    }

    public class DDL_GF
    {
        public List<GETDDLPJ> GETDDLPJs { get; set; }
        public List<load_SHEET_GF> load_SHEET_GFs { get; set; }
        public List<Conno_DDL_GF> Conno_DDL_GFs { get; set; }
        public List<REVI_DDL_GF> REVI_DDL_GFs { get; set; }
    }

    public class load_SHEET_GF
    {
        public string header_check_sheet_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }
        public string status { get; set; }

    }

    public class GETDDLPJ
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class UserPassType
    {
        public string Emp_No { get; set; }
        public string Password { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class UserDetailType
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