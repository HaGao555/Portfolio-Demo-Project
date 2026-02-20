using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Position
{
    public class mMaster_Position
    {
    }

    public class Model_Master_pt
    {
        public List<list_lls> list_lls { get; set; }
        public List<list_llpt> list_llpt { get; set; }
        public List<list_ll> list_ll { get; set; }
        public List<load_pt> load_pt { get; set; }
    }

    public class load_pt
    {
        public string Position_Id { get; set; }
        public string Position_Name { get; set; }
        public string Level_Id { get; set; }
        public string Level_Name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string status_text { get; set; }
    }

    public class list_lls
    {
        public string Level_Id { get; set; }
        public string Level_Name { get; set; }
    }
    public class list_llpt
    {
        public string Position_Id { get; set; }
    }
    public class list_ll
    {
        public string Level_Id { get; set; }
        public string Level_Name { get; set; }
    }

    public class param_pt
    {
        public string p_pt_llid { get; set; }
        public string p_pt_id { get; set; }
        public string p_pt_name { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

}