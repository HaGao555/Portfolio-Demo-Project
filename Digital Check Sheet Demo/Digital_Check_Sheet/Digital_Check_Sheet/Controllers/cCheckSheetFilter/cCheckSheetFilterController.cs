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
using Digital_Check_Sheet.Models.mCheckSheetFilter;
//using System.Text;
using Newtonsoft.Json;

namespace Digital_Check_Sheet.Controllers.cCheckSheetFilter
{
    public class cCheckSheetFilterController : Controller
    {
        // GET: cCheckSheetFilter
        public ActionResult Index()
        {
            return View("~/Views/vCheckSheetFilter/vCheckSheetFilter.cshtml");
        }

       



    }
}