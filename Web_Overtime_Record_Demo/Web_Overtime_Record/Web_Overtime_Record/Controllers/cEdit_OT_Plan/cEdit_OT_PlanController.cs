using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mEdit_OT_Plan;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cEdit_OT_Plan
{
    public class cEdit_OT_PlanController : Controller
    {

        private EmailService emailService = new EmailService();

        // GET: cEdit_OT_Plan
        public ActionResult Index()
        {
            return View("~/Views/vEdit_OT_Plan/vEdit_OT_Plan.cshtml");
        }

        public ActionResult GoEditCase(string ID)
        {
            ViewBag.ID = ID;
            return View("~/Views/vEdit_OT_Plan/vEdit_OT_Plan.cshtml");
        }


    }
}