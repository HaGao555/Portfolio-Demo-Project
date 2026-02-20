using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mList_OT_Plan
{
    public class mList_OT_Plan
    {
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
    public class Model_Master_lot
    {
        public List<list_emp_full> list_emp_full { get; set; }
        public List<list_group> list_group { get; set; }
        public List<list_dept> list_dept { get; set; }
        public List<list_sec> list_sec { get; set; }
        public List<ddl_group> ddl_group { get; set; }
        public List<ddl_sec> ddl_sec { get; set; }
        public List<ddl_dept> ddl_dept { get; set; }
        public List<empData> empData { get; set; }
        public Int32 totalItems { get; set; }
        public List<TransectionGroup> TransectionGroup { get; set; }
    }


    public class param_list_OT
    {
        public string gid { get; set; }
        public string emp_no { get; set; }
        public string remark { get; set; }
        public string update_by { get; set; }
        public string position_id { get; set; }
        public string request_date { get; set; }
        public string ot_status { get; set; }
    }


    public class ddl_group
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
    }

    public class ddl_sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class ddl_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class list_sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }

    public class list_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class list_group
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
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string gName { get; set; }

        public string reason_description { get; set; }

        public string Section_Full_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string backward_status { get; set; }

    }


    public class list_emp_full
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
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string time_description { get; set; }

        public string other_food_comment { get; set; }
        public string other_food_status { get; set; }
        public string meatball_status { get; set; }
        public string rice_status { get; set; }

        public string reason_description { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Full_Name { get; set; }

        public string emp_remark_refuse { get; set; }
        public string emp_cancel_remark { get; set; }
        public string personal_status { get; set; }
        public string backward_status { get; set; }
        public string reject_cancel_remark { get; set; }

        public string source { get; set; }
    }

    public class empData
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
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }
        public string time_description { get; set; }
        public string reason_description { get; set; }
        public string emp_remark_refuse { get; set; }

        public string request_date1 { get; set; }
        public string request_date2 { get; set; }
    }




}