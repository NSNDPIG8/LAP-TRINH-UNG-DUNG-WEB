using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace SV22T1020436.Admin
{
    /// <summary>
    /// Lớp cung cấp các tiện ích liên quan đến ngữ cảnh của ứng dụng web
    /// </summary>
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _httpContextAccessor;
        private static IWebHostEnvironment? _webHostEnvironment;
        private static IConfiguration? _configuration;

        /// <summary>
        /// Khởi tạo ngữ cảnh ứng dụng (Gọi hàm này trong Program.cs)
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        /// <param name="webHostEnvironment"></param>
        /// <param name="configuration"></param>
        public static void Configure(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// HttpContext hiện tại
        /// </summary>
        public static HttpContext? HttpContext => _httpContextAccessor?.HttpContext;

        /// <summary>
        /// Môi trường thực thi của Web Host
        /// </summary>
        public static IWebHostEnvironment? WebHostEnvironment => _webHostEnvironment;

        /// <summary>
        /// Cấu hình ứng dụng
        /// </summary>
        public static IConfiguration? Configuration => _configuration;

        /// <summary>
        /// URL gốc của website (ví dụ: https://localhost:5001/)
        /// </summary>
        public static string BaseURL => $"{HttpContext?.Request.Scheme}://{HttpContext?.Request.Host}/";

        /// <summary>
        /// Đường dẫn vật lý đến thư mục wwwroot
        /// </summary>
        public static string WWWRootPath => _webHostEnvironment?.WebRootPath ?? string.Empty;

        /// <summary>
        /// Đường dẫn vật lý đến thư mục gốc của ứng dụng
        /// </summary>
        public static string ApplicationRootPath => _webHostEnvironment?.ContentRootPath ?? string.Empty;

        /// <summary>
        /// Ghi dữ liệu vào Session (được tuần tự hóa sang JSON)
        /// </summary>
        public static void SetSessionData(string key, object value)
        {
            try
            {
                string sValue = JsonConvert.SerializeObject(value);
                if (!string.IsNullOrEmpty(sValue))
                {
                    _httpContextAccessor?.HttpContext?.Session.SetString(key, sValue);
                }
            }
            catch
            {
                // Log error if needed
            }
        }

        /// <summary>
        /// Đọc dữ liệu từ Session và giải tuần tự hóa
        /// </summary>
        public static T? GetSessionData<T>(string key) where T : class
        {
            try
            {
                string sValue = _httpContextAccessor?.HttpContext?.Session.GetString(key) ?? "";
                if (!string.IsNullOrEmpty(sValue))
                {
                    return JsonConvert.DeserializeObject<T>(sValue);
                }
            }
            catch
            {
                // Log error if needed
            }
            return null;
        }

        /// <summary>
        /// Lấy giá trị cấu hình từ appsettings.json
        /// </summary>
        public static string GetConfigValue(string name)
        {
            return _configuration?[name] ?? string.Empty;
        }

        /// <summary>
        /// Lấy một Section cấu hình và bind vào một đối tượng kiểu T
        /// </summary>
        public static T GetConfigSection<T>(string name) where T : new()
        {
            var value = new T();
            _configuration?.GetSection(name).Bind(value);
            return value;
        }

        /// <summary>
        /// Số dòng hiển thị trên mỗi trang (mặc định lấy từ cấu hình "PageSize")
        /// </summary>
        public static int PageSize
        {
            get
            {
                var val = GetConfigValue("PageSize");
                return int.TryParse(val, out int result) ? result : 20;
            }
        }
    }
}