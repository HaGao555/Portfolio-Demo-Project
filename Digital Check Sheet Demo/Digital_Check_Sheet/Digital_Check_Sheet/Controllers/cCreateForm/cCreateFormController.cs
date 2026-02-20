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
using Digital_Check_Sheet.Models.mCreateForm;
//using System.Text;
using Newtonsoft.Json;



namespace Digital_Check_Sheet.Controllers.cCreateForm
{
    public class cCreateFormController : Controller
    {
        // GET: cCreateForm
        public ActionResult Index(string project_id,string sheet_id,string revision)
        {
            ViewBag.project_id = project_id;
            ViewBag.sheet_id = sheet_id;
            ViewBag.revision = revision;
            return View("~/Views/vCreateForm/vCreateForm.cshtml");
        }



    }
}