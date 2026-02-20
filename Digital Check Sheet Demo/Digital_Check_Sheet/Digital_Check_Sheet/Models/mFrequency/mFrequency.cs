using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mFrequency
{
    public class mFrequency
    {
    }

    public class Model_load_master_frequency
    {
        public List<load_Frequency> F_Load { get; set; }
        public List<F_name> F_Names { get; set; }
        public List<ProjectFQ> ProjectFQs { get; set; }

    }

    public class ProjectFQ
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class F_name
    {
        public string project_id { get; set; }
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }

    }

    public class load_Frequency
    {
        public string frequency_id { get; set; }
        public string frequency_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class m_Frequency_S
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }
        public string project_frequency { get; set; }

    }

}