using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Time;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Time
{
    public class cMaster_TimeController : Controller
    {
        // GET: cMaster_Time
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Time/vMaster_Time.cshtml");
        }


    }
}