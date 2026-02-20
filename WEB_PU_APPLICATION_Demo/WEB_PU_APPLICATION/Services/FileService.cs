using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.DTOs;
using WEB_PU_APPLICATION.Models;

namespace WEB_PU_APPLICATION.Services
{
    public class FileService
    {
        private readonly string _connectionString;
        private object _WEB_PU;

        public FileService(string connectionString)
        {
            _connectionString = connectionString;
        }

       
    }

}