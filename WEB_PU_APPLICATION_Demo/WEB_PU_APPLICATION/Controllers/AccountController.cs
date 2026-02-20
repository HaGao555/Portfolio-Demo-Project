using Jose;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using WEB_PU_APPLICATION.DTOs;
using WEB_PU_APPLICATION.Repository.Implement;
using WEB_PU_APPLICATION.Repository.Interface;
using WEB_PU_APPLICATION.Services;

namespace WEB_PU_APPLICATION.Controllers
{
    public class AccountController : Controller
    {

        private readonly IUserService _UserService;
        private readonly UserService _userService;
        private readonly IUserRepository _userRepo;

        public AccountController()
        {
            var userRepo = new UserRepository();
            var userService = new UserService(userRepo);

            _userService = userService;
            _UserService = userService;

            _userRepo = userRepo;
        }

        public AccountController(IUserService userService, IUserRepository userRepo)
        {
            _UserService = userService;
            _userRepo = userRepo;
        }

        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Login(LoginRequest model)
        {
            return Json(new { success = true });
        }

        [HttpPost]
        public JsonResult Register(RegisterRequest model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                           .ToDictionary(
                               kvp => kvp.Key,
                               kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                           );

                return Json(new { success = false, errors });
            }

            if (_UserService.IsUsernameTaken(model.Username))
            {
                return Json(new { success = false, message = "ชื่อผู้ใช้ นี้ถูกใช้ไปแล้ว" });
            }

            if (_UserService.IsEmployeeNoTaken(model.EmployeeNo))
            {
                return Json(new { success = false, message = "รหัสพนักงาน นี้ถูกใช้ไปแล้ว" });
            }

            if (!_UserService.IsEmployeeNoInSystem(model.EmployeeNo))
            {
                return Json(new { success = false, message = "รหัสพนักงาน นี้ไม่มีในระบบ" });
            }

            _UserService.RegisterUser(model);

            return Json(new { success = true, message = "สร้างบัญชีใหม่สำเร็จ" });
        }

        [HttpPost]
        public JsonResult Logout()
        {
            var authHeader = Request.Headers["Authorization"];
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Json(new { success = false, message = "ไม่พบ Token" });

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var secretKey = Encoding.UTF8.GetBytes(System.Configuration.ConfigurationManager.AppSettings["JwtSecretKey"]);

            try
            {
                // Decode payload (ยังไม่ verify signature)
                var payloadJson = JWT.Decode(token, secretKey);
                var payloadData = JsonConvert.DeserializeObject<Dictionary<string, object>>(payloadJson);

                if (payloadData.ContainsKey("jti"))
                {
                    string jti = payloadData["jti"].ToString();

                    // ดึง exp วันหมดอายุ ถ้ามี
                    DateTime? expiry = null;
                    if (payloadData.ContainsKey("exp"))
                    {
                        long expUnix = Convert.ToInt64(payloadData["exp"]);
                        var epoch = new DateTime(1970, 1, 1, 0, 0, 0, System.DateTimeKind.Utc);
                        expiry = epoch.AddSeconds(expUnix);
                    }

                    // เพิ่มลง blacklist service (เขียนเอง)
                    JwtManager.AddToBlacklist(jti, expiry);
                }
                else
                {
                    return Json(new { success = false, message = "Token ไม่มี jti" });
                }

                return Json(new { success = true, message = "ออกจากระบบสำเร็จ" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


    }
}