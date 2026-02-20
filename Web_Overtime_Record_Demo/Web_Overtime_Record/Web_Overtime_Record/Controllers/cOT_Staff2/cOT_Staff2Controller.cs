using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mOT_Staff2;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cOT_Staff2
{
    public class cOT_Staff2Controller : Controller
    {

        private EmailService emailService = new EmailService();

        // GET: cOT_Staff2
        public ActionResult Index()
        {
            return View("~/Views/vOT_Staff2/vOT_Staff2.cshtml");
        }

        public ActionResult Index2(string requestDate, string empNo)
        {

            ViewBag.requestDate = requestDate.Trim();
            ViewBag.empNo = empNo.Trim();

            return View("~/Views/vOT_Staff2/vOT_Staff2.cshtml");
        }

    }
}