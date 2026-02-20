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
using Digital_Check_Sheet.Models.mSheetDetail;
//using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace Digital_Check_Sheet.Controllers.cSheetDetail
{
    public class cSheetDetailController : Controller
    {
        // GET: cSheetDetail
        public ActionResult Index(string sheet_id, string revision)
        {
            ViewBag.sheet_id = sheet_id;
            ViewBag.revision = revision;
            return View("~/Views/vSheetDetail/vSheetDetail.cshtml");
        }

        

    }
}