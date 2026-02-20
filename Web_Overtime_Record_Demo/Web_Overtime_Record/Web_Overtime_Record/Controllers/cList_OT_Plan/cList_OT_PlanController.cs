using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mList_OT_Plan;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cList_OT_Plan
{


    public class cList_OT_PlanController : Controller
    {

        private EmailService emailService = new EmailService();

        // GET: cList_OT_Plan
        public ActionResult Index()
        {
            return View("~/Views/vList_OT_Plan/vList_OT_Plan.cshtml");
        }

        public ActionResult GoEditCase(string ID)
        {
            ViewBag.ID = ID;
            return View("~/Views/vEdit_OT_Plan/vEdit_OT_Plan.cshtml");
        }

        public ActionResult GoListCaseFrommail(string send_gid, string send_step)
        {
            ViewBag.send_gid = send_gid;
            ViewBag.send_step = send_step;
            return View("~/Views/vList_OT_Plan/vList_OT_Plan.cshtml");
        }


    }
}