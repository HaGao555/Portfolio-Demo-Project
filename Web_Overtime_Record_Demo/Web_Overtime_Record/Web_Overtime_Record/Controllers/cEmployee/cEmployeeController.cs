using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mEmployee;
using System.Data.OleDb;
using System.IO;

namespace Web_Overtime_Record.Controllers.cEmployee
{
    public class cEmployeeController : Controller
    {
        // GET: cEmployee
        public ActionResult Index()
        {
            return View("~/Views/vEmployee/vEmployee.cshtml");
        }

      

    }
}