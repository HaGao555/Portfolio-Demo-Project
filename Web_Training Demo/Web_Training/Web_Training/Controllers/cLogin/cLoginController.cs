using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Training.Database;
using Web_Training.Models.mLogin;
using System.Data.OleDb;

namespace Web_Training.Controllers.cLogin
{
    public class cLoginController : Controller
    {


        // GET: cLogin
        public ActionResult Index()
        {
            return View("~/Views/vLogin/vLogin.cshtml");
        }

        public ActionResult CheckUser(string sUser, string sPass)
        {

          

            return Json(JsonRequestBehavior.AllowGet);
        }

    }
}