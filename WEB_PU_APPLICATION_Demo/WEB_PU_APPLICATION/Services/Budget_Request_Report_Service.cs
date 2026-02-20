using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.DTOs;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Services
{
    public class Budget_Request_Report_Service
    {

        private readonly string _connectionString;

        public Budget_Request_Report_Service(string connectionString)
        {
            _connectionString = connectionString;
        }

    }
}