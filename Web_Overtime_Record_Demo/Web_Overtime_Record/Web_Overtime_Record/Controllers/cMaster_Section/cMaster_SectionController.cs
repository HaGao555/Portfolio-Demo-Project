using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Section;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Section
{
    public class cMaster_SectionController : Controller
    {
        // GET: cMaster_Section
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Section/vMaster_Section.cshtml");
        }


    }
}