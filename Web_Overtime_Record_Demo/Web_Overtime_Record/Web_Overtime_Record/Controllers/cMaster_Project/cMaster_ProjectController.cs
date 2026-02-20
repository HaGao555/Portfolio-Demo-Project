using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Project;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Project
{
    public class cMaster_ProjectController : Controller
    {
        // GET: cMaster_Project
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Project/vMaster_Project.cshtml");
        }

       
    }
}