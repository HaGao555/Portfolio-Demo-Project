using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.DTOs;

namespace WEB_PU_APPLICATION.Repository.Interface
{
    public interface IUserService
    {
        bool IsUsernameTaken(string Username);
        bool IsEmployeeNoTaken(string EmployeeNo);
        void RegisterUser(RegisterRequest model);
        bool UpdateActivityLogin(LoginRequest model);
        bool IsEmployeeNoInSystem(string EmployeeNo);
        bool ValidateUserLogin(string Username, string Password);
    }
}