using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mOT_Plan;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cOT_Plan
{
    public class cOT_PlanController : Controller
    {

        private EmailService emailService = new EmailService();

        // GET: cOT_Plan
        public ActionResult Index()
        {
            return View("~/Views/vOT_Plan/vOT_Plan.cshtml");
        }




    }
}