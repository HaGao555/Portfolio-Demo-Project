using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using WEB_PU_APPLICATION.DTOs;

namespace WEB_PU_APPLICATION.Services
{
    public class FileEncrypt
    {
        public static EncryptedFileResult EncryptAndSave(HttpPostedFileBase file, string networkPath)
        {
            if (!Directory.Exists(networkPath))
                Directory.CreateDirectory(networkPath);

            string encryptedFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string fullPath = Path.Combine(networkPath, encryptedFileName);

            byte[] wrappedKey, iv, sha256;

            using (Aes aes = Aes.Create())
            {
                aes.GenerateKey();
                aes.GenerateIV();
                iv = aes.IV;
                wrappedKey = aes.Key;

                using (var fs = new FileStream(fullPath, FileMode.Create))
                using (var cryptoStream = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    file.InputStream.Position = 0;
                    file.InputStream.CopyTo(cryptoStream);
                }

                // SHA256 hash
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);
                    sha256 = sha.ComputeHash(fileBytes);
                }
            }

            return new EncryptedFileResult
            {
                FullPath = fullPath,
                WrappedKey = wrappedKey,
                IV = iv,
                Sha256 = sha256
            };
        }

        public static byte[] DecryptFile(string encryptedFilePath, byte[] key, byte[] iv)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (var fs = new FileStream(encryptedFilePath, FileMode.Open, FileAccess.Read))
                using (var ms = new MemoryStream())
                using (var cryptoStream = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    cryptoStream.CopyTo(ms);
                    return ms.ToArray(); // คืนค่าไฟล์ที่ถอดรหัสแล้ว
                }
            }
        }






    }


}