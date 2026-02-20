using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mOvertime_Form_Information
{
    public class mOvertime_Form_Information
    {
    }

    public class Model_Overtime_Form_Information
    {
        public List<DDL_emp_no> DDL_emp_no { get; set; }
        public List<DDL_dept> DDL_dept { get; set; }
        public List<DDL_sec> DDL_sec { get; set; }
        public List<DDL_post> DDL_post { get; set; }
        public List<DDL_route> DDL_route { get; set; }
        public List<Data_Emp> Data_Emp { get; set; }
        public List<Emp_Info> Emp_Info { get; set; }
    }

    public class DDL_emp_no
    {
        public string Emp_No { get; set; }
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
    public class DDL_route
    {
        public string code { get; set; }
        public string destination { get; set; }
    }

    public class Data_Emp
    {
        public string Emp_No { get; set; }
        public string Prefix { get; set; }
        public string Emp_Sur_Name { get; set; }
        public string Emp_Last_Name { get; set; }
        public string Prefix_TH { get; set; }
        public string Emp_Sur_Name_TH { get; set; }
        public string Emp_Last_Name_TH { get; set; }
        public string Dept_Id { get; set; }
        public string Section_Id { get; set; }
        public string Position_Id { get; set; }
    }

    public class Emp_Info
    {
        public string emp_no { get; set; }
        public string bus_route_working_day { get; set; }
        public string bus_route_holi_day { get; set; }
        public string request_bus_status { get; set; }
        public string show_ot_form_status { get; set; }

    }

    public class param_OFIT
    {
        public string p_emp_no { get; set; }
        public string p_detp_id { get; set; }
        public string p_sec_id { get; set; }
        public string p_post_id { get; set; }
        public string p_bus_workingday { get; set; }
        public string p_bus_holiday { get; set; }
        public string p_create_by { get; set; }
        public string p_request_bus { get; set; }
        public string p_show_in_ocertime_form { get; set; }

    }












}