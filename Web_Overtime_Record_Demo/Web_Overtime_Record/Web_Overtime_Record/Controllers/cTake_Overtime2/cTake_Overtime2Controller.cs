using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mTake_Overtime2;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cTake_Overtime2
{
    public class cTake_Overtime2Controller : Controller
    {

        private EmailService emailService = new EmailService();

        // GET: cTake_Overtime2
        public ActionResult Index()
        {
            return View("~/Views/vTake_Overtime2/vTake_Overtime2.cshtml");
        }

    }
}