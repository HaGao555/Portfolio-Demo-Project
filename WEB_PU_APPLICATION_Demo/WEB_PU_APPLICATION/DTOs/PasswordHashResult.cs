using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.DTOs
{
    public class PasswordHashResult
    {
        public string Hash { get; set; }
        public string Salt { get; set; }
        public int Iterations { get; set; }
    }
}