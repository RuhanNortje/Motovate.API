using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.Shared.BaseClasses
{
    public static class EncryptionBase
    {
        private const string EncryptKey = "DsP_AP!_3nCr&ptAPI";
        public static string Encrypt(string clearTextToEncrypt)
        {
            string ReturnText = "";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearTextToEncrypt);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    ReturnText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return ReturnText;
        }

        public static string Decrypt(string cipherTextToDecrypt)
        {
            try
            {
                string ReturnText = "";
                byte[] cipherBytes = Convert.FromBase64String(cipherTextToDecrypt);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            //cs.Close();
                        }
                        ReturnText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return ReturnText;
            }
            catch (Exception ex)
            {
                Handlers.ErrorHandler.LogException(ex);
                return "";
            }
        }
    }
}
