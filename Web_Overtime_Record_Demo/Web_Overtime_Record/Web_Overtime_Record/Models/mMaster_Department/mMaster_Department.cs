using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Department
{
    public class mMaster_Department
    {
    }

    public class Model_Master_dm
    {
        public List<load_dm> load_dm { get; set; }
        public List<List_dm> List_dm { get; set; }
        public List<List_dm_dv> List_dm_dv { get; set; }
        public List<List_dv> List_dv { get; set; }
        public List<List_use> List_use { get; set; }
    }

    public class List_use
    {
        public string Dept_Id { get; set; }
    }

    public class param_dm
    {
        public string p_dm_dvid { get; set; }
        public string p_dm_id { get; set; }
        public string p_dm_Sname { get; set; }
        public string p_dm_Fname { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

    public class List_dm_dv
    {
        public string Division_Id { get; set; }
        public string Division_Name { get; set; }
    }

    public class List_dv
    {
        public string Division_Id { get; set; }
        public string Division_Code { get; set; }
        public string Division_Name { get; set; }
        public string status { get; set; }
    }

    public class List_dm
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Division_Id { get; set; }
        public string status { get; set; }
    }

    public class load_dm
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Division_Id { get; set; }
        public string Division_Name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string status_text { get; set; }
    }

}