using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Web.Mvc;
using Jose;

namespace WEB_PU_APPLICATION.Controllers
{

    public class AuthController : Controller
    {
        [HttpGet]
        public JsonResult ValidateToken()
        {
            string authHeader = Request.Headers["Authorization"];

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return Json(new { success = false, message = "Token not found" }, JsonRequestBehavior.AllowGet);
            }

            string tokenString = authHeader.Substring("Bearer ".Length).Trim();

            try
            {
                var secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];
                var keyBytes = Encoding.UTF8.GetBytes(secretKey);

                // Decode แล้วไม่ verify signature
                string payloadJson = JWT.Decode(tokenString, keyBytes);

                // แปลง payload เป็น Dictionary
                var payloadData = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(payloadJson);

                // ตรวจสอบ exp
                if (payloadData.ContainsKey("exp"))
                {
                    long expUnix = Convert.ToInt64(payloadData["exp"]);
                    DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    DateTime expTime = epoch.AddSeconds(expUnix);

                    if (DateTime.UtcNow > expTime)
                    {
                        throw new Exception("Token expired");
                    }
                }


                return Json(new { success = true, payload = payloadData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
