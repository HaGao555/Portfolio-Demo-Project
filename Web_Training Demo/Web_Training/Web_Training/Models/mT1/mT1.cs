using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Training.Models.mT1
{
    public class mT1
    {
    }

    public class Model_List_T1
    {
        public List<Load_User_Status_List> Load_User_Status_List { get; set; }


    }

    public class Return_Result
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int mac_id { get; set; }
        public string mac_id_2 { get; set; }

    }

    public class Load_User_Status_List
    {
        public string Emp_No { get; set; }
        public string Emp_Name { get; set; }
        public string Emp_Position { get; set; }
        public string Emp_Department { get; set; }
        public string Q1 { get; set; }
        public string Q2 { get; set; }
        public string Q3 { get; set; }
        public string Q4 { get; set; }
        public string Q5 { get; set; }
        public string Score { get; set; }
        public string Emp_Test_Status { get; set; }
        public string Emp_Test_Status_Q { get; set; }
        public string Create_Date { get; set; }
        public string Update_Date { get; set; }
        public string Year_Training { get; set; }

    }

}