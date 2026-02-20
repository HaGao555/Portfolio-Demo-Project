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
using Digital_Check_Sheet.Models.mNGNEngineer;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cNGNEngineer
{
    public class cNGNEngineerController : Controller
    {
        // GET: cNGNEngineer
        public ActionResult Index()
        {
            return View("~/Views/vNGNEngineer/vNGNEngineer.cshtml");
        }



    }
}