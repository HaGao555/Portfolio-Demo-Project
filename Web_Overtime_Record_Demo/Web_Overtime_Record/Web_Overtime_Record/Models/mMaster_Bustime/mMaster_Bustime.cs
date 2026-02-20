using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Bustime
{
    public class mMaster_Bustime
    {
    }

    public class Model_Master_bt
    {
        public List<DDLButTime> DDLButTime { get; set; }
        public List<load_bt> load_bt { get; set; }

    }

    public class load_bt
    {
        public string bus_time_id { get; set; }
        public string bus_time_description { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
    }

    public class DDLButTime
    {
        public string bus_time_id { get; set; }
        public string bus_time_description { get; set; }

    }

    public class param_bt
    {
        public string p_bus_time_description { get; set; }
        public string p_status { get; set; }
        public string p_create_by { get; set; }
        public string edit_no { get; set; }
    }



}