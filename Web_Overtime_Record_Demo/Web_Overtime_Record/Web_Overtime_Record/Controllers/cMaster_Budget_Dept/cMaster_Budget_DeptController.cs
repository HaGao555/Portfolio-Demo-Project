using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Budget_Dept;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Budget_Dept
{
    public class cMaster_Budget_DeptController : Controller
    {
        // GET: cMaster_Butget_Dept
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Budget_Dept/vMaster_Budget_Dept.cshtml");
        }

     


    }
}