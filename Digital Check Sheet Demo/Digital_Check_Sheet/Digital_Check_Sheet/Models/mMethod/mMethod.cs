using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mMethod
{
    public class mMethod
    {
    }

    public class Model_load_master_method
    {
        public List<load_Method> load_methodd { get; set; }
        public List<CMT_name> CMT_names { get; set; }
        public List<ProjectMT> ProjectMTs { get; set; }

    }

    public class ProjectMT
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class CMT_name
    {
        public string method_id { get; set; }
        public string method_name { get; set; }
        public string project_id { get; set; }

    }

    public class load_Method
    {
        public string method_id { get; set; }
        public string method_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class m_Method_save
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }
        public string project_mt { get; set; }

    }


}