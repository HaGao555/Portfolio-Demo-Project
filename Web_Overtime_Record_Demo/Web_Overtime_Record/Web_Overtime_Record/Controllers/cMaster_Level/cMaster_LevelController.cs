using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Level;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Level
{
    public class cMaster_LevelController : Controller
    {
        // GET: cMaster_Level
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Level/vMaster_Level.cshtml");
        }

    }
}