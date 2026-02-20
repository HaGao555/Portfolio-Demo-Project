using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mDailyPatternPlan
{
    public class mDailyPatternPlan
    {
    }

    public class Model_Master_Select_Plan
    {
        public List<DDLPJ_PLAN> DDLPJ_PLANs { get; set; }
        public List<DDLPL_PLAN> DDLPL_PLANs { get; set; }
        public List<DDLCN_PLAN> DDLCN_PLANs { get; set; }
        public List<LoadPlan> LoadPlans { get; set; }
        public List<LoadPlanDup> LoadPlanDups { get; set; }
        public List<load_edit_plan> load_edit_plans { get; set; }
    }

    public class PlanDataSave
    {
        public List<Plan_List> Plan_Lists { get; set; }
        public List<Plan_List_edit> Plan_List_edits { get; set; }

    }

    public class Plan_List_edit
    {
        public string check_sheet_plan_id { get; set; }
        public string control_no { get; set; }
        public string pattern_line { get; set; }
        public string position_line { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string sheet_id { get; set; }
        public string sort_sheet_no { get; set; }
        public string machine_no { get; set; }
    }

    public class load_edit_plan
    {
        public string check_sheet_plan_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sort_sheet_no { get; set; }
        public string position_line { get; set; }
        public string pattern_line { get; set; }
        public string machine_no { get; set; }
    }

    public class LoadPlanDup
    {
        public string check_sheet_plan_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sort_sheet_no { get; set; }
        public string position_line { get; set; }
        public string pattern_line { get; set; }

    }

    public class LoadPlan
    {
        public string check_sheet_plan_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sort_sheet_no { get; set; }
        public string position_line { get; set; }
        public string pattern_line { get; set; }
        public string sheet_name { get; set; }
        public string machine_no { get; set; }
    }

    public class Return_Result_Plan
    {
        public string sCode { get; set; }
        public string sMessage { get; set; }
        public int plan_id { get; set; }
        public string plan_id_2 { get; set; }

    }

    public class Plan_List
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string sort_sheet_no { get; set; }
        public string position_line { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string pattern_line { get; set; }
        public string machine_no { get; set; }
    }

    public class DDLCN_PLAN
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string prod_line_id { get; set; }

        public string machine_no { get; set; }
        public string serial_no { get; set; }
        public string maker { get; set; }
    }

    public class DDLPL_PLAN
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }
        public string status { get; set; }

    }

    public class DDLPJ_PLAN
    {
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string update_by { get; set; }
        public string update_date { get; set; }

    }

}