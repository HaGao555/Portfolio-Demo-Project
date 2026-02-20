using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Training.Database;
using Web_Training.Models.mDashboard;

namespace Web_Training.Controllers.cDashboard
{
    public class cDashboardController : Controller
    {
        // GET: cDashboard
        public ActionResult Index()
        {
            return View("~/Views/vDashboard/vDashboard.cshtml");
        }
    }
}