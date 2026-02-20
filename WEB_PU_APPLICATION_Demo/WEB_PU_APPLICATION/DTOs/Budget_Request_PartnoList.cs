using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.DTOs
{
    public class Budget_Request_PartnoList
    {
        public string PartNo { get; set; }
        public int Budget { get; set; }
        public DateTime CoverDate { get; set; }
    }
}