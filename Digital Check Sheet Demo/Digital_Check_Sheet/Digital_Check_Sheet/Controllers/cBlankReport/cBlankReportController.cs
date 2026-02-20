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
using Digital_Check_Sheet.Models.mBlankReport;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cBlankReport
{
    public class cBlankReportController : Controller
    {
        // GET: cBlankReport
        public ActionResult Index(string header_check_sheet_id, string project_id, string sheet_id , string revision)
        {
            ViewBag.header_check_sheet_id = header_check_sheet_id;
            ViewBag.project_id = project_id;
            ViewBag.sheet_id = sheet_id;
            ViewBag.revision = revision;
            return View("~/Views/vBlankReport/vBlankReport.cshtml");
        }


    }
}