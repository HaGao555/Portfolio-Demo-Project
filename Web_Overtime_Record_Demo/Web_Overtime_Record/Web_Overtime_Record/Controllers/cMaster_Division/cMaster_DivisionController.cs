using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Division;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Division
{
    public class cMaster_DivisionController : Controller
    {
        // GET: cMaster_Division
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Division/vMaster_Division.cshtml");
        }


    }
}