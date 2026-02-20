using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMaster_Group
{
    public class mMaster_Group
    {
    }

    public class Model_Master_pj
    {
        public List<List_dept> List_dept { get; set; }
        public List<List_sec> List_sec { get; set; }
        public List<List_pj> List_pj { get; set; }
        public List<List_pj2> List_pj2 { get; set; }
        public List<load_pj> load_pj { get; set; }
        public List<load_dept> load_dept { get; set; }
        public List<load_sec> load_sec { get; set; }
        public List<load_pj_stid> load_pj_stid { get; set; }
        public List<load_pj_dmid> load_pj_dmid { get; set; }
        public List<List_use> List_use { get; set; }
        public List<List_pjj> List_pjj { get; set; }
    }

    public class load_pj_stid
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string section_id { get; set; }
        public string section_name { get; set; }

    }

    public class load_pj_dmid
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string dept_id { get; set; }
        public string dept_name { get; set; }

    }

    public class List_use
    {
        public string group_id { get; set; }
    }

    public class param_pj
    {
        public string p_pj_id { get; set; }
        public string p_pj_name { get; set; }
        public string p_pj_dmid { get; set; }
        public string p_pj_stid { get; set; }
        public string p_status { get; set; }
        public string create_by { get; set; }
        public string edit_no { get; set; }
        public string p_pjj { get; set; }
    }


    public class load_sec
    {
        public string Section_Id { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }

    }

    public class load_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
        public string Division_Id { get; set; }

    }

    public class load_pj_ALL
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string dept_id { get; set; }
        public string dept_name { get; set; }
        public string section_id { get; set; }
        public string section_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

    }

    public class load_pj
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string dept_id { get; set; }
        public string dept_name { get; set; }
        public string section_id { get; set; }
        public string section_name { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }
        public string create_date { get; set; }
        public string create_by { get; set; }
        public string update_date { get; set; }
        public string update_by { get; set; }

        public string project_id { get; set; }
        public string project_name { get; set; }

    }

    public class search_pj
    {
        public string p_pj_dept { get; set; }
        public string p_pj_sec { get; set; }
        public string p_pj { get; set; }
        public string p_pjj { get; set; }
        public string p_status { get; set; }
 
    }

    public class List_dept
    {
        public string Dept_Id { get; set; }
        public string Dept_Short_Name { get; set; }
        public string Dept_Full_Name { get; set; }
    }

    public class List_pjj
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string section_id { get; set; }
    }

    public class List_sec
    {
        public string Section_Id { get; set; }
        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }
    }

    public class List_pj
    {
        public string group_id { get; set; }
        public string group_name { get; set; }
        public string dept_id { get; set; }
        public string section_id { get; set; }
        public string status { get; set; }
    }

    public class List_pj2
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string dept_id { get; set; }
        public string section_id { get; set; }
        public string status { get; set; }
    }

}