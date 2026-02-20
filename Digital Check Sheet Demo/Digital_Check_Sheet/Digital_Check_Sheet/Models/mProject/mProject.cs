using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mProject
{
    public class mProject
    {
    }

    public class Model_load_master_project
    {
        public List<load_Project> load_Project { get; set; }
        public List<CP_name> CP_Names { get; set; }
        public List<CPD_name> CPD_Names { get; set; }

    }

    

    public class CPD_name
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }

    }


    public class CP_name
    {
        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class load_Project
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class m_Project_ps
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }

    }


}