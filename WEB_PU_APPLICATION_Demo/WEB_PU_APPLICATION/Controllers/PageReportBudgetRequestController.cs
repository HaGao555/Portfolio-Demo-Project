using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using WEB_PU_APPLICATION.DTOs;
using System.Text.RegularExpressions;
using System.Data.OleDb;
using System.Configuration;
using WEB_PU_APPLICATION.Models;
using System.Data.SqlClient;
using Newtonsoft.Json;
using System.Globalization;
using System.Security.Cryptography;
using WEB_PU_APPLICATION.Services;
using System.Security.Claims;
using System.Text;
using Jose;
using WEB_PU_APPLICATION.Infrastructure;
using WEB_PU_APPLICATION.Repository.Interface;
using System.IO.Compression;

namespace WEB_PU_APPLICATION.Controllers
{
    public class PageReportBudgetRequestController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Read_Budget_Request(HttpPostedFileBase file,
    string start_month, int cover_month, string save_status, string load_status,
    string new_file_name, int file_revision, string file_note)
        {
            if (file == null || file.ContentLength == 0)
                return Json(new { success = false, message = "ไม่พบไฟล์แนบ" });

            try
            {
                string authHeader = Request.Headers["Authorization"];

                if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
                {
                    return Json(new { success = false, message = "Token not found" }, JsonRequestBehavior.AllowGet);
                }

                string tokenString = authHeader.Substring("Bearer ".Length).Trim();

                var secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];
                var keyBytes = Encoding.UTF8.GetBytes(secretKey);

                // Decode แล้วไม่ verify signature
                string payloadJson = JWT.Decode(tokenString, keyBytes);

                // แปลง payload เป็น Dictionary
                var payloadData = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(payloadJson);

                // 1️⃣ อ่าน Excel
                List<Budget_Request_Response> DataList = new List<Budget_Request_Response>();
                //using (var package = new OfficeOpenXml.ExcelPackage(file.InputStream))
                using (var package = new ExcelPackage(file.InputStream))
                {
                    var sheetNames = package.Workbook.Worksheets.Select(w => w.Name).ToList();
                    if (!sheetNames.Contains("Plan"))
                        return Json(new { success = false, message = "ไม่พบชีต Plan ในไฟล์" });

                    ExcelWorksheet worksheet = package.Workbook.Worksheets["Plan"];

                    int startRow = 3, startCol = 3;
                    int startRowHeader = 2, startColHeader = 9;
                    int lopset = 3;

                    List<Vendor_cycle> Vendor_cycle = GetVendorCycle();

                    for (int row = startRow; row <= worksheet.Dimension.End.Row; row += 15)
                    {
                        List<DateHeaderCover> DateHeaderCover = new List<DateHeaderCover>();
                        for (int col = startColHeader; col <= worksheet.Dimension.End.Column; col++)
                        {
                            var CoverDateHeader = worksheet.Cells[startRowHeader, col].Text;
                            var CoverLOPHeader = worksheet.Cells[startRowHeader + lopset, col].Text;
                            if (!string.IsNullOrEmpty(CoverLOPHeader))
                                CoverLOPHeader = Regex.Replace(CoverLOPHeader, "[A-Za-z]", "").Trim();

                            DateTime parsedDate;
                            string[] formats = { "yyyy/MM/dd", "dd/MM/yyyy", "MM/dd/yyyy", "dd/MMM/yyyy",
                                         "yyyy-MM-dd", "dd-MM-yyyy", "MM-dd-yyyy", "dd-MMM-yyyy",
                                         "yyyy/M/d", "d/M/yyyy", "M/d/yyyy", "d/MMM/yyyy",
                                         "yyyy-M-d", "d-M-yyyy", "M-d-yyyy", "d-MMM-yyyy","d/MMM/yy","d-MMM-yy" };

                            if (DateTime.TryParseExact(CoverDateHeader, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                            {
                                DateHeaderCover.Add(new DateHeaderCover
                                {
                                    dateheader = parsedDate.ToString("yyyy-MM-dd"),
                                    LOP = CoverLOPHeader
                                });
                            }
                        }

                        var partno = worksheet.Cells[row, startCol].Text;
                        if (string.IsNullOrWhiteSpace(partno)) break;

                        var description = worksheet.Cells[row, startCol + 1].Text;
                        var spec_no = worksheet.Cells[row, startCol + 2].Text;
                        string vendor = worksheet.Cells[row + 10, startCol + 1].Text;
                        SplitVendor(vendor, out string vendorCode, out string vendorName);

                        var matched = Vendor_cycle.FirstOrDefault(v => v.VENDOR_NO == vendorCode);
                        string cycle = matched?.Cycle ?? "";
                        string pattern = matched?.Pattern ?? "";

                        string status = ((cycle == "5-1-1" || cycle == "") && pattern == "") ? "Non OCK" : "OCK";


                        string[] CoverDate;
                        GetCoverDate(cycle, pattern, start_month, cover_month, out CoverDate);

                        if (status == "Non OCK")
                        {
                           
                        }

                        string Mul_qty = worksheet.Cells[row + 7, startCol + 1].Text;

                        Dictionary<string, string> dateLopMap = DateHeaderCover.GroupBy(x => x.dateheader)
                            .ToDictionary(g => g.Key, g => g.First().LOP);

                        List<CoverLOP> tempList = new List<CoverLOP>();
                        if (CoverDate != null && CoverDate.Length > 0)
                        {
                            foreach (var C_date in CoverDate)
                            {
                                if (dateLopMap.TryGetValue(C_date, out string lopValue))
                                {
                                    int newlop = Convert.ToInt32(lopValue);
                                    newlop = (newlop > 0) ? 0 : newlop * -1;
                                    int Mul_qty_INT = Convert.ToInt32(Mul_qty);
                                    int results = (int)Math.Ceiling((double)newlop / Mul_qty_INT) * Mul_qty_INT;
                                    tempList.Add(new CoverLOP { cover_date = C_date, LOP = results.ToString() });
                                }
                                else tempList.Add(new CoverLOP { cover_date = C_date, LOP = "0" });
                            }
                        }

                        DataList.Add(new Budget_Request_Response
                        {
                            Status = status,
                            Part_No = partno,
                            Description = description,
                            Cycle = cycle,
                            Detail = pattern,
                            Cover = CoverDate,
                            CoverLOP = tempList,
                            Vendor_Code = vendorCode,
                            Vendor_Name = vendorName,
                            Spec_no = spec_no
                        });

                        lopset += 15;
                    }
                }

                var json = JsonConvert.SerializeObject(DataList);
                string base64String;

                using (var outStream = new MemoryStream())
                {
                    using (var gzip = new GZipStream(outStream, CompressionMode.Compress))
                    using (var writer = new StreamWriter(gzip))
                    {
                        writer.Write(json);
                    } // writer และ gzip จะถูก Dispose ที่นี่

                    // ต้องอยู่ภายใน scope ของ outStream
                    byte[] compressed = outStream.ToArray();
                    base64String = Convert.ToBase64String(compressed);
                }

                FilesReport fileModel = null;
                if (save_status == "Y")
                {

                    var UUID = Guid.NewGuid();

                    // 2️⃣ บันทึกไฟล์เข้ารหัสไป UNC Path
                    string networkPath = @"";
                    if (!Directory.Exists(networkPath)) Directory.CreateDirectory(networkPath);

                    var result = FileEncrypt.EncryptAndSave(file, networkPath);

                    // 3️⃣ บันทึก metadata ลง DB
                    fileModel = new FilesReport
                    {
                        FileId = UUID,
                        OriginalName = file.FileName,
                        File_Name = new_file_name,
                        File_Type = Path.GetExtension(file.FileName).Replace(".", ""),
                        File_TypeOfUse = "Original_Budget_Request",
                        Revision = file_revision,
                        StoragePath = result.FullPath,
                        WrappedKey = result.WrappedKey,
                        IV = result.IV,
                        Hmac = null,
                        Sha256Hash = result.Sha256,
                        ContentType = file.ContentType,
                        Size = file.ContentLength,
                        CreatedBy = payloadData.ContainsKey("name") ? payloadData["name"].ToString() : null,
                        Notes = file_note,
                        CreatedAt = DateTime.Now
                    };

                    return Json(new { success = true, DataList = base64String, FileInfo = new { fileModel.OriginalName, fileModel.StoragePath, fileModel.FileId } });

                }
                else
                {
                    return Json(new { success = true, DataList = base64String });
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Export_Budget_Request(HttpPostedFileBase file, string DataList, string ListVendorSelected, string start_month,int cover_month , string Exchange_Rate, string Exchange_Type)
        {
            if (file == null || file.ContentLength == 0)
                return new HttpStatusCodeResult(400, "ไม่พบไฟล์แนบ");

            try
            {
                // Deserialize DataList
                List<Budget_Request_Request> modelList = JsonConvert.DeserializeObject<List<Budget_Request_Request>>(DataList);
                List<ListVendorSelectedModel> ListVendorSelect = JsonConvert.DeserializeObject<List<ListVendorSelectedModel>>(ListVendorSelected);

                using (var package = new ExcelPackage(file.InputStream))
                {
                    var worksheet1 = package.Workbook.Worksheets["Plan"];
                    if (worksheet1 == null) throw new Exception("ไม่พบชีต Plan");

                    var worksheet2 = package.Workbook.Worksheets["Order"];
                    if (worksheet2 == null) throw new Exception("ไม่พบชีต Order");

                    Dictionary<int, Budget_Request_PartnoList> PartnoList = new Dictionary<int, Budget_Request_PartnoList>();
                    CreateSheetPlan(worksheet1, modelList, ListVendorSelect, start_month, cover_month, out PartnoList);

                    CreateSheetOrder(worksheet2, modelList, ListVendorSelect,start_month, cover_month , PartnoList , Exchange_Rate, Exchange_Type);


                    // สร้าง MemoryStream ส่งกลับ
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    string fileName = Path.GetFileName(file.FileName).Replace(".xlsm", ".xlsx");
                    string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    return File(stream, contentType, fileName);
                }
            }
            catch (Exception ex)
            {
                //return new HttpStatusCodeResult(500, ex.Message);
                Response.StatusCode = 500;
                return Content(ex.Message);

            }
        }

        public void CreateSheetPlan(ExcelWorksheet  worksheet , List<Budget_Request_Request> modelList, List<ListVendorSelectedModel>  ListVendorSelect, string start_month,int cover_month , out Dictionary<int, Budget_Request_PartnoList> PartnoList) {

            worksheet.InsertRow(1, 1);
            PartnoList = new Dictionary<int, Budget_Request_PartnoList>();
            // Set Header Cell
            //worksheet.Cells[3, 129].Value = "P/N";
            //worksheet.Cells[3, 130].Value = "VDR";
            //worksheet.Cells[3, 131].Value = "Description";
            //worksheet.Cells[3, 132].Value = "CYCLE";
            //worksheet.Cells[3, 133].Value = "Del.Pattern";

            worksheet.Cells[3, 129].Value = "P/N";
            worksheet.Cells[3, 130].Value = "Description";
            worksheet.Cells[3, 131].Value = "Spec No.";
            worksheet.Cells[3, 132].Value = "VDR";
            worksheet.Cells[3, 133].Value = "CYCLE";
            worksheet.Cells[3, 134].Value = "Del.Pattern";


            DateTime baseDate = DateTime.Parse(start_month);
            int endColumCover = 134;
            for (int i = 1; i <= cover_month; i++)
            {
                DateTime targetDate = baseDate.AddMonths(i - 1);
                string text_month = targetDate.ToString("MMM");

                worksheet.Cells[3, endColumCover + i].Value = $"Cover ({text_month})";
            }

            endColumCover = 134 + cover_month;

            int endColumBudget = endColumCover;
            for (int i = 1; i <= cover_month; i++)
            {
                DateTime targetDate = baseDate.AddMonths(i - 1);
                string text_month = targetDate.ToString("MMM");
                string texthead_month = targetDate.ToString("MMM/yy");

                // ใส่ค่า row 3
                worksheet.Cells[3, endColumBudget + 1].Value = "SHORT (LOP)";
                worksheet.Cells[3, endColumBudget + 2].Value = "SHORT (LOP+)";
                worksheet.Cells[3, endColumBudget + 3].Value = "BUDGET (MOQ)";
                worksheet.Cells[3, endColumBudget + 4].Value = $"Bal.{text_month}";

                // --- Background (Row 2 + Row 3) ---
                var bgRange = worksheet.Cells[2, endColumBudget + 1, 3, endColumBudget + 4];
                bgRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                bgRange.Style.Fill.BackgroundColor.SetColor(GetRandomPastelColor());

                // --- Header Row 2 ---
                var headerRange = worksheet.Cells[2, endColumBudget + 1, 2, endColumBudget + 4];

                if (!headerRange.Merge)
                {
                    headerRange.Value = texthead_month;
                    headerRange.Merge = true;
                }

                // จัดให้อยู่กลาง
                headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                headerRange.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                headerRange.Style.Font.Bold = true;

                endColumBudget += 4;

            }

            worksheet.Cells[3, 129, 3, endColumBudget].Style.Font.Bold = true;
            worksheet.Cells[3, 129, 3, endColumBudget].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Left;
            worksheet.Cells[3, 129, 3, endColumBudget].AutoFitColumns();
            worksheet.Cells[3, 129, 3, endColumBudget].AutoFilter = true;
            worksheet.View.FreezePanes(4, 1);

            // Set Header Cell

            // Set Detail Cell

            int startRow = 4;
            int startColum = 129;

            // เก็บ list colum วันที่
            int startCol = 9;
            int endCol = 128;
            var columnDateDict = new Dictionary<int, string>();
            for (int col = startCol; col <= endCol; col++)
            {
                columnDateDict[col] = worksheet.Cells[3, col].Text;
            }

            var rowsToDelete = new List<int>();
            if (modelList.Count > 0)
            {
 
                string PartNoForListDic = "";
                int BudgetForListDic = 0;
                DateTime CoverDateForListDic = DateTime.Now;

                int addRow = 0;
                for (int i = 0; i < modelList.Count; i++)
                {
                    int CurrentRow = startRow + addRow;

                    PartNoForListDic = modelList[i].Part_No;

                    if (ListVendorSelect != null &&
                        ListVendorSelect.Count > 0 &&
                        !ListVendorSelect.Any(v => v != null && v.Vendor_Code == modelList[i].Vendor_Code))
                    {
                        rowsToDelete.Add(CurrentRow);
                        //continue;
                    }


                    worksheet.Cells[CurrentRow, startColum].Value = modelList[i].Part_No;
                    worksheet.Cells[CurrentRow, startColum + 1].Value = modelList[i].Description;
                    worksheet.Cells[CurrentRow, startColum + 2].Value = modelList[i].Spec_no;
                    worksheet.Cells[CurrentRow, startColum + 3].Value = modelList[i].Vendor_Code + " [" + modelList[i].Vendor_Name + "] ";
                    worksheet.Cells[CurrentRow, startColum + 4].Value = modelList[i].Cycle;
                    worksheet.Cells[CurrentRow, startColum + 5].Value = modelList[i].Detail;

                    
                    int addCol = 0;
                    for (int j = 1; j <= cover_month; j++)
                    {
                        DateTime DatecoverDate = DateTime.Parse(modelList[i].CoverLOP[j - 1].cover_date);
                        string CoverDate = DateTime.Parse(modelList[i].CoverLOP[j - 1].cover_date).ToString("d-MMM-yy");

                        CoverDateForListDic = DateTime.Parse(modelList[i].CoverLOP[j - 1].cover_date);

                        var cell = worksheet.Cells[CurrentRow, startColum + 5 + j];
                        cell.Value = CoverDate;
                        // ใส่สีตามวัน
                        cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        cell.Style.Fill.BackgroundColor.SetColor(GetColorday(DatecoverDate));

                        var matchDate = columnDateDict.FirstOrDefault(x => x.Value == CoverDate);
                        int currentcol = startColum + 6 + cover_month + addCol;

                        int matchCol = matchDate.Key;
                        string colLetterLOT = GetExcelColumnName(matchCol);
                        int LOT = CurrentRow + 2;

                        string currentcolLetter = GetExcelColumnName(currentcol);

                        int lastRow = worksheet.Dimension.End.Row;
                        var cellTotal = worksheet.Cells[1, currentcol + 2];
                        cellTotal.Formula = $"=SUBTOTAL(9,{GetExcelColumnName(currentcol + 2)}{4}:{GetExcelColumnName(currentcol + 2)}{lastRow})";
                        cellTotal.Style.Numberformat.Format = "#,##0";

                        //if (LOT < 1 || LOT > worksheet.Dimension.End.Row ||
                        //    matchCol < 1 || matchCol > worksheet.Dimension.End.Column)
                        //{
                        //    throw new Exception("ไม่พบวันที่ครอบคลุมในเอกสาร");
                        //}
                        var cellLOP = worksheet.Cells[LOT, matchCol];
                        
                        var cellLOPplus = worksheet.Cells[CurrentRow, currentcol + 1];
                        var cellBudget = worksheet.Cells[CurrentRow, currentcol + 2];

                        int VALLOP = 0;
                        if (cellLOP.Value != null && int.TryParse(cellLOP.Value.ToString(), out int tempLOP))
                        {
                            VALLOP = tempLOP;
                        }

                        int VALLOP_PLUS = (VALLOP < 0) ? VALLOP * -1 : 0;

                        var cellMul_qty = worksheet.Cells[CurrentRow + 7, 4];
                        int Mul_qty = 0;
                        if (cellMul_qty.Value != null && int.TryParse(cellMul_qty.Value.ToString(), out int tempMul_qty))
                        {
                            Mul_qty = tempMul_qty;
                        }

                        if (j == 1)
                        {
                            if (!string.IsNullOrEmpty(matchDate.Value))
                            {

                                worksheet.Cells[CurrentRow, currentcol].Formula = $"={colLetterLOT}{LOT}";
                                cellLOPplus.Formula = $"=IF({currentcolLetter}{CurrentRow}<0,{currentcolLetter}{CurrentRow}*-1,0)";
                                cellBudget.Formula = modelList[i].CoverLOP[j - 1].LOP; //$"=ROUNDUP({GetExcelColumnName(currentcol + 1)}{CurrentRow}/{GetExcelColumnName(4)}{CurrentRow + 7},0)*{GetExcelColumnName(4)}{CurrentRow + 7}";
                                worksheet.Cells[CurrentRow, currentcol + 3].Formula = $"={GetExcelColumnName(currentcol)}{CurrentRow}+{GetExcelColumnName(currentcol + 2)}{CurrentRow}";
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(matchDate.Value))
                            {
                                worksheet.Cells[CurrentRow, currentcol].Formula = $"={colLetterLOT}{LOT}";
                                cellLOPplus.Formula = $"=IF({currentcolLetter}{CurrentRow}<0,{currentcolLetter}{CurrentRow}*-1,0)";
                                cellBudget.Formula = modelList[i].CoverLOP[j - 1].LOP; //$"=ROUNDUP({GetExcelColumnName(currentcol + 1)}{CurrentRow}/{GetExcelColumnName(4)}{CurrentRow + 7},0)*{GetExcelColumnName(4)}{CurrentRow + 7}";
                                worksheet.Cells[CurrentRow, currentcol + 3].Formula = $"={GetExcelColumnName(currentcol)}{CurrentRow}+{GetExcelColumnName(currentcol + 2 - 4)}{CurrentRow}";
                            }
                        }
      
                        cellBudget.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        cellBudget.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(255, 255, 255, 204));
                        cellBudget.Style.Numberformat.Format = "#,##0";

                        BudgetForListDic = (int)(Math.Ceiling((double)VALLOP_PLUS / Mul_qty) * Mul_qty);

                        if (ListVendorSelect != null &&
                        ListVendorSelect.Count > 0 &&
                        ListVendorSelect.Any(v => v != null && v.Vendor_Code == modelList[i].Vendor_Code))
                        {
                            PartnoList[PartnoList.Count] = new Budget_Request_PartnoList
                            {
                                PartNo = PartNoForListDic,
                                Budget = Convert.ToInt32(modelList[i].CoverLOP[j - 1].LOP), //BudgetForListDic,
                                CoverDate = CoverDateForListDic
                            };
                        }
                        else
                        {
                            PartnoList[PartnoList.Count] = new Budget_Request_PartnoList
                            {
                                PartNo = PartNoForListDic,
                                Budget = Convert.ToInt32(modelList[i].CoverLOP[j - 1].LOP), //BudgetForListDic,
                                CoverDate = CoverDateForListDic
                            };
                        }

                        addCol += 4;
                    }

                    addRow += 15;
                }

                foreach (var row in rowsToDelete)
                {
                    int start = row;

                    for (int r = start; r <= start + 14; r++)
                    {
                        worksheet.Row(r).Hidden = true;
                    }
                }

            }

            // Set Detail Cell

        }

        public void CreateSheetOrder(ExcelWorksheet worksheet, List<Budget_Request_Request> modelList, List<ListVendorSelectedModel> ListVendorSelect, string start_month, int cover_month , Dictionary<int, Budget_Request_PartnoList> PartnoList, string Exchange_Rate, string Exchange_Type)
        {
            DateTime baseDate = DateTime.Parse(start_month);

            worksheet.InsertRow(1, 1);
            worksheet.View.FreezePanes(1, 2);

            // Set Header Cell
            // Header Set 1

            worksheet.Cells[3, 50].Value = "PO-Line";
            worksheet.Cells[3, 51].Value = "Bal. PO";
            worksheet.Cells[3, 52].Value = "PO Outstanding";
            worksheet.Cells[3, 53].Value = "xx";
            worksheet.Cells[3, 54].Value = "Sort";

            worksheet.Cells[2, 51].Formula = $"=SUBTOTAL(9,AY{4}:AY{worksheet.Dimension.End.Row})";
            worksheet.Cells[2, 51].Style.Numberformat.Format = "#,##0";

            worksheet.Cells[3, 50, 3, 54].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
            worksheet.Cells[3, 50, 3, 54].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[3, 50, 3, 54].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C4C4C4"));
            worksheet.Cells[3, 50, 3, 54].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 50, 3, 54].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 50, 3, 54].Style.Border.Left.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 50, 3, 54].Style.Border.Right.Style = ExcelBorderStyle.Thin;

            // Header Target Shortage

            int startCol_TargetShortage = 55;
            int startRow_TargetShortage = 3;

            for (int i = 1; i <= cover_month; i++)
            {
                DateTime targetDate = baseDate.AddMonths(i - 1);
                string text_month = targetDate.ToString("MMM");

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage, startRow_TargetShortage, startCol_TargetShortage + 7].Style.Fill.PatternType = ExcelFillStyle.Solid;

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage].Value = $"Target Shortage M({text_month})";

                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_TargetShortage)}{4}:{GetExcelColumnName(startCol_TargetShortage)}{worksheet.Dimension.End.Row})";
                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage].Style.Numberformat.Format = "#,##0";

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 1].Value = $"Shortage M({text_month})";   
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 2].Value = $"Accumurate M({text_month})";
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 3].Value = $"Require qty M({text_month})";
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 4].Value = $"Balance M({text_month})";
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 5].Value = $"Mode M({text_month})";

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 6].Value = $"Request Budget M({text_month})";
                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage + 6].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_TargetShortage + 6)}{4}:{GetExcelColumnName(startCol_TargetShortage + 6)}{worksheet.Dimension.End.Row})";
                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage + 6].Style.Numberformat.Format = "#,##0";

                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 7].Value = $"Request Postpone M({text_month})";
                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage + 7].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_TargetShortage + 7)}{4}:{GetExcelColumnName(startCol_TargetShortage + 7)}{worksheet.Dimension.End.Row})";
                worksheet.Cells[startRow_TargetShortage - 1, startCol_TargetShortage + 7].Style.Numberformat.Format = "#,##0";


                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 1, startRow_TargetShortage, startCol_TargetShortage + 7].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));
                worksheet.Cells[startRow_TargetShortage, startCol_TargetShortage + 1, startRow_TargetShortage, startCol_TargetShortage + 7].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));

                startCol_TargetShortage += 8;
            }

            // Header Invoice Information

            int startCol_InvoiceInformation = 55 + (cover_month * 8);
            int startRow_InvoiceInformation = 3;

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation, startRow_InvoiceInformation, startCol_InvoiceInformation + 8].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2, startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 6].Style.Fill.PatternType = ExcelFillStyle.Solid;

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation, startRow_InvoiceInformation, startCol_InvoiceInformation + 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation, startRow_InvoiceInformation, startCol_InvoiceInformation + 3].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 4, startRow_InvoiceInformation, startCol_InvoiceInformation + 6].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 4, startRow_InvoiceInformation, startCol_InvoiceInformation + 6].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#002060"));
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 7, startRow_InvoiceInformation, startCol_InvoiceInformation + 8].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFC000"));
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 7, startRow_InvoiceInformation, startCol_InvoiceInformation + 8].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation].Value = "Total Intransit";

            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 1].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_InvoiceInformation + 1)}{4}:{GetExcelColumnName(startCol_InvoiceInformation + 1)}{worksheet.Dimension.End.Row})";
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 1].Style.Numberformat.Format = "#,##0";
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 1].Value = "Total Rejected Qty";

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 2].Value = "In-transit Qty";
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 3].Value = "Reject Qty";
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 4].Value = "FOB Qty";
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 5].Value = "Invoice no.";
            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 6].Value = "FOB Date";

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 7].Value = "Remain PO Balance Qty";

            worksheet.Cells[startRow_InvoiceInformation - 2, startCol_InvoiceInformation + 8].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_InvoiceInformation + 8)}{4}:{GetExcelColumnName(startCol_InvoiceInformation + 8)}{worksheet.Dimension.End.Row})";
            worksheet.Cells[startRow_InvoiceInformation - 2, startCol_InvoiceInformation + 8].Style.Numberformat.Format = "#,##0";

            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 7].Value = $"{Exchange_Type}";
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 7].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 8].Value = $"{Exchange_Rate}";
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 8].Style.Numberformat.Format = "#,##0.00";
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 8].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

            worksheet.Cells[startRow_InvoiceInformation, startCol_InvoiceInformation + 8].Value = "Remain PO Balance Amt";

            worksheet.Cells[startRow_InvoiceInformation - 2, startCol_InvoiceInformation + 2].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_InvoiceInformation + 2)}{4}:{GetExcelColumnName(startCol_InvoiceInformation + 2)}{worksheet.Dimension.End.Row})";
            worksheet.Cells[startRow_InvoiceInformation - 2, startCol_InvoiceInformation + 2].Style.Numberformat.Format = "#,##0";

            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2].Value = "Invoice Information";
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            worksheet.Cells[startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 2, startRow_InvoiceInformation - 1, startCol_InvoiceInformation + 6].Merge = true;

            // Header Budget

            int startCol_Budget = 55 + 9 + (cover_month * 8) ;
            int startRow_Budget = 3;

            for (int i = 1; i <= cover_month; i++)
            {
                DateTime targetDate = baseDate.AddMonths(i - 1);
                string text_month = targetDate.ToString("MMM");

                worksheet.Cells[startRow_Budget - 1, startCol_Budget, startRow_Budget, startCol_Budget + 6].Style.Fill.PatternType = ExcelFillStyle.Solid;

                worksheet.Cells[startRow_Budget, startCol_Budget].Value = $"PO Balance Mode [{text_month}]";
                worksheet.Cells[startRow_Budget, startCol_Budget].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
                worksheet.Cells[startRow_Budget, startCol_Budget].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 1].Value = $"REQ Qty [{text_month}]";
                worksheet.Cells[startRow_Budget, startCol_Budget + 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 1].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 2].Value = $"Postpone Qty [{text_month}]";
                worksheet.Cells[startRow_Budget, startCol_Budget + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 3].Value = $"Budget Request [{text_month}]";
                worksheet.Cells[startRow_Budget, startCol_Budget + 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 3].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 4].Value = $"Budget Amt (THB) [{text_month}]";
                worksheet.Cells[startRow_Budget - 2, startCol_Budget + 4].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Budget + 4)}{4}:{GetExcelColumnName(startCol_Budget + 4)}{worksheet.Dimension.End.Row})";
                worksheet.Cells[startRow_Budget - 2, startCol_Budget + 4].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[startRow_Budget, startCol_Budget + 4].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE2D5"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 4].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 5].Value = $"Postpone Mode [{text_month}]";
                worksheet.Cells[startRow_Budget - 2, startCol_Budget + 5].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[startRow_Budget, startCol_Budget + 5].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 5].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_Budget, startCol_Budget + 6].Value = $"Postpone Amt (THB) [{text_month}]";
                worksheet.Cells[startRow_Budget - 2, startCol_Budget + 6].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Budget + 6)}{4}:{GetExcelColumnName(startCol_Budget + 6)}{worksheet.Dimension.End.Row})";
                worksheet.Cells[startRow_Budget - 2, startCol_Budget + 6].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[startRow_Budget, startCol_Budget + 6].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE2D5"));
                worksheet.Cells[startRow_Budget, startCol_Budget + 6].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_Budget - 1, startCol_Budget].Value = $"Budget {text_month}";
                worksheet.Cells[startRow_Budget - 1, startCol_Budget].Style.Fill.BackgroundColor.SetColor(GetRandomPastelColor());
                worksheet.Cells[startRow_Budget - 1, startCol_Budget].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
                worksheet.Cells[startRow_Budget - 1, startCol_Budget].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Cells[startRow_Budget - 1, startCol_Budget].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Cells[startRow_Budget - 1, startCol_Budget, startRow_Budget - 1, startCol_Budget + 6].Merge = true;

                startCol_Budget += 7;

            }

            // Header Last

            int startCol_Last = 55 + 9 + (cover_month * 8) + (cover_month * 7);
            int startRow_Last = 3;

            worksheet.Cells[startRow_Last, startCol_Last, startRow_Last, startCol_Last + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[startRow_Last, startCol_Last].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
            worksheet.Cells[startRow_Last, startCol_Last].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

            worksheet.Cells[startRow_Last, startCol_Last].Value = $"In-transit Amt";
            worksheet.Cells[startRow_Last - 1, startCol_Last].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Last)}{4}:{GetExcelColumnName(startCol_Last)}{worksheet.Dimension.End.Row})";
            worksheet.Cells[startRow_Last - 1, startCol_Last].Style.Numberformat.Format = "#,##0";
            worksheet.Cells[startRow_Last, startCol_Last].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
            worksheet.Cells[startRow_Last, startCol_Last].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

            worksheet.Cells[startRow_Last, startCol_Last + 1].Value = $"Reject Amt";
            worksheet.Cells[startRow_Last - 1, startCol_Last + 1].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Last + 1)}{4}:{GetExcelColumnName(startCol_Last + 1)}{worksheet.Dimension.End.Row})";
            worksheet.Cells[startRow_Last, startCol_Last + 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#12501A"));
            worksheet.Cells[startRow_Last, startCol_Last + 1].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

            //worksheet.Cells[startRow_Last, startCol_Last + 2].Value = $"Delivery Reply";
            //worksheet.Cells[startRow_Last, startCol_Last + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
            //worksheet.Cells[startRow_Last, startCol_Last + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            //worksheet.Cells[startRow_Last, startCol_Last + 3].Value = $"Q'ty";
            //worksheet.Cells[startRow_Last - 1, startCol_Last + 3].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Last + 3)}{4}:{GetExcelColumnName(startCol_Last + 3)}{worksheet.Dimension.End.Row})";
            //worksheet.Cells[startRow_Last - 1, startCol_Last + 3].Style.Numberformat.Format = "#,##0";
            //worksheet.Cells[startRow_Last, startCol_Last + 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF00"));
            //worksheet.Cells[startRow_Last, startCol_Last + 3].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            //worksheet.Cells[startRow_Last, startCol_Last + 4].Value = $"Delivery Request";
            //worksheet.Cells[startRow_Last, startCol_Last + 4].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#92D050"));
            //worksheet.Cells[startRow_Last, startCol_Last + 4].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            //worksheet.Cells[startRow_Last, startCol_Last + 5].Value = $"Q'ty";
            //worksheet.Cells[startRow_Last - 1, startCol_Last + 5].Formula = $"=SUBTOTAL(9,{GetExcelColumnName(startCol_Last + 5)}{4}:{GetExcelColumnName(startCol_Last + 5)}{worksheet.Dimension.End.Row})";
            //worksheet.Cells[startRow_Last - 1, startCol_Last + 5].Style.Numberformat.Format = "#,##0";
            //worksheet.Cells[startRow_Last, startCol_Last + 5].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#92D050"));
            //worksheet.Cells[startRow_Last, startCol_Last + 5].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            // Set Header Cell

            // Set Detail Cell

            var rowsToDelete = new List<int>();

            int startRowDetail = 4;
            int startColDetail = 50;

            int all_Col = 0;

            string previousPartno = "";
            string previous_month = "";
            int liststartRow = 4;
            int listendRow = worksheet.Dimension.End.Row;
            var RowPartnoList = new List<string>();
            for (int row = liststartRow; row <= listendRow; row++) // วนจากล่างขึ้นบน
            {
                string vendorCode = worksheet.Cells[row, 15].Text;

                if (ListVendorSelect != null &&
                        ListVendorSelect.Count > 0 &&
                        !ListVendorSelect.Any(v => v != null && v.Vendor_Code == vendorCode))
                {
                    rowsToDelete.Add(row);
                    //continue;
                }

                // เก็บ PartNo
                RowPartnoList.Add(worksheet.Cells[row, 1].Text);
            }

            // ถ้าต้องการลำดับเหมือนเดิมใน sheet → reverse
            //RowPartnoList.Reverse();

            worksheet.Cells[startRowDetail, startColDetail + 1, worksheet.Dimension.End.Row, startColDetail + 3].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[startRowDetail, startColDetail + 1, worksheet.Dimension.End.Row, startColDetail + 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
            worksheet.Cells[startRowDetail, startColDetail + 1, worksheet.Dimension.End.Row, startColDetail + 1].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
            worksheet.Cells[startRowDetail, startColDetail + 2, worksheet.Dimension.End.Row, startColDetail + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C9E7A7"));
            worksheet.Cells[startRowDetail, startColDetail + 2, worksheet.Dimension.End.Row, startColDetail + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
            worksheet.Cells[startRowDetail, startColDetail + 3, worksheet.Dimension.End.Row, startColDetail + 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFB7CF"));
            worksheet.Cells[startRowDetail, startColDetail + 3, worksheet.Dimension.End.Row, startColDetail + 3].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

            worksheet.Cells[startRowDetail, startColDetail, worksheet.Dimension.End.Row, worksheet.Dimension.End.Column].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Right;

            for (int i = 0; i < RowPartnoList.Count; i++)
            {
                // Detail Set 1
                worksheet.Cells[startRowDetail + i, startColDetail].Formula = $"={GetExcelColumnName(23)}{startRowDetail + i}&\"-\"&{GetExcelColumnName(24)}{startRowDetail + i}";

                worksheet.Cells[startRowDetail + i, startColDetail + 1].Formula = $"=IF({GetExcelColumnName(49)}{startRowDetail + i}=1,{GetExcelColumnName(30)}{startRowDetail + i},0)";
                worksheet.Cells[startRowDetail + i, startColDetail + 1].Style.Numberformat.Format = "#,##0";

                worksheet.Cells[startRowDetail + i, startColDetail + 2].Formula = $"=IF({GetExcelColumnName(37)}{startRowDetail + i}=\"PO FOB (In-transit)\",{GetExcelColumnName(47)}{startRowDetail + i},(IF({GetExcelColumnName(49)}{startRowDetail + i}=1,IF({GetExcelColumnName(47)}{startRowDetail + i}>0,{GetExcelColumnName(47)}{startRowDetail + i},{GetExcelColumnName(33)}{startRowDetail + i}),IF({GetExcelColumnName(50)}{startRowDetail + i}={GetExcelColumnName(50)}{startRowDetail + i - 1},IF({GetExcelColumnName(47)}{startRowDetail + i}>0,{GetExcelColumnName(47)}{startRowDetail + i},IF({GetExcelColumnName(30)}{startRowDetail + i}-{GetExcelColumnName(33)}{startRowDetail + i - 1}=0,{GetExcelColumnName(30)}{startRowDetail + i}-{GetExcelColumnName(53)}{startRowDetail + i},{GetExcelColumnName(30)}{startRowDetail + i}-{GetExcelColumnName(33)}{startRowDetail + i - 1})),{GetExcelColumnName(47)}{startRowDetail + i}))))";
                worksheet.Cells[startRowDetail + i, startColDetail + 2].Style.Numberformat.Format = "#,##0";

                worksheet.Cells[startRowDetail + i, startColDetail + 3].Formula = $"=IF({GetExcelColumnName(49)}{startRowDetail + i}=1,SUMIF({GetExcelColumnName(50)}{startRowDetail + i}:{GetExcelColumnName(50)}{startRowDetail + i + 7},{GetExcelColumnName(50)}{startRowDetail + i},{GetExcelColumnName(47)}{startRowDetail + i}:{GetExcelColumnName(47)}{startRowDetail + i + 7}),{GetExcelColumnName(53)}{startRowDetail + i - 1})";
                worksheet.Cells[startRowDetail + i, startColDetail + 3].Style.Numberformat.Format = "#,##0";

                worksheet.Cells[startRowDetail + i, startColDetail + 4].Formula = $"=IF({GetExcelColumnName(1)}{startRowDetail + i}={GetExcelColumnName(1)}{startRowDetail + i - 1},0,1)";
                worksheet.Cells[startRowDetail + i, startColDetail + 4].Style.Numberformat.Format = "#,##0";

                // Detail Target Shortage

                // เก็บ list part no
                int stratDetailTargetRow = 4;
                int stratDetailTargetCol = 55;

                int DetailstartCol_IF = 55 + (cover_month * 8);
                int DetailstartRow_IF = 4;

                string partNo = RowPartnoList[i];

                var matchedPartnos = PartnoList
                    .Where(x => x.Value != null && x.Value.PartNo == partNo)
                    .Select(x => x.Value)
                    .ToList();

                //if (!matchedPartnos.Any())
                //    continue;

                DateTime targetDate = DateTime.Now;
                for (int k = 1; k <= cover_month; k++)
                {
                    targetDate = baseDate.AddMonths(k);
                    string text_month = targetDate.ToString("MMM");
                    var matchPartnoDate = matchedPartnos.FirstOrDefault(x => x.CoverDate != null && x.CoverDate.ToString("MMM") == text_month);

                    if (matchPartnoDate != null)
                    {
                        decimal budgetValue = matchPartnoDate.Budget;
                        worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol].Value = budgetValue;
                    
                    }
                    else
                    {
                        worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol].Value = "0";
                    }

                    worksheet.Cells[stratDetailTargetRow, stratDetailTargetCol + 1, worksheet.Dimension.End.Row, stratDetailTargetCol + 7].Style.Fill.PatternType = ExcelFillStyle.Solid;

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 1].Formula = $"=IF(${GetExcelColumnName(54)}{startRowDetail + i}=1,{GetExcelColumnName(stratDetailTargetCol)}{startRowDetail + i}-${GetExcelColumnName(DetailstartCol_IF)}{startRowDetail + i},0)";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 1].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 2].Formula = $"=IF(${GetExcelColumnName(54)}{startRowDetail + i}=1,${GetExcelColumnName(52)}{startRowDetail + i}-{GetExcelColumnName(stratDetailTargetCol + 1)}{startRowDetail + i},{GetExcelColumnName(stratDetailTargetCol + 2)}{startRowDetail + i - 1}+${GetExcelColumnName(52)}{startRowDetail + i})";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 3].Formula = $"=IF({GetExcelColumnName(stratDetailTargetCol + 2)}{startRowDetail + i}>0,IF({GetExcelColumnName(stratDetailTargetCol + 2)}{startRowDetail + i}<={GetExcelColumnName(52)}{startRowDetail + i},{GetExcelColumnName(52)}{startRowDetail + i}-{GetExcelColumnName(stratDetailTargetCol + 2)}{startRowDetail + i},{GetExcelColumnName(52)}{startRowDetail + i}),{GetExcelColumnName(52)}{startRowDetail + i})";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 3].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFB3B3"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 3].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 4].Formula = $"={GetExcelColumnName(52)}{startRowDetail + i}-{GetExcelColumnName(stratDetailTargetCol + 3)}{startRowDetail + i}";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 4].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 4].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 5].Formula = $"=IF({GetExcelColumnName(52)}{startRowDetail + i}>{GetExcelColumnName(stratDetailTargetCol + 2)}{startRowDetail + i},\"Request\",\"Postpone\")";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 5].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 5].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 6].Formula = $"=IF({GetExcelColumnName(stratDetailTargetCol + 5)}{startRowDetail + i}=\"Request\",{GetExcelColumnName(stratDetailTargetCol + 3)}{startRowDetail + i},0)";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 6].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#CAEDFB"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 6].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 7].Formula = $"={GetExcelColumnName(52)}{startRowDetail + i}-{GetExcelColumnName(stratDetailTargetCol + 6)}{startRowDetail + i}";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 7].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#CAEDFB"));
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 7].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));


                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol, stratDetailTargetRow + i, stratDetailTargetCol + 4].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[stratDetailTargetRow + i, stratDetailTargetCol + 6, stratDetailTargetRow + i, stratDetailTargetCol + 7].Style.Numberformat.Format = "#,##0";

                    previous_month = targetDate.ToString("MMM");
                    stratDetailTargetCol += 8;
                }

                previousPartno = partNo;


                // Detail Invoice Information

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF, DetailstartRow_IF + i, DetailstartCol_IF + 2].Style.Fill.PatternType = ExcelFillStyle.Solid;

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF, DetailstartRow_IF + i, DetailstartCol_IF + 3].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 7].Style.Numberformat.Format = "#,##0";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 8].Style.Numberformat.Format = "#,##0.00";

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF].Formula = $"=SUMIF({GetExcelColumnName(1)}:{GetExcelColumnName(1)},{GetExcelColumnName(1)}{DetailstartRow_IF + i},{GetExcelColumnName(DetailstartCol_IF + 2)}:{GetExcelColumnName(DetailstartCol_IF + 2)})";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 1].Formula = $"=SUMIF({GetExcelColumnName(1)}:{GetExcelColumnName(1)},{GetExcelColumnName(1)}{DetailstartRow_IF + i},{GetExcelColumnName(DetailstartCol_IF + 3)}:{GetExcelColumnName(DetailstartCol_IF + 3)})";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 1].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 1].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 2].Formula = $"=IF({GetExcelColumnName(48)}{DetailstartRow_IF + i}=\"Delivery Request\",{GetExcelColumnName(33)}{DetailstartRow_IF + i},IF({GetExcelColumnName(48)}{DetailstartRow_IF + i}=\"Shipped\",{GetExcelColumnName(33)}{DetailstartRow_IF + i},0))+{GetExcelColumnName(DetailstartCol_IF + 4)}{DetailstartRow_IF + i}";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 2].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFF97"));
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 2].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 3].Formula = $"=IF({GetExcelColumnName(48)}{DetailstartRow_IF + i}=\"Rejected\",{GetExcelColumnName(33)}{DetailstartRow_IF + i},0)";

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 4].Value = "0";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 5].Value = "";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 6].Value = "";

                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 7].Formula = $"={GetExcelColumnName(startColDetail + 2)}{DetailstartRow_IF + i}";
                //= IF(S4 = "THB", BR4 *$R4, (BR4 *$R4) *$BS$2)
                //worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 8].Formula = $"=({GetExcelColumnName(DetailstartCol_IF + 7)}{DetailstartRow_IF + i}*${GetExcelColumnName(18)}{DetailstartRow_IF + i})*${GetExcelColumnName(DetailstartCol_IF + 8)}${2}";
                worksheet.Cells[DetailstartRow_IF + i, DetailstartCol_IF + 8].Formula = $"=IF({GetExcelColumnName(19)}{DetailstartRow_IF + i} = \"THB\", ({GetExcelColumnName(DetailstartCol_IF + 7)}{DetailstartRow_IF + i}*${GetExcelColumnName(18)}{DetailstartRow_IF + i}), ({GetExcelColumnName(DetailstartCol_IF + 7)}{DetailstartRow_IF + i}*${GetExcelColumnName(18)}{DetailstartRow_IF + i}) *${GetExcelColumnName(DetailstartCol_IF + 8)}${2})";

                // Detail Budget

                int DetailstartCol_Budget = 55 + 9 + (cover_month * 8);
                int DetailstartRow_Budget = 4;
                for (int m = 1; m <= cover_month; m++)
                { 

                    worksheet.Cells[DetailstartRow_Budget, DetailstartCol_Budget + 4, worksheet.Dimension.End.Row, DetailstartCol_Budget + 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[DetailstartRow_Budget, DetailstartCol_Budget + 6, worksheet.Dimension.End.Row, DetailstartCol_Budget + 6].Style.Fill.PatternType = ExcelFillStyle.Solid;

                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget].Value = $"";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 1].Formula = $"={GetExcelColumnName(55 + ((m-1) * 8) + 6)}{startRowDetail + i}";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 2].Formula = $"={GetExcelColumnName(55 + ((m-1) * 8) + 7)}{startRowDetail + i}";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 3].Formula = $"";

                    //worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 4].Formula = $"=({GetExcelColumnName(DetailstartCol_Budget + 1)}{startRowDetail + i}*{GetExcelColumnName(18)}{startRowDetail + i})*${GetExcelColumnName(DetailstartCol_IF + 8)}${2}";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 4].Formula = $"=IF({GetExcelColumnName(19)}{DetailstartRow_IF + i} = \"THB\", ({GetExcelColumnName(DetailstartCol_Budget + 1)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}), ({GetExcelColumnName(DetailstartCol_Budget + 1)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}) *${GetExcelColumnName(DetailstartCol_IF + 8)}${2})";

                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 4].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 4].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 5].Formula = $"";

                    //worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 6].Formula = $"=({GetExcelColumnName(DetailstartCol_Budget + 1)}{startRowDetail + i}*{GetExcelColumnName(18)}{startRowDetail + i})*${GetExcelColumnName(DetailstartCol_IF + 8)}${2}";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 6].Formula = $"=IF({GetExcelColumnName(19)}{DetailstartRow_IF + i} = \"THB\", ({GetExcelColumnName(DetailstartCol_Budget + 2)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}), ({GetExcelColumnName(DetailstartCol_Budget + 2)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}) *${GetExcelColumnName(DetailstartCol_IF + 8)}${2})";

                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 6].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FBE5D9"));
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 6].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 1, DetailstartRow_Budget + i, DetailstartCol_Budget + 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 1, DetailstartRow_Budget + i, DetailstartCol_Budget + 2].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 4].Style.Numberformat.Format = "#,##0.00";
                    worksheet.Cells[DetailstartRow_Budget + i, DetailstartCol_Budget + 6].Style.Numberformat.Format = "#,##0.00";

                    DetailstartCol_Budget += 7;
                }

                // Detail Last

                int DetailstartCol_Last = 55 + 9 + (cover_month * 7) + (cover_month * 8);
                int DetailstartRow_Last = 4;

                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last].Formula = $"=({GetExcelColumnName(DetailstartCol_IF + 2)}{startRowDetail + i}*{GetExcelColumnName(18)}{startRowDetail + i})*${GetExcelColumnName(DetailstartCol_IF + 8)}${2}";
                worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last].Formula = $"=IF({GetExcelColumnName(19)}{DetailstartRow_IF + i} = \"THB\", ({GetExcelColumnName(DetailstartCol_IF + 2)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}), ({GetExcelColumnName(DetailstartCol_IF + 2)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}) *${GetExcelColumnName(DetailstartCol_IF + 8)}${2})";

                worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last].Style.Numberformat.Format = "#,##0";

                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 1].Formula = $"=({GetExcelColumnName(DetailstartCol_IF + 3)}{startRowDetail + i}*{GetExcelColumnName(18)}{startRowDetail + i})*${GetExcelColumnName(DetailstartCol_IF + 8)}${2}";
                worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 1].Formula = $"=IF({GetExcelColumnName(19)}{DetailstartRow_IF + i} = \"THB\", ({GetExcelColumnName(DetailstartCol_IF + 3)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}), ({GetExcelColumnName(DetailstartCol_IF + 3)}{startRowDetail + i}*${GetExcelColumnName(18)}{startRowDetail + i}) *${GetExcelColumnName(DetailstartCol_IF + 8)}${2})";

                worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 1].Style.Numberformat.Format = "#,##0";

                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 2].Value = $"";
                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 3].Value = $"";
                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 4].Value = $"";
                //worksheet.Cells[DetailstartRow_Last + i, DetailstartCol_Last + 5].Value = $"";

                all_Col = DetailstartCol_Last + 1;

            }

            // Set Detail Cell

            var rangeClear = worksheet.Cells[worksheet.Dimension.Start.Row, worksheet.Dimension.Start.Column, worksheet.Dimension.End.Row, worksheet.Dimension.End.Column];
            rangeClear.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            rangeClear.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            rangeClear.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            rangeClear.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

            worksheet.Row(3).Height = 30;
            worksheet.Cells[3, 1, 3, all_Col].AutoFilter = true;
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();


            // summary table

            int startRow_table_summary = worksheet.Dimension.End.Row + 3;
            int startCol_table_summary = 50;
            var bordertable = worksheet.Cells[startRow_table_summary, startCol_table_summary, startRow_table_summary + 12, startCol_table_summary + 9];
            for (int n = 1; n <= cover_month; n++)
            {
                DateTime targetDate = baseDate.AddMonths(n - 1);
                string text_month = targetDate.ToString("MMM");

                // header top month
                var celltoptable = worksheet.Cells[startRow_table_summary, startCol_table_summary];
                celltoptable.Value = $"{text_month}";
                celltoptable.Style.Fill.PatternType = ExcelFillStyle.Solid;
                celltoptable.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#BDD7EE"));
                celltoptable.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));
                celltoptable.Style.Font.Bold = true;
                celltoptable.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                celltoptable.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Cells[startRow_table_summary, startCol_table_summary, startRow_table_summary, startCol_table_summary + 9].Merge = true;

                // header column

                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary, startRow_table_summary + 1, startCol_table_summary + 9].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary, startRow_table_summary + 1, startCol_table_summary + 9].Style.Font.Bold = true;
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary, startRow_table_summary + 1, startCol_table_summary + 9].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary, startRow_table_summary + 1, startCol_table_summary + 9].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                worksheet.Row(startRow_table_summary + 1).Height = 30;

                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary].Value = $"Mode";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));

                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 1].Value = $"AD (Access Device)";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 2].Value = $"AD (Transtron)";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 3].Value = $"NW (Network)";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 4].Value = $"NDS (Projector)";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 5].Value = $"SAXA";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 6].Value = $"Roland";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 7].Value = $"MFP";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 8].Value = $"DDPT (RISO)";
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 9].Value = $"Total";

                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 1, startRow_table_summary + 1, startCol_table_summary + 9].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#00B0F0"));
                worksheet.Cells[startRow_table_summary + 1, startCol_table_summary + 1, startRow_table_summary + 1, startCol_table_summary + 9].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#000000"));


                // header row

                var tableheadRow2 = worksheet.Cells[startRow_table_summary + 2, startCol_table_summary];
                tableheadRow2.Value = $"PO Balance";
                tableheadRow2.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow2.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow2.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow3 = worksheet.Cells[startRow_table_summary + 3, startCol_table_summary];
                tableheadRow3.Value = $"Reject";
                tableheadRow3.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow3.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow3.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow4 = worksheet.Cells[startRow_table_summary + 4, startCol_table_summary];
                tableheadRow4.Value = $"";
                tableheadRow4.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow4.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow4.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow5 = worksheet.Cells[startRow_table_summary + 5, startCol_table_summary];
                tableheadRow5.Value = $"Total PO Balance";
                tableheadRow5.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow5.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#305496"));
                tableheadRow5.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                var tableheadRow6 = worksheet.Cells[startRow_table_summary + 6, startCol_table_summary];
                tableheadRow6.Value = $"Budget (Exclude of pull in)";
                tableheadRow6.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow6.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow6.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow7 = worksheet.Cells[startRow_table_summary + 7, startCol_table_summary];
                tableheadRow7.Value = $"Postpone";
                tableheadRow7.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow7.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#305496"));
                tableheadRow7.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                var tableheadRow8 = worksheet.Cells[startRow_table_summary + 8, startCol_table_summary];
                tableheadRow8.Value = $"Not acc postpone";
                tableheadRow8.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow8.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFFFF"));
                tableheadRow8.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow9 = worksheet.Cells[startRow_table_summary + 9, startCol_table_summary];
                tableheadRow9.Value = $"Ship before due";
                tableheadRow9.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow9.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#FFFFFF"));
                tableheadRow9.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow10 = worksheet.Cells[startRow_table_summary + 10, startCol_table_summary];
                tableheadRow10.Value = $"Pull in";
                tableheadRow10.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow10.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow10.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow11 = worksheet.Cells[startRow_table_summary + 11, startCol_table_summary];
                tableheadRow11.Value = $"Intransit";
                tableheadRow11.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow11.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#C6E0B4"));
                tableheadRow11.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FF0000"));

                var tableheadRow12 = worksheet.Cells[startRow_table_summary + 12, startCol_table_summary];
                tableheadRow12.Value = $"Budget";
                tableheadRow12.Style.Fill.PatternType = ExcelFillStyle.Solid;
                tableheadRow12.Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#0070C0"));
                tableheadRow12.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                // detail table

                int detailCol = 9;
                int detailRow = 11;

                int startdetailCol = startCol_table_summary + 1;
                int startdetailRow = startRow_table_summary + 2;

                for (int i = 0; i < detailCol; i++)
                {
                    for (int j = 0; j < detailRow; j++)
                    {
                        if (i == detailCol - 1)
                        {
                            worksheet.Cells[startdetailRow, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow})";
                            worksheet.Cells[startdetailRow + 1, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 1}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 1})";
                            worksheet.Cells[startdetailRow + 2, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 2}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 2})";
                            worksheet.Cells[startdetailRow + 3, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 3}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 3})";
                            worksheet.Cells[startdetailRow + 4, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 4}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 4})";
                            worksheet.Cells[startdetailRow + 5, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 5}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 5})";
                            worksheet.Cells[startdetailRow + 6, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 6}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 6})";
                            worksheet.Cells[startdetailRow + 7, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 7}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 7})";
                            worksheet.Cells[startdetailRow + 8, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 8}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 8})";
                            worksheet.Cells[startdetailRow + 9, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 9}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 9})";
                            worksheet.Cells[startdetailRow + 10, startdetailCol + i].Formula = $"=SUM({GetExcelColumnName(startdetailCol)}{startdetailRow + 10}:{GetExcelColumnName(startdetailCol + 7)}{startdetailRow + 10})";

                        }
                        else
                        {
                            worksheet.Cells[startdetailRow + 3, startdetailCol + i].Formula = $"={GetExcelColumnName(startdetailCol + i)}{startdetailRow}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 1}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 2}";
                            worksheet.Cells[startdetailRow + 5, startdetailCol + i].Formula = $"={GetExcelColumnName(startdetailCol + i)}{startdetailRow}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 1}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 2}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 4}";
                            worksheet.Cells[startdetailRow + 10, startdetailCol + i].Formula = $"={GetExcelColumnName(startdetailCol + i)}{startdetailRow + 3}+{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 8}-{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 5}+{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 9}+{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 6}+{GetExcelColumnName(startdetailCol + i)}{startdetailRow + 7}";
                        }

                        worksheet.Cells[startdetailRow + 3, startdetailCol + i].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[startdetailRow + 5, startdetailCol + i].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[startdetailRow + 10, startdetailCol + i].Style.Fill.PatternType = ExcelFillStyle.Solid;

                        worksheet.Cells[startdetailRow + 3, startdetailCol + i].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#305496"));
                        worksheet.Cells[startdetailRow + 3, startdetailCol + i].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                        worksheet.Cells[startdetailRow + 5, startdetailCol + i].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#305496"));
                        worksheet.Cells[startdetailRow + 5, startdetailCol + i].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));

                        worksheet.Cells[startdetailRow + 10, startdetailCol + i].Style.Fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#0070C0"));
                        worksheet.Cells[startdetailRow + 10, startdetailCol + i].Style.Font.Color.SetColor(ColorTranslator.FromHtml("#FFFFFF"));
                        
                    }
                  
                }

                worksheet.Cells[startdetailCol, startdetailRow, startdetailCol + 8, startdetailRow + 10].Style.Numberformat.Format = "#,##0";

                bordertable = worksheet.Cells[startRow_table_summary, startCol_table_summary, startRow_table_summary + 12, startCol_table_summary + 9];
                bordertable.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                bordertable.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                bordertable.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                bordertable.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                startCol_table_summary += 11;

            }

            bordertable.AutoFitColumns();

            foreach (var row in rowsToDelete)
            {
                int r = (row == 3) ? row + 1 : row;

                worksheet.Row(r).Hidden = true;
            }


        }

        private static System.Drawing.Color GetColorday(DateTime date)
        {
            string dayName = date.ToString("ddd", System.Globalization.CultureInfo.InvariantCulture);

            switch (dayName)
            {
                case "Mon": return System.Drawing.Color.FromArgb(255, 239, 77);   // #ffef4d
                case "Tue": return System.Drawing.Color.FromArgb(255, 145, 217);  // #ff91d9
                case "Wed": return System.Drawing.Color.FromArgb(99, 241, 108);   // #63f16c
                case "Thu": return System.Drawing.Color.FromArgb(241, 176, 99);   // #f1b063
                case "Fri": return System.Drawing.Color.FromArgb(128, 210, 255);  // #80d2ff
                case "Sat": return System.Drawing.Color.FromArgb(209, 139, 255);  // #d18bff
                case "Sun": return System.Drawing.Color.FromArgb(255, 103, 103);  // #ff6767
                default: return System.Drawing.Color.FromArgb(255, 255, 255);  // #ffffff (white)
            }
        }


        string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";
            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar(65 + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }
            return columnName;
        }

        private static Random rnd = new Random();

        private static System.Drawing.Color GetRandomPastelColor()
        {
            // สุ่มค่า R G B แต่ไม่ให้เข้มเกินไป
            int r = (rnd.Next(256) + 255) / 2; // บวกกับ 255 แล้วหาร 2 -> จะได้ค่าสว่างขึ้น
            int g = (rnd.Next(256) + 255) / 2;
            int b = (rnd.Next(256) + 255) / 2;

            return System.Drawing.Color.FromArgb(r, g, b);
        }

        public void GetCoverDate(string cycle, string pattern, string start_month, int cover_month, out string[] CoverDate)
        {
            List<string> coverList = new List<string>();
            CoverDate = coverList.ToArray();
        }


        public void SplitVendor(string text, out string vendorCode, out string vendorName)
        {
            vendorCode = "";
            vendorName = "";

            var match = Regex.Match(text, @"^(.*?)\s*\[(.*)\]$");
            if (match.Success)
            {
                vendorCode = match.Groups[1].Value.Trim();
                vendorName = match.Groups[2].Value.Trim();
            }
        }

        public List<Vendor_cycle> GetVendorCycle()
        {
            var list = new List<Vendor_cycle>();
            return list;
        }


        public ActionResult GetListBudgetReport()
        {
            return Json(JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadBudgetReport(string fileId)
        {

            return Json(new { success = false, message = "เกิดข้อผิดพลาด: " });
        }


        public ActionResult DeleteBudgetReport(string fileId)
        {
            return Json(new { success = false, message = "เกิดข้อผิดพลาด: "});
        }

        public ActionResult LoadData_Budget_Request(string fileId)
        {
            return Json(new { success = false, message = "File ID ไม่ถูกต้อง" }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult UpdateDataBudgetReoport(UpdateBudgetModel model)
        {
            return Json(new { success = false });
        }



        private string GetUsernameFromToken()
        {
            string authHeader = Request.Headers["Authorization"];

            if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                return string.Empty;
            }

            string tokenString = authHeader.Substring("Bearer ".Length).Trim();

            string secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];
            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

            try
            {
                // ✅ Decode โดยไม่ verify signature (ถ้าไม่จำเป็นต้องตรวจลายเซ็น)
                string payloadJson = JWT.Decode(tokenString, keyBytes);

                // ✅ แปลง payload เป็น Dictionary
                var payloadData = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, object>>(payloadJson);

                // ✅ ตรวจว่ามี key "name" หรือไม่ แล้วคืนค่าจริง
                if (payloadData != null && payloadData.ContainsKey("name"))
                {
                    return payloadData["name"]?.ToString() ?? string.Empty;
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                // ✅ กรณี token ไม่ถูกต้อง
                System.Diagnostics.Debug.WriteLine("JWT decode error: " + ex.Message);
                return string.Empty;
            }
        }

        public ActionResult UpdateDataByID(UpdateDataByIDModel model)
        {
            return Json(new { success = false });
        }

        public ActionResult CheckCurrentRevisionByFileName(string FileName)
        {
            return Json(new { success = false, message = "ไม่พบ FileName" }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetHistoryCoverDate(string SubID)
        {
            return Json(JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetHistoryLOP(string SubID)
        {
            return Json(JsonRequestBehavior.AllowGet);
        }





    }
}