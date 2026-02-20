using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mPageReport
{
    public class mPageReport
    {
    }

    public class Model_Master_PR
    {
        public List<PR_GET_DDL_PJ_MPP> PR_GET_DDL_PJ_MPPs { get; set; }
        public List<PR_GET_DDL_Conno_MPP> PR_GET_DDL_Conno_MPPs { get; set; }
        public List<PR_GET_DATA_TABLE_SHEET> PR_GET_DATA_TABLE_SHEETs { get; set; }
        public List<PR_GET_DDL_Rev_MPP> PR_GET_DDL_Rev_MPPs { get; set; }
    }

    public class PR_GET_DDL_Rev_MPP
    {
        public string revision { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }

    }

    public class PR_GET_DATA_TABLE_SHEET
    {
        public string header_check_sheet_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string effective_date_val { get; set; }

    }

    public class PR_GET_DDL_Conno_MPP
    {
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }

    }

    public class PR_GET_DDL_PJ_MPP
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }



}