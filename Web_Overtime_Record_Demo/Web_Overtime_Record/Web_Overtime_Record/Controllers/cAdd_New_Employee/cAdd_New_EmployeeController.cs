using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mAdd_New_Employee;
using System.Data.OleDb;
using System.IO;
using System.Transactions;

namespace Web_Overtime_Record.Controllers.cAdd_New_Employee
{
    public class cAdd_New_EmployeeController : Controller
    {
        // GET: cAdd_New_Employee
        public ActionResult Index()
        {
            return View("~/Views/vAdd_New_Employee/vAdd_New_Employee.cshtml");
        }

        public ActionResult Index_Edit(string id, string act)
        {
            ViewBag.id = id;
            ViewBag.action = act;
            return View("~/Views/vAdd_New_Employee/vAdd_New_Employee.cshtml");
        }

    }
}