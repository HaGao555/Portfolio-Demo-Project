using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mDashboard;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cDashboard
{
    public class cDashboardController : Controller
    {
        // GET: cDashboard
        public ActionResult Index()
        {
            return View("~/Views/vDashboard/vDashboard.cshtml");
        }
    }
}