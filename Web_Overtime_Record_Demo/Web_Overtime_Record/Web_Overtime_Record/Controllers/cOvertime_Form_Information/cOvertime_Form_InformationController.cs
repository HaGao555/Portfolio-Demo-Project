using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mOvertime_Form_Information;
using System.Data.OleDb;


namespace Web_Overtime_Record.Controllers.cOvertime_Form_Information
{
    public class cOvertime_Form_InformationController : Controller
    {
        // GET: cOvertime_Form_Information
        public ActionResult Index()
        {
            return View("~/Views/vOvertime_Form_Information/vOvertime_Form_Information.cshtml");
        }

      













    }
}