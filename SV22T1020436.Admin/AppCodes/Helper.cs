using System;
using System.Globalization;

namespace Solution22T1020436.Admin.AppCodes
{
    public class Helper
    {
        /// <summary>
        /// Chuyển chuỗi có định dạng ngày tháng sang kiểu DateTime.
        /// Hỗ trợ nhiều định dạng phân cách bởi dấu chấm phẩy (;).
        /// Trả về null nếu không chuyển đổi thành công.
        /// </summary>
        /// <param name="s">Chuỗi ngày tháng cần chuyển đổi</param>
        /// <param name="format">Danh sách các định dạng chấp nhận</param>
        /// <returns>DateTime hoặc null</returns>
        public static DateTime? StringToDateTime(string s, string format = "d/M/yyyy;dd/MM/yyyy;d/MM/yyyy;dd/M/yyyy")
        {
            if (string.IsNullOrWhiteSpace(s))
                return null;

            try
            {
                string[] formats = format.Split(';', StringSplitOptions.RemoveEmptyEntries);

                // Sử dụng DateTime.TryParseExact để tránh việc ném ra Exception (tốt cho hiệu năng hơn Try-Catch)
                if (DateTime.TryParseExact(s,
                                           formats,
                                           CultureInfo.InvariantCulture,
                                           DateTimeStyles.None,
                                           out DateTime result))
                {
                    return result;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}