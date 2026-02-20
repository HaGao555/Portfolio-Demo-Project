using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Infrastructure
{
    public class DB_NEC_Organization : DbContext
    {
        public DB_NEC_Organization() : base("name=") { }

    }
}