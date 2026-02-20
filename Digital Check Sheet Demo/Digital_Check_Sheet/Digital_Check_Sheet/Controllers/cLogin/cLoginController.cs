using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Digital_Check_Sheet.Database;
using Digital_Check_Sheet.Models.Login;
using System.Data.OleDb;
using System.Web.Mail;


namespace Digital_Check_Sheet.Controllers.cLogin
{
    public class cLoginController : Controller
    {
        public ActionResult Index(string qty)
        {
            return View("~/Views/vLogin/vLogin.cshtml");
        }

        public ActionResult Indexb()
        {
            return View("~/Views/vLogin/vLogin.cshtml");
        }

        public ActionResult IndexPR(string username, string password)
        {
            if (string.IsNullOrEmpty(username))
            {
                ViewBag.username = "";
            }
            else
            {
                ViewBag.username = username;
            }

            ViewBag.password = password;
            return View("~/Views/vLogin/vLogin.cshtml");
        }



        public ActionResult Logout()
        {
            Session.Clear();
            return View("~/Views/vLogin/vLogin.cshtml");
        }

        


    }
}