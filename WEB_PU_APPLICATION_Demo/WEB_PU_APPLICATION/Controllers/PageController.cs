using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace WEB_PU_APPLICATION.Controllers
{

    public class PageController : Controller
    {
        // GET: Page
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Redirect_Home()
        {
            ViewBag.TitlePage = "หน้าหลัก";
            return View("~/Views/Page/HomeView.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Report()
        {
            ViewBag.TitlePage = "รายงาน";
            return View("~/Views/Page/ReportView.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Login()
        {
            ViewBag.TitlePage = "เข้าสู่ระบบ";
            return View("~/Views/Page/LoginView.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Personal_Information()
        {
            ViewBag.TitlePage = "ข้อมูลส่วนตัว";
            return View("~/Views/Page/PersonalInformationView.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Budget_Request_Report()
        {
            ViewBag.TitlePage = "Budget Request Report";
            return View("~/Views/Report/Budget_Request_Report_View.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Inventory_Budget_Report()
        {
            ViewBag.TitlePage = "Inventory & Budget Report";
            return View("~/Views/Report/Inventory_Budget_Report_View.cshtml");
        }

        [HttpGet]
        public ActionResult Redirect_Upload()
        {
            ViewBag.TitlePage = "อัพโหลดข้อมูล";
            return View("~/Views/Page/UploadDataView.cshtml");
        }

    }
}