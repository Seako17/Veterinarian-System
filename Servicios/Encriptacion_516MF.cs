using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Aes = System.Security.Cryptography.Aes;

namespace Servicios
{
    public static class Encriptacion_516MF
    {
        public static string Hashear_SHA256(string contraseña)
        {
            using(SHA256 sha256 = SHA256.Create())
            {
                byte[] bytesContraseña = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha256.ComputeHash(bytesContraseña);

                StringBuilder sb = new StringBuilder();
                foreach(byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        public static string EncriptarAES_516MF(string s)
        {
            string clave = "ClaveSecreta516MF";
            byte[] keyBytes = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));
            byte[] ivBytes = Encoding.UTF8.GetBytes("MarcoSeako_516MF");

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aes.CreateEncryptor();
                byte[] mailBytes = Encoding.UTF8.GetBytes(s);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(mailBytes, 0, mailBytes.Length);

                return Convert.ToBase64String(encryptedBytes);
            }
        }
        public static string DesencriptarAES_516MF(string sEncrypt)
        {
            string clave = "ClaveSecreta516MF";
            byte[] keyBytes = Encoding.UTF8.GetBytes(clave.PadRight(32).Substring(0, 32));
            byte[] ivBytes = Encoding.UTF8.GetBytes("MarcoSeako_516MF");

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;
                aes.IV = ivBytes;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor();
                byte[] encryptedBytes = Convert.FromBase64String(sEncrypt);
                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);

                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}