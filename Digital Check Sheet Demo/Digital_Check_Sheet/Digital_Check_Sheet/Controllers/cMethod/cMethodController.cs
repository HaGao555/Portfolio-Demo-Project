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
using Digital_Check_Sheet.Models.mMethod;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cMethod
{
    public class cMethodController : Controller
    {
        // GET: cMethod
        public ActionResult Index()
        {
            return View("~/Views/vMethod/vMethod.cshtml");
        }

       

    }
}