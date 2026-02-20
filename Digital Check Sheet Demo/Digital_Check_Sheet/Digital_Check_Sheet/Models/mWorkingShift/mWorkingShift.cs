using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mWorkingShift
{
    public class mWorkingShift
    {
    }

    public class Model_load_master_WS
    {
        public List<ProjectWS> ProjectWSs { get; set; }
        public List<WS_name> WS_names { get; set; }
        public List<load_WS> load_WSs { get; set; }

    }

    public class load_WS
    {
        public string working_shift_id { get; set; }
        public string working_shift_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string project_name { get; set; }
        public string project_id { get; set; }


    }

    public class WS_name
    {
        public string project_id { get; set; }
        public string working_shift_id { get; set; }
        public string working_shift_name { get; set; }

    }
    public class ProjectWS
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class parameter_WS
    {
        public string project_id { get; set; }
        public string working_shift_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }

    }
    public class parameter_WS_E
    {
        public string working_shift_id { get; set; }
        public string project_id { get; set; }
        public string working_shift_name { get; set; }
        public string status { get; set; }
        public string update_by { get; set; }

    }

}