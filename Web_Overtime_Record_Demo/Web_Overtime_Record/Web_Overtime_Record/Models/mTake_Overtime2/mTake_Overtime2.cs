using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mTake_Overtime2
{
    public class mTake_Overtime2
    {
    }

    public class Model_load_data_emp
    {
        public List<load_data_emp> load_data_emp { get; set; }
        public List<DDL_dept> DDL_dept { get; set; }
        public List<DDL_sec> DDL_sec { get; set; }
        public List<DDL_post> DDL_post { get; set; }
        public List<DDL_reason> DDL_reason { get; set; }
        public List<DDL_time> DDL_time { get; set; }
        public List<DDL_route> DDL_route { get; set; }
        public List<DetailTransectionEmp> DetailTransectionEmp { get; set; }
        public List<DataBooking> DataBooking { get; set; }
        public string butCode { get; set; }
        public string bustime { get; set; }
        public List<DDL_BusTime> DDL_BusTime { get; set; }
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

    public class DDL_BusTime
    {
        public string bus_time_id { get; set; }
        public string bus_time_description { get; set; }
    }

    public class param_OPOT
    {
        public string p_remark_refuse { get; set; }
        public string p_create_by { get; set; }
        public string p_caes_id { get; set; }

        public string p_route_code { get; set; }
        public string p_other_remark { get; set; }
        public string p_case_status { get; set; }
        public string p_book_car { get; set; }
        public string p_rice_status { get; set; }
        public string p_meatball_status { get; set; }
        public string p_other_status { get; set; }

        public string p_emp_no { get; set; }
        public string p_full_name { get; set; }
        public string p_request_date { get; set; }
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_time { get; set; }
        public string p_hrs { get; set; }
        public string p_start_time { get; set; }
        public string p_end_time { get; set; }

        public string p_bus_time { get; set; }
        public string p_acknow_status { get; set; }

        public string p_group_id { get; set; }
        public string p_OT { get; set; }
        public string p_bus_time_text { get; set; }

        public string p_ot_status { get; set; }
        public string p_update_by { get; set; }
        public string p_remark_cancel { get; set; }

        public string update_by { get; set; }
        public string emp_no { get; set; }
        public string request_date { get; set; }
        public string remark { get; set; }
        public string ot_status { get; set; }
        public string gid { get; set; }

        public string ssv_send_to { get; set; }
        public string mgr_send_to { get; set; }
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

    public class DetailTransectionEmp
    {
        public string emp_no { get; set; }
        public string full_name { get; set; }
        public string request_date { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string ot_hrs { get; set; }
        public string ot_status { get; set; }
        public string rice_status { get; set; }
        public string meatball_status { get; set; }
        public string other_food_status { get; set; }
        public string other_food_comment { get; set; }
        public string bus_status { get; set; }
        public string bus_route { get; set; }
        public string reason { get; set; }
        public string remark { get; set; }

        public string time_period { get; set; }
        public string total_ot_hrs_in_week { get; set; }
        public string total_ot_hrs_in_month { get; set; }
        public string total_ot_All { get; set; }

        public string tot_dept_id { get; set; }
        public string tot_sec_id { get; set; }
        public string tot_group_id { get; set; }

        public string ot_group_id { get; set; }

        public string emp_acknow { get; set; }
        public string emp_remark_refuse { get; set; }
        public string personal_status { get; set; }

        public string source { get; set; }
        public string emp_cancel_remark { get; set; }
        public string mgr_send_to { get; set; }
        public string ssv_send_to { get; set; }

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


    public class load_data_emp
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
        public string Dept_Short_Name { get; set; }

    }
}