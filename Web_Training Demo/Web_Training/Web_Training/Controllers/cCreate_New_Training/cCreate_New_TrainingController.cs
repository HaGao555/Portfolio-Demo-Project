using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Training.Database;
using Web_Training.Models.mCreate_New_Training;

namespace Web_Training.Controllers.cCreate_New_Training
{
    public class cCreate_New_TrainingController : Controller
    {
        // GET: cCreate_New_Training
        public ActionResult Index()
        {
            return View("~/Views/vCreate_New_Training/vCreate_New_Training.cshtml");
        }
    }
}