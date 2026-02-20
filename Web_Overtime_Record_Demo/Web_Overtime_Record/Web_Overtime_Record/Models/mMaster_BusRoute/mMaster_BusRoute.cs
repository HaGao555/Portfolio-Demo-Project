using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_BusRoute
{
    public class mMaster_BusRoute
    {
    }

    public class Model_Master_br
    {
        public List<ddl_rounte_code> ddl_rounte_code { get; set; }
        public List<load_br> load_br { get; set; }
        public string NewCode { get; set; }
    }

    public class ddl_rounte_code
    {
        public string code { get; set; }
        public string destination { get; set; }
        public string print_priority { get; set; }
        public string route_type { get; set; }
        public string status { get; set; }
    }

    public class param_br
    {
        public string p_code { get; set; }
        public string p_destination { get; set; }
        public string p_print_priority { get; set; }
        public string p_route_type { get; set; }
        public string p_status { get; set; }
        public string p_create_by { get; set; }
        public string edit_no { get; set; }
    }

    public class load_br
    {
        public string code { get; set; }
        public string destination { get; set; }
        public string print_priority { get; set; }
        public string route_type { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string route_type_text { get; set; }
    }

}