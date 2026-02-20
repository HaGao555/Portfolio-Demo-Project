using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mConsider_Case;
using System.Data.OleDb;
using Web_Overtime_Record.Services;

namespace Web_Overtime_Record.Controllers.cConsider_Case
{
    public class cConsider_CaseController : Controller
    {
        // GET: cConsider_Case

        private EmailService emailService = new EmailService();

        public ActionResult Index()
        {
            return View("~/Views/vConsider_Case/vConsider_Case.cshtml");
        }

    }
}