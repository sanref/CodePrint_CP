using System;
using System.Text;
using System.IO;
using System.Security.Cryptography;

namespace Volartec.Framework.Common.Util.Dnn
{
    public class Dnn
    {
        /// <summary>
        /// Login usando el módulo "RemoteLogin" en dotnetnuke
        /// </summary>
        /// <param name="urlRemoteLogin">url de la página que contiene el módulo RemoteLogin</param>
        /// <param name="user">nombre de usuario</param>
        /// <param name="pass">password</param>
        /// <param name="urlInitial">url de la página a abrir luego</param>
        public static void LoginDNN(string urlRemoteLogin, string user, string pass, string urlInitial)
        {
            string url;
            //Encrypt the query string
            string urlParams = "?" + PARAMETER_NAME + Encrypt(String.Format("u={0}&p={1}&ReturnUrl={2}", user, pass, urlInitial));
            url = urlRemoteLogin + urlParams;
            System.Diagnostics.Process.Start(url);
        }

        #region Encryption/decryption
        private const string PARAMETER_NAME = "enc=";
        private const string ENCRYPTION_KEY = "key";
        /// <summary>
        /// The salt value used to strengthen the encryption.
        /// </summary>
        private readonly static byte[] SALT = Encoding.ASCII.GetBytes(ENCRYPTION_KEY.Length.ToString());
        /// <summary>
        /// Encrypts any string using the Rijndael algorithm.
        /// </summary>
        /// <param name="inputText">The string to encrypt.</param>
        /// <returns>A Base64 encrypted string.</returns>
        public static string Encrypt(string inputText)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            byte[] plainText = Encoding.Unicode.GetBytes(inputText);
            PasswordDeriveBytes SecretKey = new PasswordDeriveBytes(ENCRYPTION_KEY, SALT);

            using (ICryptoTransform encryptor = rijndaelCipher.CreateEncryptor(SecretKey.GetBytes(32), SecretKey.GetBytes(16)))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(plainText, 0, plainText.Length);
                        cryptoStream.FlushFinalBlock();
                        return Convert.ToBase64String(memoryStream.ToArray());
                    }
                }
            }
        }

        /// <summary>
        /// Decrypts a previously encrypted string.
        /// </summary>
        /// <param name="inputText">The encrypted string to decrypt.</param>
        /// <returns>A decrypted string.</returns>
        public static string Decrypt(string inputText)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            byte[] encryptedData = Convert.FromBase64String(inputText);
            PasswordDeriveBytes secretKey = new PasswordDeriveBytes(ENCRYPTION_KEY, SALT);

            using (ICryptoTransform decryptor = rijndaelCipher.CreateDecryptor(secretKey.GetBytes(32), secretKey.GetBytes(16)))
            {
                using (MemoryStream memoryStream = new MemoryStream(encryptedData))
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        byte[] plainText = new byte[encryptedData.Length];
                        int decryptedCount = cryptoStream.Read(plainText, 0, plainText.Length);
                        return Encoding.Unicode.GetString(plainText, 0, decryptedCount);
                    }
                }
            }
        }

        #endregion

    }
}
