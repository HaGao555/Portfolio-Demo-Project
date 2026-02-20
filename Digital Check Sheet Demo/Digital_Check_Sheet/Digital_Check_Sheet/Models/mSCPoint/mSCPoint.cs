using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mSCPoint
{
    public class mSCPoint
    {
    }

    public class Model_Master_Select_DropDown_SC
    {
        public List<ProjectSC> Master_Select_Project_SC { get; set; }
        public List<load_SC> load_SCs { get; set; }

    }

    public class load_SC
    {
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string remark { get; set; }

    }

    public class ProjectSC
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class m_SC_S
    {
        public string SCPJName { get; set; }
        public string SCTName { get; set; }
        public string SCSName { get; set; }
        public string SCCName { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public string Create_by { get; set; }

    }


}