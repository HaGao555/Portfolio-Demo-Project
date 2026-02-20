using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.DTOs
{
    public class Budget_Request_Request
    {
        public string[] Cover { get; set; }
        public string Cycle { get; set; }
        public string Description { get; set; }
        public string Detail { get; set; }
        public string Part_No { get; set; }
        public string Status { get; set; }
        public string Vendor_Code { get; set; }
        public string Vendor_Name { get; set; }
        public List<CoverLOP> CoverLOP { get; set; }
        public string Spec_no { get; set; }

    }


    public class UpdateBudgetModel
    {
        public string FileID { get; set; }
        public string[] Vendor { get; set; }
        public string Status { get; set; }
        public string Status_New_Cover_Date { get; set; }
        public string New_Cover_Date { get; set; }
        public string Status_New_LOP { get; set; }
        public string New_LOP { get; set; }
        public string FixedBy { get; set; }
        public string cover_month_change { get; set; }
        public string status_text { get; set; }

    }

    public class UpdateDataByIDModel
    {
        public string type { get; set; }
        public string value { get; set; }
        public string SubID { get; set; }
        public string FixedBy { get; set; }
    }

    public class ListVendorSelectedModel
    {
        public string Vendor_Name { get; set; }
        public string Vendor_Code { get; set; }
    }

}
