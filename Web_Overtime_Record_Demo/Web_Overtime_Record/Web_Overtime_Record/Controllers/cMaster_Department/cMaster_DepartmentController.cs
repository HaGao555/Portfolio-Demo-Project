using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Department;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Department
{
    public class cMaster_DepartmentController : Controller
    {
        // GET: cMaster_Department
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Department/vMaster_Department.cshtml");
        }



    }
}