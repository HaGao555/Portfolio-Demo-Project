using System;
using System.Collections.Generic;
using System.Text;
using Jose;
using Newtonsoft.Json;
using WEB_PU_APPLICATION.DTOs;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Services
{
    public class JwtManager
    {
        private static string SecretKey = System.Configuration.ConfigurationManager.AppSettings["JwtSecretKey"];

        // สร้าง token ใหม่
        private static long ToUnixTimeSeconds(DateTime dateTime)
        {
            DateTime unixStart = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long unixTimeStampInTicks = (dateTime.ToUniversalTime() - unixStart).Ticks;
            return unixTimeStampInTicks / TimeSpan.TicksPerSecond;
        }

        public static string GenerateToken(LoginRequest model, Employee EmployeeDetail, int expireMinutes = 480)
        {
            var payload = new Dictionary<string, object>
            {

            };

            var secretKeyBytes = Encoding.UTF8.GetBytes(SecretKey);

            string token = JWT.Encode(payload, secretKeyBytes, JwsAlgorithm.HS256);

            return token;
        }


        // blacklist
        // เก็บ jti กับวันหมดอายุของ token ที่ถูก blacklist
        private static readonly Dictionary<string, DateTime?> _blacklist = new Dictionary<string, DateTime?>();

        // เพิ่ม jti ลง blacklist พร้อมวันหมดอายุ (null = ไม่มีหมดอายุ)
        public static void AddToBlacklist(string jti, DateTime? expiry)
        {
            lock (_blacklist)
            {
                _blacklist[jti] = expiry;
            }
        }

        // ตรวจสอบว่า jti อยู่ใน blacklist และยังไม่หมดอายุหรือไม่
        public static bool IsBlacklisted(string jti)
        {
            lock (_blacklist)
            {
                if (_blacklist.TryGetValue(jti, out var expiry))
                {
                    if (expiry == null || expiry > DateTime.UtcNow)
                    {
                        return true;
                    }
                    else
                    {
                        _blacklist.Remove(jti);
                    }
                }
                return false;
            }
        }

        // ตรวจสอบ token
        public static bool IsTokenBlacklisted(string token)
        {
            var secretKey = System.Configuration.ConfigurationManager.AppSettings["JwtSecretKey"];
            var keyBytes = System.Text.Encoding.UTF8.GetBytes(secretKey);

            try
            {
                var payloadJson = JWT.Decode(token, keyBytes);
                var payloadData = JsonConvert.DeserializeObject<Dictionary<string, object>>(payloadJson);

                if (payloadData.ContainsKey("jti"))
                {
                    string jti = payloadData["jti"].ToString();

                    return JwtManager.IsBlacklisted(jti);
                }
            }
            catch
            {
                return true;
            }

            return true;
        }






    }
}
