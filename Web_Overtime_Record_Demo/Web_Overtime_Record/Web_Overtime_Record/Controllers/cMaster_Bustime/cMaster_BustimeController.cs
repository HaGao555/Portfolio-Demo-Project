using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Bustime;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Bustime
{
    public class cMaster_BustimeController : Controller
    {
        // GET: cMaster_Bustime
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Bustime/vMaster_Bustime.cshtml");
        }

  

    }
}