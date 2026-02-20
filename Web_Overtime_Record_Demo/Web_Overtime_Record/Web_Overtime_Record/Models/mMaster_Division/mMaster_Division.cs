using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Division
{
    public class mMaster_Division
    {
    }

    public class Model_Master_dv
    {
        public List<load_dv> load_dv { get; set; }
        public List<List_dv> List_dv { get; set; }
        public List<List_ID_Use> List_ID_Use { get; set; }
    }

    public class List_ID_Use
    {
        public string Division_Id { get; set; }
    }

    public class List_dv
    {
        public string Division_Id { get; set; }
        public string Division_Code { get; set; }
        public string Division_Name { get; set; }
    }
    public class load_dv
    {
        public string Division_Id { get; set; }
        public string Division_Code { get; set; }
        public string Division_Name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class param_dv
    {
        public string p_dv_id { get; set; }
        public string p_dv_code { get; set; }
        public string p_dv_name { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

}