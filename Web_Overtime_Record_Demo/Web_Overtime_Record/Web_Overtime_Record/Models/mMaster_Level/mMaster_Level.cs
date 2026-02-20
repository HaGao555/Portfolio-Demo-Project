using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Level
{
    public class mMaster_Level
    {
    }

    public class Model_Master_ll
    {
        public List<load_ll> load_ll { get; set; }
        public List<List_ll> List_ll { get; set; }
    }

    public class List_ll
    {
        public string Level_Name { get; set; }
        public string Level_Id { get; set; }
        public string status { get; set; }
    }

    public class load_ll
    {
        public string Level_Id { get; set; }
        public string Level_Name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string status_text { get; set; }
    }


    public class param_ll
    {
        public string p_ll_id { get; set; }
        public string p_ll_name { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }





}