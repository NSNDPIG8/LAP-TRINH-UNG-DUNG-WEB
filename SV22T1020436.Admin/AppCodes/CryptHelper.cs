using System.Security.Cryptography;
using System.Text;

namespace SV22T1020436.Admin
{
    /// <summary>
    /// Lớp cung cấp các hàm tiện ích sử dụng cho mã hóa và băm dữ liệu
    /// </summary>
    public static class CryptHelper
    {
        /// <summary>
        /// Mã hóa (Băm) một chuỗi văn bản bằng thuật toán MD5
        /// </summary>
        /// <param name="input">Chuỗi cần mã hóa (ví dụ: mật khẩu)</param>
        /// <returns>Chuỗi hexa đã được băm</returns>
        public static string HashMD5(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (MD5 md5 = MD5.Create())
            {
                // Chuyển chuỗi nhập vào thành mảng byte
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // Thực hiện tính toán mã băm
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Chuyển mảng byte mã băm thành chuỗi Hexadecimal
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}