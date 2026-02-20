using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mOT_Plan
{
    public class mOT_Plan
    {
    }

    public class Model_Master_ot
    {
        public List<ddl_sec> ddl_sec { get; set; }
        public List<ddl_Ssec> ddl_Ssec { get; set; }
        public List<ddl_Sg> ddl_Sg { get; set; }
        public List<ddl_g> ddl_g { get; set; }
        public List<ddl_pj> ddl_pj { get; set; }
        public List<ddl_Spj> ddl_Spj { get; set; }
        public List<list_emp> list_emp { get; set; }
        public List<ddl_dept> ddl_dept { get; set; }
        public List<list_emp_group> list_emp_group { get; set; }
        public List<list_et> list_et { get; set; }
        public List<list_emp_full> list_emp_full { get; set; }
        public List<list_reason> list_reason { get; set; }
        public List<List_t> List_t { get; set; }
        public List<List_CalOT> List_CalOT { get; set; }
        public List<ddl_draft> ddl_draft { get; set; }
        public List<list_draftGroup> list_draftGroup { get; set; }
        public List<list_draftEmp> list_draftEmp { get; set; }
        public List<DDL_REASON> DDL_REASON { get; set; }
        public List<list_supandmage> list_sup { get; set; }
        public List<list_supandmage> list_mage { get; set; }
        public List<TransectionGroup> TransectionGroup { get; set; }
        public List<TransectionEmployee> TransectionEmployee { get; set; }
    }

    public class personalData
    {
        public string emp_no { get; set; }
        public string full_name { get; set; }
        public string position { get; set; }
        public string email { get; set; }
        public string Position_Id { get; set; }
    }

    public class SomeDataInCase
    {
        public string emp_no { get; set; }
        public string full_name { get; set; }
        public string position { get; set; }
        public string email { get; set; }
        public string remark { get; set; }

    }

    public class list_checkstatus
    {
        public string ot_group_id { get; set; }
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

    }

    public class list_supandmage
    {
        public string Emp_No { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
        public string Emp_Email { get; set; }
        public string Position_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Full_Name { get; set; }

    }
    public class DDL_REASON
    {
        public string reason_id { get; set; }
        public string reason_description { get; set; }

    }

    public class list_draftGroup
    {
        public string ot_group_id { get; set; }
        public string dept_id { get; set; }
        public string sec_id { get; set; }
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string group_type { get; set; }
        public string reason { get; set; }
        public string request_date { get; set; }
    }

    public class list_draftEmp
    {
        public string emp_no { get; set; }
        public string fullname { get; set; }
        public string time_period_text { get; set; }
        public string time_period { get; set; }
        public string remark { get; set; }
        public string startday { get; set; }
        public string endday { get; set; }
        public string totalhours { get; set; }
        public string ot_hrs { get; set; }

        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string Position_Id { get; set; }
        public string group_id { get; set; }

        public string reason { get; set; }
        public string reason_description { get; set; }
    }

    public class ddl_draft
    {
        public string ot_group_id { get; set; }
        public string group_name { get; set; }
        public string group_type { get; set; }
        public string create_by { get; set; }
    }

    public class List_CalOT
    {
        public string emp_no { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }
    }

    public class List_t
    {
        public string time_id { get; set; }
        public string time_description { get; set; }
        public string day_type { get; set; }
        public string retrospect { get; set; }
    }

    public class list_emp_full
    {
        public string total_OT_days { get; set; }
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Group_Status_map { get; set; }
        public string Request_Status_map { get; set; }
        public string varidate_status { get; set; }
        public string reason { get; set; }
        public string time_period { get; set; }
        public string time_period_text { get; set; }
        public string remark { get; set; }
        public string startday { get; set; }
        public string endday { get; set; }
        public string totalhours { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string Position_Id { get; set; }
        public string group_id { get; set; }
    }

    public class list_et
    {
        public string emp_no { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
    }

    public class list_emp_group
    {
        public string emp_no { get; set; }
        public string section_id { get; set; }
        public string group_id { get; set; }
        public string project_id { get; set; }
    }

    public class list_emp_project
    {
        public string emp_no { get; set; }
        public string section_id { get; set; }
        public string project_id { get; set; }
    }

    public class list_reason
    {
        public string reason { get; set; }
    }

    public class param_ot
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
        public string p_backward_status { get; set; }
        public string p_project { get; set; }

    }

    public class list_emp_ot
    {
        public string emp_no { get; set; }
        public string fullname { get; set; }
        public string time_period_text { get; set; }
        public string time_period { get; set; }
        public string remark { get; set; }
        public string startday { get; set; }
        public string endday { get; set; }
        public string totalhours { get; set; }

        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string Position_Id { get; set; }

        public string group_id { get; set; }

        public bool UserHave { get; set; }

        public string reason { get; set; }
        public string reason_text { get; set; }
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
        public string total_OT_days { get; set; }

    }

    public class ddl_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class ddl_Ssec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class ddl_sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class ddl_g
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
    }

    public class ddl_pj
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
    }

    public class ddl_Sg
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
    }

    public class ddl_Spj
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
    }

    public class MailResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class TransectionGroup
    {
        public string ot_group_id { get; set; }
        public string seq_plan_group { get; set; }
        public string dept_id { get; set; }
        public string sec_id { get; set; }
        public string group_id { get; set; }
        public string total_emp_group { get; set; }
        public string group_name { get; set; }
        public string request_by { get; set; }
        public string request_date { get; set; }
        public string request_status { get; set; }
        public string reason { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

        public string ssv_send_to { get; set; }
        public string ssv_mail { get; set; }
        public string mgr_send_to { get; set; }
        public string mgr_mail { get; set; }

        public string reason_description { get; set; }
        public string backward_status { get; set; }

        public string request_date_formatted { get; set; }

    }

    public class TransectionEmployee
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
        public string food_status { get; set; }
        public string bus_status { get; set; }
        public string bus_route { get; set; }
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
        public string reason { get; set; }
        public string remark { get; set; }
        public string create_by { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string reason_description { get; set; }
    }

}