using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Role
{
    public class mMaster_Role
    {
    }

    public class Model_Master_r
    {
        public List<param_r> param_r { get; set; }
        public List<load_r> load_r { get; set; }
        public List<List_r> List_r { get; set; }
    }

    public class List_r
    {
        public string role_id { get; set; }
    }

    public class param_r
    {
        public string p_r_id { get; set; }
        public string p_r_name { get; set; }
        public string p_r_detail { get; set; }
        public string p_r_cd { get; set; }
        public string p_r_co { get; set; }
        public string p_r_cf { get; set; }
        public string p_r_cs { get; set; }
        public string p_r_rp { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

    public class load_r
    {
        public string role_id { get; set; }
        public string role_name { get; set; }
        public string role_detail { get; set; }
        public string control_dashboard { get; set; }
        public string control_otcar { get; set; }
        public string control_master { get; set; }
        public string control_system { get; set; }
        public string control_report { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string edit_no { get; set; }
    }

}