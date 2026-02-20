using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Role;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Role
{
    public class cMaster_RoleController : Controller
    {
        // GET: cMaster_Role
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Role/vMaster_Role.cshtml");
        }

       
    }
}