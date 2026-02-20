using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace WEB_PU_APPLICATION.Services
{
    public class ReadCSV
    {

        public List<QDemandFData> Read(HttpPostedFileBase file)
        {
            using (var reader = new StreamReader(file.InputStream))
            using (var csv = new CsvReader(reader, true))
            {
                csv.Configuration.PrepareHeaderForMatch = (header, index) =>
                    Regex.Replace(header, @"\s*\(.*?\)", "").Trim();

                csv.Configuration.MissingFieldFound = null;
                csv.Configuration.HeaderValidated = null;
                csv.Configuration.BadDataFound = null;

                csv.Configuration.RegisterClassMap<QDFMap>();
                csv.Configuration.CultureInfo = new CultureInfo("th-TH");

                var records = new List<QDemandFData>();

                while (csv.Read())
                {
                    try
                    {
                        var record = csv.GetRecord<QDemandFData>();
                        records.Add(record);
                    }
                    catch (Exception ex)
                    {
                        var row = csv.Context.Row;
                        var raw = string.Join(",", csv.Context.Record);

                        throw new Exception(
                            $"Error at row {row}\nRaw: {raw}\nMessage: {ex.Message}"
                        );
                    }
                }

                return records;
            }
        }


    }
}