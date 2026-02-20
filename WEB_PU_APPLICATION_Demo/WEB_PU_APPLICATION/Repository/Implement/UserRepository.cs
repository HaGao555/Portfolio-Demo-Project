using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.Models;
using WEB_PU_APPLICATION.Repository.Interface;
using WEB_PU_APPLICATION.Infrastructure;

namespace WEB_PU_APPLICATION.Repository.Implement
{
    public class UserRepository : IUserRepository
    {
        private readonly DB_WEB_PU _WEB_PU;
        private readonly DB_NEC_Organization _NEC_Organization;

        public UserRepository(DB_WEB_PU dB_WEB_PU, DB_NEC_Organization dB_NEC_Organization)
        {
            _WEB_PU = dB_WEB_PU;
            _NEC_Organization = dB_NEC_Organization;
        }

        public UserRepository()
        {

        }

        public bool ExistsByUsername(string Username)
        {
            return false;
        }

        public bool ExistsByEmployeeNo(string EmployeeNo)
        {
            return false;
        }

        public bool ExistsByEmployeeNoInSystem(string EmployeeNo)
        {
            return false;
        }

        public void Create(User_System user)
        {

        }

        public bool RepoUpdateActivityLogin(string Username)
        {
            return false;
        }

        public string GetUserIP()
        {
            string ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length > 0)
                {
                    ipAddress = addresses[0].Trim();
                }
            }
            else
            {
                ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }

            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = HttpContext.Current.Request.UserHostAddress;
            }

            if (ipAddress == "::1")
            {
                ipAddress = "127.0.0.1";
            }

            return ipAddress;
        }






    }

}