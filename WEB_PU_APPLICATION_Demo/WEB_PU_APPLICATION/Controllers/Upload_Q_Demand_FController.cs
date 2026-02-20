using Jose;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;
using WEB_PU_APPLICATION.Services;

namespace WEB_PU_APPLICATION.Controllers
{
    public class Upload_Q_Demand_FController : Controller
    {
        // GET: Upload_Q_Demand_F_
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Upload(HttpPostedFileBase file)
        {
            return Json(new { success = true });
        }
    }
}