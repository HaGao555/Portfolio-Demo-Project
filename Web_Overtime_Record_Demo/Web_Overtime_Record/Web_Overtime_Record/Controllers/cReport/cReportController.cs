using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mReport;
using System.Data.OleDb;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using OfficeOpenXml;
using System.Globalization;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Diagnostics;

namespace Web_Overtime_Record.Controllers.cReport
{
    public class cReportController : Controller
    {
        // GET: cReport
        public ActionResult Index()
        {
            return View("~/Views/vReport/vReport.cshtml");
        }

    }

}