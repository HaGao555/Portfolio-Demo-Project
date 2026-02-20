using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WEB_PU_APPLICATION.DTOs
{
    public class EncryptedFileResult
    {
        public string FullPath { get; set; }
        public byte[] WrappedKey { get; set; }
        public byte[] IV { get; set; }
        public byte[] Sha256 { get; set; }
    }

}