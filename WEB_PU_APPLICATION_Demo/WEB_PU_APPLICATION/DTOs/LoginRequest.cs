using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WEB_PU_APPLICATION.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "ไม่ได้ระบุชื่อผู้ใช้")]
        public string Username { get; set; }

        [Required(ErrorMessage = "ไม่ได้ระบุรหัสผ่าน")]
        public string Password { get; set; }
    }
}