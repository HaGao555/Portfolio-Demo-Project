using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mOT_Staff2
{
    public class mOT_Staff2
    {
    }

    public class Model_RequestOT
    {
        public List<DataUser> DataUser { get; set; }
        public List<DDL_dept> DDL_dept { get; set; }
        public List<DDL_sec> DDL_sec { get; set; }
        public List<DDL_post> DDL_post { get; set; }
        public List<DDL_reason> DDL_reason { get; set; }
        public List<DDL_time> DDL_time { get; set; }
        public List<DDL_route> DDL_route { get; set; }
        public List<DDL_bustime> DDL_bustime { get; set; }
        public List<SSV_Detail> SSV_Detail { get; set; }
        public List<MGR_Detail> MGR_Detail { get; set; }
        public List<DetailOTUserData> DetailOTUserData { get; set; }
        public List<DataBooking> DataBooking { get; set; }
        public string SSV_NO { get; set; }
        public string MGR_NO { get; set; }
        public List<DataInfo> DataInfo { get; set; }
        public List<DataCalenda> DataCalenda { get; set; }

    }

    public class DataCalenda
    {
        public string MATCH_DAY { get; set; }
        public string DAY_STATUS { get; set; }
    }

    public class DataInfo
    {
        public string bus_route_working_day { get; set; }
        public string bus_route_holi_day { get; set; }
        public string request_bus_status { get; set; }
        public string show_ot_form_status { get; set; }

    }
    public class DataBooking
    {
        public string emp_no { get; set; }
        public string rice_status { get; set; }
        public string meatball_status { get; set; }
        public string other_food_status { get; set; }
        public string other_food_comment { get; set; }
        public string bus_status { get; set; }
        public string bus_route { get; set; }

        public string booking_time { get; set; }
    }

    public class param_SOT
    {
        public string p_emp_no { get; set; }
        public string p_emp_name { get; set; }
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_request_date { get; set; }
        public string p_time_period { get; set; }
        public string p_strat_time { get; set; }
        public string p_end_time { get; set; }
        public string p_hrs { get; set; }
        public string p_ssv { get; set; }
        public string p_mgr { get; set; }
        public string p_ot_status { get; set; }
        public string p_reason { get; set; }
        public string p_remark { get; set; }
        public string p_reason_text { get; set; }

        public string p_hrs_week { get; set; }
        public string p_hrs_month { get; set; }

        public string p_remark_cancel { get; set; }

        public string p_case_status { get; set; }
        public string p_book_car { get; set; }
        public string p_rice_status { get; set; }
        public string p_meatball_status { get; set; }
        public string p_other_status { get; set; }

        public string p_create_by { get; set; }
        public string p_update_by { get; set; }

        public string p_other_remark { get; set; }
        public string p_bus_time { get; set; }
        public string p_route_code { get; set; }
        public string p_backward_status { get; set; }

        public string p_bus_time_text { get; set; }
        public string hSelectTimeText { get; set; }

        public string ck_status { get; set; }
    }

    public class MGR_Detail
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
    }

    public class SSV_Detail
    {
        public string Emp_No { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
    }

    public class DDL_bustime
    {
        public string bus_time_id { get; set; }
        public string bus_time_description { get; set; }
    }

    public class DDL_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
    }
    public class DDL_sec
    {
        public string Section_Id { get; set; }
        public string Section_Full_Name { get; set; }
    }
    public class DDL_post
    {
        public string Position_Id { get; set; }
        public string Position_Name { get; set; }
    }
    public class DDL_reason
    {
        public string reason_id { get; set; }
        public string reason_description { get; set; }
    }
    public class DDL_time
    {
        public string time_id { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string time_description { get; set; }
        public string day_type { get; set; }
        public string retrospect { get; set; }
    }
    public class DDL_route
    {
        public string code { get; set; }
        public string destination { get; set; }
    }

    public class DataUser
    {
        public string Emp_No { get; set; }
        public string Prefix { get; set; }
        public string Emp_Sur_Name { get; set; }
        public string Emp_Last_Name { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Position_Id { get; set; }
        public string Section_Id { get; set; }
        public string Dept_Id { get; set; }
        public string Emp_Email { get; set; }

        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }
    }

    public class DetailOTUserData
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
        public string emp_remark_refuse { get; set; }
        public string reason { get; set; }
        public string remark { get; set; }
        public string emp_cancel_remark { get; set; }
        public string personal_status { get; set; }
    }


}