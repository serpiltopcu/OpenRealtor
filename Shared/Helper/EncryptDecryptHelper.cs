using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Shared.Helper
{
    public static class EncryptDecryptHelper
    {
        private static readonly byte[] Key = HexStringToByteArray("7F26DAA4CBA198B28C127E6A1D49B1E9A9D309CD4BE8F2E379943D90BE66798F");
        private static readonly byte[] Iv = HexStringToByteArray("8D6F3B192E57C4A18E6A9B3D5F41A28B");

        private static byte[] HexStringToByteArray(string hexString)
        {
            int numChars = hexString.Length;
            byte[] bytes = new byte[numChars / 2];

            for (int i = 0; i < numChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }

            return bytes;
        }

        public static string Encrypt(long id)
        {
            var plainText = id.ToString();
            if (plainText == null) return null;
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            using Aes aes = Aes.Create();
            aes.Key = Key;
            aes.IV = Iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            string encryptedText = Convert.ToBase64String(encryptedBytes);
            var encodedUrl = HttpUtility.UrlEncode(encryptedText);

            string replacedText = Regex.Replace(encodedUrl, @"\%", "-");
            return replacedText;
        }


        public static long? Decrypt(string encryptedText)
        {
            if (encryptedText == null) return null;

            string replacedText = Regex.Replace(encryptedText, @"\-", "%");
            var decodeText = HttpUtility.UrlDecode(replacedText);
            try
            {
                if (decodeText == null || decodeText.Length == 0)
                    return null;

                byte[] encryptedBytes = Convert.FromBase64String(decodeText);

                using Aes aes = Aes.Create();
                aes.Key = Key;
                aes.IV = Iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                var idStr = Encoding.UTF8.GetString(decryptedBytes);
                return long.Parse(idStr);
            }
            catch
            {
                return null;
            }
        }

    }
}
