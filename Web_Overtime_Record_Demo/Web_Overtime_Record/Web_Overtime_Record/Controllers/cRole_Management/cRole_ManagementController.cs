using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mRole_Management;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cRole_Management
{
    public class cRole_ManagementController : Controller
    {
        // GET: cRole_Management
        public ActionResult Index()
        {
            return View("~/Views/vRole_Management/vRole_Management.cshtml");
        }



    }
}