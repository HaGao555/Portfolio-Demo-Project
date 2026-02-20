using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mReport
{
    public class mReport
    {
    }

    public class param_report
    {
        public string p_start_date { get; set; }
        public string p_end_date { get; set; }
        public string p_dept { get; set; }
        public string p_sec { get; set; }
        public string p_type { get; set; }
        public string p_month { get; set; }
        public string p_dept_text { get; set; }
        public string p_sec_text { get; set; }
        public string p_bus_route { get; set; }
        public string p_date { get; set; }
    }

    public class personal_data_emp_ot
    {
        public string Emp_No { get; set; }
        public string full_name_th { get; set; }
        public string full_name_en { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Position_Name { get; set; }
        public string OTHRS { get; set; }
    }

}