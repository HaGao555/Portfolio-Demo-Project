using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.DTOs
{

    public class Response_Data_Budget_Report
    {
        public HeaderBudgetReport Header { get; set; }              // Header เดียว
        //public List<Budget_Request_Response> Details { get; set; }  // รายละเอียดหลายแถว
        public string Message { get; set; }
        public string Details_base64String { get; set; }
    }


    public class Budget_Request_Response
    {
        public Guid FileID { get; set; }
        public Guid ListID { get; set; }
        public string Status { get; set; }
        public string Part_No { get; set; }
        public string Description { get; set; }
        public string Cycle { get; set; }
        public string Detail { get; set; }
        public string[] Cover { get; set; }
        public List<CoverLOP> CoverLOP { get; set; }
        public string Vendor_Code { get; set; }
        public string Vendor_Name { get; set; }
        public string Spec_no { get; set; }
    }

    public class model_Data_List
    {
        public List<ListBudget> ListBudget { get; set; }
        public List<HistoryLOP> HistoryLOP { get; set; }
        public List<HistoryCoverDate> HistoryCoverDate { get; set; }
    }

    public class HeaderBudgetReport
    {
        public Guid FileId { get; set; }
        public string File_Name { get; set; }
        public int Revision { get; set; }
        public string StartMonth { get; set; }
        public int CoverMonth { get; set; }
        public string Notes { get; set; }
        public string CreatedBy { get; set; }
        public string CreatedAt { get; set; }
    }

    public class ListBudgetReport
    {
        public Guid FileId { get; set; }
        public Guid ListID { get; set; }
        public string Status { get; set; }
        public string Part_No { get; set; }
        public string Description { get; set; }
        public string Cycle { get; set; }
        public string Detail { get; set; }
        public string Vendor_Code { get; set; }
        public string Vendor_Name { get; set; }
    }

    public class ListBudget
    {
        public Guid FileId { get; set; }         
        public string File_Name { get; set; }      
        public int Revision { get; set; }         
        public string StartMonth { get; set; }     
        public int CoverMonth { get; set; }     
        public string Notes { get; set; }        
        public string CreatedBy { get; set; }    
        public string CreatedAt { get; set; }
    }

    public class CoverLOP
    {
        public Guid FileId { get; set; }
        public Guid ListID { get; set; }
        public Guid SubListID { get; set; }
        public string cover_date { get; set; }
        public string LOP { get; set; }
        public string Status_LOP { get; set; }
        public string Status_CoverDate { get; set; }
    }

    public class DateHeaderCover
    {
        public string dateheader { get; set; }
        public string LOP { get; set; }
    }

    public class HistoryCoverDate
    {
        public Guid SubListId { get; set; }
        public string NewCoverDate { get; set; }
        public string FixedBy { get; set; }
        public string FixedDate { get; set; }
    }

    public class HistoryLOP
    {
        public Guid SubListId { get; set; }
        public string NewLOP { get; set; }
        public string FixedBy { get; set; }
        public string FixedDate { get; set; }
    }

    public class EncryptedFileRecord
    {
        public string FileId { get; set; }          // รหัสไฟล์ (ใช้ค้นหา)
        public string FullPath { get; set; }        // Path ของไฟล์ที่ถูกเข้ารหัสบน server
        public byte[] WrappedKey { get; set; }      // Key ของ AES (ต้องเก็บให้ปลอดภัย)
        public byte[] IV { get; set; }              // IV ของ AES
        public string OriginalFileName { get; set; } // ชื่อไฟล์เดิมของผู้ใช้
        public string File_Name { get; set; }
    }

}