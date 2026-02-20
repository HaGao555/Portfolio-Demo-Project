using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Overtime_Record.Database;
using Web_Overtime_Record.Models.mMaster_Position;
using System.Data.OleDb;

namespace Web_Overtime_Record.Controllers.cMaster_Position
{
    public class cMaster_PositionController : Controller
    {
        // GET: cMaster_Position
        public ActionResult Index()
        {
            return View("~/Views/vMaster_Position/vMaster_Position.cshtml");
        }

    


    }
}