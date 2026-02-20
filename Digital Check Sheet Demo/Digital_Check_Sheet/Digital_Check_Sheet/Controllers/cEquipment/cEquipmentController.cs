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
using Digital_Check_Sheet.Models.mEquipment;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cEquipment
{
    public class cEquipmentController : Controller
    {
        // GET: cEquipment
        public ActionResult Index(string project_id)
        {
            ViewBag.project_id = project_id;
            return View("~/Views/vEquipment/vEquipment.cshtml");
        }


        





    }
}