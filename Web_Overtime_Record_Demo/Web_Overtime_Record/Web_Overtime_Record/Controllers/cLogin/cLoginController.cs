using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mLogin;
using System.Data.OleDb;


namespace Web_Overtime_Record.Controllers.cLogin
{
    public class cLoginController : Controller
    {
        // GET: cLogin
        public ActionResult Index()
        {
            return View("~/Views/vLogin/vLogin.cshtml");
        }

        public ActionResult Con_Case(string send_emp_no, string send_request_date, string send_gid, string send_type, string send_emp_no2, string send_create_by)
        {
            ViewBag.send_create_by = send_create_by;
            ViewBag.send_emp_no2 = send_emp_no2;
            ViewBag.send_emp_no = send_emp_no;
            ViewBag.send_request_date = send_request_date;
            ViewBag.send_gid = send_gid;
            ViewBag.send_type = send_type;

            return View("~/Views/vConsider_Case/vConsider_Case.cshtml");
        }

        public ActionResult My_Case(string send_emp_no, string send_request_date, string send_gid, string send_type , string send_emp_no2 ,string send_create_by)
        {
            ViewBag.send_create_by = send_create_by;
            ViewBag.send_emp_no2 = send_emp_no2;
            ViewBag.send_emp_no = send_emp_no;
            ViewBag.send_request_date = send_request_date;
            ViewBag.send_gid = send_gid;
            ViewBag.send_type = send_type;

            return View("~/Views/vList_OT_Plan/vList_OT_Plan.cshtml");
        }


    }

}