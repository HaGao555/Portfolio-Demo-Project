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
using Digital_Check_Sheet.Models.mAddOrderDetail;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cAddOrderDetail
{
    public class cAddOrderDetailController : Controller
    {
        // GET: cAddOrderDetail
        public ActionResult Index(string project_id, string sheet_id, string listorder_id)
        {
            ViewBag.project_id = project_id;
            ViewBag.sheet_id = sheet_id;
            ViewBag.listorder_id = listorder_id;
            return View("~/Views/vAddOrderDetail/vAddOrderDetail.cshtml");
        }


    }
}