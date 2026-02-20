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
using Digital_Check_Sheet.Models.mDailyCheckForm;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cDailyCheckForm
{
    public class cDailyCheckFormController : Controller
    {
        // GET: cDailyCheckForm
        public ActionResult Index(string shop_order,string create_by,string machine_no, string condition_stock,string stock_no, string shift,string frequency_id,string project_id, string prod_line_id, string pattern_line, string position_line, string time_check, string check_date, string sheet_id, string revision)
        {
            ViewBag.project_id = project_id;
            ViewBag.prod_line_id = prod_line_id;
            ViewBag.pattern_line = pattern_line;
            ViewBag.position_line = position_line;
            ViewBag.time_check = time_check;
            ViewBag.check_date = check_date;
            ViewBag.sheet_id = sheet_id;
            ViewBag.revision = revision;
            ViewBag.frequency_id = frequency_id;
            ViewBag.shift = shift;
            ViewBag.stock_no = stock_no;
            ViewBag.condition_stock = condition_stock;
            ViewBag.machine_no = machine_no;
            ViewBag.create_by = create_by;
            ViewBag.shop_order = shop_order;
            return View("~/Views/vDailyCheckForm/vDailyCheckForm.cshtml");
        }


       





    }
}
