using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.Models
{
    public class FilesReport
    {
        public Guid FileId { get; set; }

        public string OriginalName { get; set; }

        public string File_Name { get; set; }

        public string File_Type { get; set; }

        public string File_TypeOfUse { get; set; }

        public int Revision { get; set; }

        public string StoragePath { get; set; }

        public byte[] WrappedKey { get; set; }

        public byte[] IV { get; set; }

        public byte[] Hmac { get; set; }

        public byte[] Sha256Hash { get; set; }

        public string ContentType { get; set; }

        public long? Size { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Notes { get; set; }
    }
}