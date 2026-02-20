using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mTake_Overtime;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cTake_Overtime
{
    public class cTake_OvertimeController : Controller
    {
        // GET: cTake_Overtime
        public ActionResult Index()
        {
            return View("~/Views/vTake_Overtime/vTake_Overtime.cshtml");
        }

       









    }
}