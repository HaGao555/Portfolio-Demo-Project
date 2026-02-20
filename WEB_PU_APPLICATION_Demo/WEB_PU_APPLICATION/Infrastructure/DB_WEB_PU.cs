using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Infrastructure
{
    public class DB_WEB_PU : DbContext
    {
        public DB_WEB_PU() : base("name=") { }


    }


}