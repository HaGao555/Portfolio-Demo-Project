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
using Digital_Check_Sheet.Models.mEditListD;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cEditListD
{
    public class cEditListDController : Controller
    {
        // GET: cEditListD
        public ActionResult Index(string id)
        {
            ViewBag.id = id;
            return View("~/Views/vEditListD/vEditListD.cshtml");
        }

     

    }
}