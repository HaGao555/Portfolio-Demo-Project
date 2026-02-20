using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mShift
{
    public class mShift
    {
    }

    public class Model_load_master_shift
    {
        public List<load_Shift> load_Shift { get; set; }
        public List<S_name> S_Names { get; set; }
        public List<ProjectTC> ProjectTCs { get; set; }

    }

    public class ProjectTC
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class S_name
    {
        public string project_id { get; set; }
        public string shift_id { get; set; }
        public string shift_name { get; set; }

    }

    public class load_Shift
    {
        public string shift_id { get; set; }
        public string shift_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string condition_stock { get; set; }
        public string condition_stock_text { get; set; }

        public string project_name { get; set; }
        public string project_id { get; set; }


    }



    public class m_Shift_ps
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }
        public string condition_stock { get; set; }
        public string project_id { get; set; }

    }


}