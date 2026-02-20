using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Time
{
    public class mMaster_Time
    {
    }

    public class Model_Master_t
    {
        public List<load_t> load_t { get; set; }
        public List<List_t> List_t { get; set; }
    }

    public class List_t
    {
        public string time_id { get; set; }
        public string time_description { get; set; }
        public string day_type { get; set; }
    }

    public class load_t
    {
        public string time_id { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string time_description { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string day_type { get; set; }
        public string day_type_text { get; set; }
        public string retrospect { get; set; }
        public string retrospect_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class param_t
    {
        public string p_id { get; set; }
        public string p_et { get; set; }
        public string p_st { get; set; }
        public string p_td { get; set; }
        public string p_dt { get; set; }
        public string p_retrospect { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

}