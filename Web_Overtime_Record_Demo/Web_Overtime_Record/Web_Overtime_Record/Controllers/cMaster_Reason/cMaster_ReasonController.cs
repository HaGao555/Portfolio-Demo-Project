using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Reason;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Reason
{
    public class cMaster_ReasonController : Controller
    {
        // GET: cMaster_Reason
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Reason/vMaster_Reason.cshtml");
        }

    }
}