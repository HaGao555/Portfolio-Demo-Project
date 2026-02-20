using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mEdit_OT_Plan
{
    public class mEdit_OT_Plan
    {
    }

    public class Model_Master_eot
    {
        public List<DDL_Dept> DDL_Dept { get; set; }
        public List<DDL_Sec> DDL_Sec { get; set; }
        public List<DDL_Group> DDL_Group { get; set; }
        public List<DDL_Reason> DDL_Reason { get; set; }
        public List<DDL_Timeperiod> DDL_Timeperiod { get; set; }
        public List<GroupDetail> GroupDetail { get; set; }
        public List<ListEmp> ListEmp { get; set; }
        public List<list_emp> list_emp { get; set; }
        public List<ListEmpCheckDate> ListEmpCheckDate { get; set; }
    }

    public class ListEmpCheckDate
    {
        public string emp_no { get; set; }
        public string request_date { get; set; }
    }

    public class param_eot
    {
        public string p_search { get; set; }
        public string p_date { get; set; }
        public string p_sec { get; set; }
        public string p_dept { get; set; }
        public string p_group { get; set; }
        public string p_reason { get; set; }
        public string p_request_date { get; set; }
        public string p_request_by { get; set; }
        public string p_total_emp { get; set; }
        public string Stype { get; set; }
        public string textDN { get; set; }
        public List<list_emp_ot> list_emp_ot { get; set; }

        public string p_sup { get; set; }
        public string p_manage { get; set; }

        public string ID_FOREDIT { get; set; }

    }

    public class list_emp
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Group_Status_map { get; set; }
        public string Request_Status_map { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string Position_Id { get; set; }

        public string group_id { get; set; }

        public string validate_status { get; set; }
        

    }

    public class list_emp_ot
    {
        public string emp_acknow { get; set; }
        public string emp_no { get; set; }
        public string full_name { get; set; }
        public string time_period_text { get; set; }
        public string time_period { get; set; }
        public string remark { get; set; }
        public string startday { get; set; }
        public string endday { get; set; }
        public string totalhours { get; set; }

        public string original_dept_id { get; set; }
        public string original_sec_id { get; set; }
        //public string Position_Id { get; set; }
        public string personal_status { get; set; }
        public string original_group_id { get; set; }

        public bool UserHave { get; set; }

        public string reason { get; set; }
        public string reason_text { get; set; }

        public string ssv_by { get; set; }
        public string ssv_date { get; set; }
        public string ssv_remark { get; set; }
        public string ssv_send_to { get; set; }
        public string ssv_status { get; set; }

        public string mgr_by { get; set; }
        public string mgr_date { get; set; }
        public string mgr_remark { get; set; }
        public string mgr_send_to { get; set; }
        public string mgr_status { get; set; }
    }

    public class ListEmp
    {
        public string ot_group_id { get; set; }
        public string group_type { get; set; }
        public string emp_no { get; set; }
        public string full_name { get; set; }
        public string seq { get; set; }
        public string original_dept_id { get; set; }
        public string original_sec_id { get; set; }
        public string original_group_id { get; set; }
        public string tot_dept_id { get; set; }
        public string tot_sec_id { get; set; }
        public string tot_group_id { get; set; }
        public string request_date { get; set; }
        public string time_period { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string ot_hrs { get; set; }
        public string ot_status { get; set; }
        public string personal_status { get; set; }
        public string ssv_send_to { get; set; }
        public string ssv_status { get; set; }
        public string ssv_by { get; set; }
        public string ssv_date { get; set; }
        public string ssv_remark { get; set; }
        public string mgr_send_to { get; set; }
        public string mgr_status { get; set; }
        public string mgr_by { get; set; }
        public string mgr_date { get; set; }
        public string mgr_remark { get; set; }
        public string emp_acknow { get; set; }
        public string emp_remark_refuse { get; set; }
        public string reason { get; set; }
        public string remark { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string reason_description { get; set; }
    }


    public class GroupDetail
    {
        public string ot_group_id { get; set; }
        public string seq_plan_group { get; set; }
        public string dept_id { get; set; }
        public string sec_id { get; set; }
        public string group_id { get; set; }
        public string total_emp_group { get; set; }
        public string ssv_total_approve_emp { get; set; }
        public string ssv_total_reject_emp { get; set; }
        public string mgr_total_approve_emp { get; set; }
        public string mgr_total_reject_emp { get; set; }
        public string group_name { get; set; }
        public string group_type { get; set; }
        public string request_by { get; set; }
        public string request_date { get; set; }
        public string request_status { get; set; }
        public string reason { get; set; }
        public string ssv_send_to { get; set; }
        public string mgr_send_to { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
    }


    public class DDL_Dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class DDL_Sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }
    }

    public class DDL_Group
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string section_id { get; set; }
    }

    public class DDL_Reason
    {
        public string reason_id { get; set; }
        public string reason_description { get; set; }
        public string dept_id { get; set; }
        public string section_id { get; set; }
        public string group_id { get; set; }

    }

    public class DDL_Timeperiod
    {
        public string time_id { get; set; }
        public string time_description { get; set; }
        public string day_type { get; set; }
        public string back_word { get; set; }
    }














}