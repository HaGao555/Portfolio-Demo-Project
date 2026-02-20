using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMy_Calenda;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMy_Calenda
{
    public class cMy_CalendaController : Controller
    {
        // GET: cMy_Calenda
        public ActionResult Index()
        {
            return View("~/Views/vMy_Calenda/vMy_Calenda.cshtml");
        }

    }
}