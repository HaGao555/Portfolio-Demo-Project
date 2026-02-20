using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_BusRoute;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_BusRoute
{
    public class cMaster_BusRouteController : Controller
    {
        // GET: cMaster_BusRoute
        public ActionResult Index()
        {
            return View("~/Views/vMaster_BusRoute/vMaster_BusRoute.cshtml");
        }

       

    }
}