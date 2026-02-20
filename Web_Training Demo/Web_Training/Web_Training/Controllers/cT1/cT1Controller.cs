using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Training.Database;
using Web_Training.Models.mT1;
using System.Data.OleDb;

namespace Web_Training.Controllers.cT1
{
    public class cT1Controller : Controller
    {
        // GET: cT1
        public ActionResult Index()
        {
            return View("~/Views/vT1/vT1.cshtml");
        }


        public ActionResult Load_User_Status(string Employee_No, string User_Name_Eng, string User_Position, string Department)
        {
            

            return Json(JsonRequestBehavior.AllowGet);
        }



        public ActionResult Submit_Answer(string Employee_No,string R_Q1 , string R_Q2 , string R_Q3 , string R_Q4 , string R_Q5 , string Score_all)
        {

            return Json(JsonRequestBehavior.AllowGet);
        }




    }
}