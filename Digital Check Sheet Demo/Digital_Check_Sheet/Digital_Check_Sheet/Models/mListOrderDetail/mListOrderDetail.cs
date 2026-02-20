using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mListOrderDetail
{
    public class mListOrderDetail
    {
    }

    public class DDL_ListD
    {
        public List<DDLProjectLD> DDLProjectLDs { get; set; }
        public List<DDLConnoListD> DDLConnoListDs { get; set; }
        public List<DDL_ListOListD> DDL_ListOListDs { get; set; }
        public List<load_ListDSH> load_ListDSHs { get; set; }
        public List<DDL_ListDListD> DDL_ListDListDs { get; set; }
    }


    public class DDL_ListDListD
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string listorder_id { get; set; }
        public string status { get; set; }

    }

    public class load_ListDSH
    {
        public string listorderdetail_id { get; set; }
        public string listorderdetail_name { get; set; }
        public string frequency_id { get; set; }
        public string type_input { get; set; }
        public string min_value { get; set; }
        public string max_value { get; set; }
        public string SC_status { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string shape_id { get; set; }
        public string shape { get; set; }
        public string texts { get; set; }
        public string color { get; set; }
        public string remark { get; set; }
        public string stock_no { get; set; }
        public string type_status { get; set; }

    }

    public class DDL_ListOListD
    {
        public string listorder_id { get; set; }
        public string listorder_name { get; set; }
        public string sheet_id { get; set; }
        public string SC_status { get; set; }
        public string shape_id { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }

    }

    public class DDLProjectLD
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

    public class DDLConnoListD
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status { get; set; }

    }

}