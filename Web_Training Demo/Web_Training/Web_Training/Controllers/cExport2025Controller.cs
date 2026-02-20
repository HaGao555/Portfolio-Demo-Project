using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.Mvc;
using ClosedXML.Excel;
using Web_Training.Database;

namespace Web_Training.Controllers
{
    public class cExport2025Controller : Controller
    {
        // GET: cExport2025
        public ActionResult Index()
        {       
            return View();
        }
    }
}