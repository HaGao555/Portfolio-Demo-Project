using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Group;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Group
{
    public class cMaster_GroupController : Controller
    {
        // GET: cMaster_Project
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Group/vMaster_Group.cshtml");
        }
        


    }
}