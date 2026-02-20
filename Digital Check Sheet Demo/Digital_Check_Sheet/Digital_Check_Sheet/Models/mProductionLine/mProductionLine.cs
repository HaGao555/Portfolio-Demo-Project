using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mProductionLine
{
    public class mProductionLine
    {
    }

    public class Model_Master_Select_Prodline
    {
        public List<ProjectProdline> Master_Select_Project_Prodline { get; set; }
        public List<CPL_name> CPL_Names { get; set; }
        public List<load_ProductLine> load_ProductLinec { get; set; }
    }

    public class load_ProductLine
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class CPL_name
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class ProjectProdline
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class m_ProductLine_save
    {
        public string pjName { get; set; }
        public string ProductLineName { get; set; }
        public string Status { get; set; }
        public string Create_by { get; set; }

    }

}