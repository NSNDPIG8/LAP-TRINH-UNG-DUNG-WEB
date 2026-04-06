using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020436.BusinessLayers
{
    public static class Configuration
    {
        private static string _connectionString = "";

        /// <summary>
        /// Kh?i t?o các c?u hình cho BusinessLayer
        /// (hàm này ???c g?i tr??c khi ch?y ?ng d?ng)
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// L?y chu?i tham s? k?t n?i ??n CSDL
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}