using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mCheckSheetED
{
    public class mCheckSheetED
    {
    }

    public class DDL_GCS
    {
        public List<GETDDLPJ> GETDDLPJs { get; set; }
        public List<Conno_DDL_GCS> Conno_DDL_GCSs { get; set; }
        public List<Load_data_GCS> Load_data_GCSs { get; set; }
        public List<CheckListSheet> CheckListSheets { get; set; }
        public List<LoadProdLine> LoadProdLines { get; set; }
        public List<DDLPL> DDLPLs { get; set; }
    }

    public class DDLPL
    {
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string project_id { get; set; }

    }
    public class LoadProdLine
    {
        public string conno_no_prodLine_id { get; set; }
        public string sheet_id { get; set; }
        public string control_no { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string prod_line_id { get; set; }
        public string prod_line_name { get; set; }
        public string create_by { get; set; }
        public string create_date { get; set; }
        public string status { get; set; }
        public string status_text { get; set; }


    }
    public class CheckListSheet
    {
        public string header_check_sheet_id { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string revision { get; set; }
        public string effective_date { get; set; }
        public string status { get; set; }

    }

    public class Load_data_GCS
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }
        public string status_text { get; set; }
        public string project_name { get; set; }
    }

    public class Conno_DDL_GCS
    {
        public string sheet_id { get; set; }
        public string sheet_name { get; set; }
        public string control_no { get; set; }
        public string status { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string equipment_id { get; set; }
        public string equipment_name { get; set; }

    }

    public class GETDDLPJ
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