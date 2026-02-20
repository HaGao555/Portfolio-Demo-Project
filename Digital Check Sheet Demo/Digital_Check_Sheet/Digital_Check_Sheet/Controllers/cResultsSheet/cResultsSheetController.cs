using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Digital_Check_Sheet.Database;
using Digital_Check_Sheet.Models.mResultsSheet;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cResultsSheet
{
    public class cResultsSheetController : Controller
    {
        // GET: cResultsSheet
        public ActionResult Index(string project_id, string shift_work, string sheet_id, string prod_line_id, string machine_no, string years,string month,string revision)
        {
            ViewBag.project_id = project_id;
            ViewBag.shift_work = shift_work;
            ViewBag.sheet_id = sheet_id;
            ViewBag.prod_line_id = prod_line_id;
            ViewBag.machine_no = machine_no;
            ViewBag.years = years;
            ViewBag.month = month;
            ViewBag.revision = revision;
            return View("~/Views/vResultsSheet/vResultsSheet.cshtml");
        }


       
    }
}