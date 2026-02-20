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
using Digital_Check_Sheet.Models.mCheckSheetRevision;
//using System.Text;
using System.IO;

namespace Digital_Check_Sheet.Controllers.cCheckSheetRevision
{
    public class cCheckSheetRevisionController : Controller
    {
        // GET: cCheckSheetRevision
        public ActionResult Index(string sheet_id)
        {
            ViewBag.sheet_id = sheet_id;
            return View("~/Views/vCheckSheetRevision/vCheckSheetRevision.cshtml");
        }



    }
}