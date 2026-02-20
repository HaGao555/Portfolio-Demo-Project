using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Repository.Interface
{
    public interface IUserRepository
    {
        bool ExistsByUsername(string Username);
        bool ExistsByEmployeeNo(string EmployeeNo);
        bool ExistsByEmployeeNoInSystem(string EmployeeNo);
        void Create(User_System user);   
        bool RepoUpdateActivityLogin(string Username);
    }

}