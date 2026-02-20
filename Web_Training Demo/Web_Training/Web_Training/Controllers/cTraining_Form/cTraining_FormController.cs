using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Training.Database;
using Web_Training.Models.mTraining_Form;

namespace Web_Training.Controllers.cTraining_Form
{
    public class cTraining_FormController : Controller
    {
        // GET: cTraining_Form
        public ActionResult Index()
        {
            return View("~/Views/vTraining_Form/vTraining_Form.cshtml");
        }
    }
}