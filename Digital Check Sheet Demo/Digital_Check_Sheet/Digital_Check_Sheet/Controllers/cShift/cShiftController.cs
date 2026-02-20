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
using Digital_Check_Sheet.Models.mShift;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.Shift
{
    public class cShiftController : Controller
    {
        // GET: cShift
        public ActionResult Index()
        {
            return View("~/Views/vShift/vShift.cshtml");
        }

      


    }
}