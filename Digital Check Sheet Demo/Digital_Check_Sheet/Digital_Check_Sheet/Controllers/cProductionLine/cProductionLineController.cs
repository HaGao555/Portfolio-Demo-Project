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
using Digital_Check_Sheet.Models.mProductionLine;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cProductionLine
{
    public class cProductionLineController : Controller
    {
        // GET: cProductionLine
        public ActionResult Index(string project_id)
        {
            ViewBag.project_id = project_id;
            return View("~/Views/vProductionLine/vProductionLine.cshtml");
        }



    }
}