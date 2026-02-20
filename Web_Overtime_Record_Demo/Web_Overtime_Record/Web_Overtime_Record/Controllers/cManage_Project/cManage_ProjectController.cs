using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mManage_Project;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cManage_Project
{
    public class cManage_ProjectController : Controller
    {
        // GET: cManage_Project
        public ActionResult Index()
        {
            return View("~/Views/vManage_Project/vManage_Project.cshtml");
        }

        
    }
}