using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mMonthlyApproval
{
    public class mMonthlyApproval
    {
    }

    public class Model_Master_CSD
    {
        public List<GET_DDL_PJ_MPP> GET_DDL_PJ_MPPs { get; set; }
        public List<GET_DDL_YEARS> GET_DDL_YEARSs { get; set; }
        public List<GET_DDL_PL_MPP> GET_DDL_PL_MPPs { get; set; }
        public List<GET_DDL_Conno_MPP> GET_DDL_Conno_MPPs { get; set; }
        public List<GET_DATA_TABLE_SHEET> GET_DATA_TABLE_SHEETs { get; set; }
        public List<GET_DDL_Mac_MPP> GET_DDL_Mac_MPPs { get; set; }
    }

    public class GET_DDL_Mac_MPP
    {
        public string machine_id { get; set; }
        public string machine_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }

    }

    public class GET_DATA_TABLE_SHEET
    {
        public string check_date_para { get; set; }
        public string check_date { get; set; }
        public string header_daily_check_id { get; set; }
        public string shift_work { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string revision { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
        public string daily_approval_by { get; set; }
        public string daily_approval_date { get; set; }
        public string remark_approval { get; set; }
        public string remark_rejeck { get; set; }
    }


    public class GET_DDL_Conno_MPP
    {
        public string project_id { get; set; }
        public string prod_line_id { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sheet_name { get; set; }

    }

    public class GET_DDL_PL_MPP
    {
        public string owner_line_id { get; set; }
        public string project_id { get; set; }
        public string Emp_No { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }

    }

    public class GET_DDL_YEARS
    {
        public string years { get; set; } 

    }
    public class GET_DDL_PJ_MPP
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