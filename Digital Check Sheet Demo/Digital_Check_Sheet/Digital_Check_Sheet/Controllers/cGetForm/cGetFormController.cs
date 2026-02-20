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
using Digital_Check_Sheet.Models.mGetForm;
//using System.Text;

namespace Digital_Check_Sheet.Controllers.cGetForm
{
    public class cGetFormController : Controller
    {

        public ActionResult Index()
        {
            //string user_pass, string user_detail
            //JavaScriptSerializer serializer = new JavaScriptSerializer();

            //// Deserialize the JSON strings back to lists
            //List<UserPassType> userPassList = serializer.Deserialize<List<UserPassType>>(user_pass);
            //List<UserDetailType> userDetailList = serializer.Deserialize<List<UserDetailType>>(user_detail);

            //// Pass the lists to the view if needed
            //ViewBag.UserPassList = userPassList;
            //ViewBag.UserDetailList = userDetailList;

            return View("~/Views/vGetForm/vGetForm.cshtml");
        }

        public ActionResult IndexII()
        {
            return View("~/Views/vGetForm/vGetForm.cshtml");
        }

    }
}