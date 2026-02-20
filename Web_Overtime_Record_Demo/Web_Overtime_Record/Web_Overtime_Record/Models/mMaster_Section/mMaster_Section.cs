using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Section
{
    public class mMaster_Section
    {
    }

    public class Model_Master_st
    {
        public List<load_st> load_st { get; set; }
        public List<List_dm> List_dm { get; set; }
        public List<List_dm_st> List_dm_st { get; set; }
        public List<List_st> List_st { get; set; }
    }

    public class List_dm_st
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class List_dm
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Division_Id { get; set; }
        public string status { get; set; }
    }

    public class List_st
    {
        public string Section_Id { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }
        public string status { get; set; }
    }

    public class param_st
    {
        public string p_st_dmid { get; set; }
        public string p_st_id { get; set; }
        public string p_st_Sname { get; set; }
        public string p_st_Fname { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
    }

    public class load_st
    {
        public string Section_Id { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }
        public string Dept_Full_Name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }
        public string status_text { get; set; }
    }

}