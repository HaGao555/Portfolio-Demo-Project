using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Digital_Check_Sheet.Database;
using Digital_Check_Sheet.Models.mResetPassword;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cResetPassword
{
    public class cResetPasswordController : Controller
    {
        // GET: cResetPassword
        public ActionResult Index(string empNo)
        {
            ViewBag.Emp_no = empNo;
            return View("~/Views/vResetPassword/vResetPassword.cshtml");
        }

        

    }
}