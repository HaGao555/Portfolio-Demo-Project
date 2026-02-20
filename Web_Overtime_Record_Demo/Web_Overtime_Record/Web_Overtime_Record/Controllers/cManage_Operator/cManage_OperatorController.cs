using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mManage_Operator;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cManage_Operator
{
    public class cManage_OperatorController : Controller
    {
        // GET: cManage_Operator
        public ActionResult Index()
        {
            return View("~/Views/vManage_Operator/vManage_Operator.cshtml");
        }

       


    }
}