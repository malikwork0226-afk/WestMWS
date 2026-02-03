using System;
using System.Security.Cryptography;
using System.Text;

namespace WestMWS.Helpers
{
    /// <summary>
    /// مساعد الأمان لتشفير وفك تشفير كلمات المرور
    /// </summary>
    public class SecurityHelper
    {
        private static readonly string EncryptionKey = "WestMWS@2026!Secure#Key"; // غيّر هذا المفتاح!

        /// <summary>
        /// تشفير كلمة المرور باستخدام SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("كلمة المرور فارغة");

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("X2"));
                }

                return builder.ToString();
            }
        }

        /// <summary>
        /// التحقق من كلمة المرور بمقارنتها بالـ Hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
                return false;

            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// توليد كلمة مرور عشوائية
        /// </summary>
        public static string GenerateRandomPassword(int length = 12)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%";
            StringBuilder result = new StringBuilder();
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                byte[] tokenBuffer = new byte[4];
                while (result.Length < length)
                {
                    rng.GetBytes(tokenBuffer);
                    int index = BitConverter.ToInt32(tokenBuffer, 0) % validChars.Length;
                    if (index >= 0)
                        result.Append(validChars[index]);
                }
            }
            return result.ToString();
        }

        /// <summary>
        /// التحقق من قوة كلمة المرور
        /// </summary>
        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return false;

            bool hasUpper = System.Text.RegularExpressions.Regex.IsMatch(password, "[A-Z]");
            bool hasLower = System.Text.RegularExpressions.Regex.IsMatch(password, "[a-z]");
            bool hasDigit = System.Text.RegularExpressions.Regex.IsMatch(password, "[0-9]");
            bool hasSpecial = System.Text.RegularExpressions.Regex.IsMatch(password, "[!@#$%^&*()_+]");

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}
