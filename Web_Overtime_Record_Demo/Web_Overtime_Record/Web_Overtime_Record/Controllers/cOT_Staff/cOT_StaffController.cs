using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mOT_Staff;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cOT_Staff
{
    public class cOT_StaffController : Controller
    {
        // GET: cOT_Staff

        private EmailService emailService = new EmailService();

        public ActionResult Index()
        {
            return View("~/Views/vOT_Staff/vOT_Staff.cshtml");
        }

        public ActionResult Index2(string requestDate, string empNo)
        {

            ViewBag.requestDate = requestDate.Trim();
            ViewBag.empNo = empNo.Trim();

            return View("~/Views/vOT_Staff/vOT_Staff.cshtml");
        }







    }
}