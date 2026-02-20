using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WEB_PU_APPLICATION.Models
{
    public class Master_Section
    {
        [Key]
        public string Section_Id { get; set; }

        public string Section_Short_Name { get; set; }
        public string Section_Full_Name { get; set; }
        public string Dept_Id { get; set; }
        public string status { get; set; }
        public string create_by { get; set; }
        public DateTime create_date { get; set; }
        public string update_by { get; set; }
        public DateTime update_date { get; set; }
    }
}