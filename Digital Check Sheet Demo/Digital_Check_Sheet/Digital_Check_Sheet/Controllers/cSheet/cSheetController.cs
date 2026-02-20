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
using Digital_Check_Sheet.Models.mSheet;
//using System.Text;


namespace Digital_Check_Sheet.Controllers.cSheet
{
    public class cSheetController : Controller
    {
        // GET: cSheet
        public ActionResult Index(string project_id , string equipment_id)
        {
            ViewBag.project_id = project_id;
            ViewBag.equipment_id = equipment_id;
            return View("~/Views/vSheet/vSheet.cshtml");
        }

        


    }
}