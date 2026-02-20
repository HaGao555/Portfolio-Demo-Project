using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WEB_PU_APPLICATION.Models
{
    public class User_System
    {
        [Key]
        public string EmpId { get; set; }

        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public int Iterations { get; set; }
        public string PrefixEN { get; set; }
        public string NameEN { get; set; }
        public string LastNameEN { get; set; }
        public string PrefixTH { get; set; }
        public string NameTH { get; set; }
        public string LastNameTH { get; set; }
        public string Email { get; set; }
        public string PositionID { get; set; }
        public string SectionID { get; set; }
        public string DepartmentID { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime LastLogin { get; set; }
        public string IPAddress { get; set; }
        public bool IsActive { get; set; }
    }








}