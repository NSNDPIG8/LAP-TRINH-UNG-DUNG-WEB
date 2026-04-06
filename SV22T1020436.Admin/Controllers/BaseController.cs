using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace SV22T1020436.Admin.Controllers
{
    /// <summary>
    /// Controller cơ sở cung cấp các tiện ích về Session và kiểm tra quyền hạn
    /// </summary>
    public class BaseController : Controller
    {
        protected readonly IHttpContextAccessor _httpContextAccessor;

        public BaseController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Kiểm tra xem người dùng đã đăng nhập hay chưa (dựa trên UserId trong Session)
        /// </summary>
        protected bool IsUserLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        }

        /// <summary>
        /// Lấy mã định danh (ID) của người dùng hiện tại
        /// </summary>
        protected string GetCurrentUserId()
        {
            return HttpContext.Session.GetString("UserId") ?? "";
        }

        /// <summary>
        /// Lấy tên hiển thị của người dùng hiện tại
        /// </summary>
        protected string GetCurrentDisplayName()
        {
            return HttpContext.Session.GetString("DisplayName") ?? "";
        }

        /// <summary>
        /// Lấy danh sách tên quyền của người dùng hiện tại (dưới dạng chuỗi phân cách)
        /// </summary>
        protected string GetCurrentRoleNames()
        {
            return HttpContext.Session.GetString("RoleNames") ?? "";
        }

        /// <summary>
        /// Kiểm tra người dùng có sở hữu một quyền cụ thể nào đó không
        /// </summary>
        /// <param name="roleName">Tên quyền cần kiểm tra</param>
        protected bool HasRole(string roleName)
        {
            var roleNames = GetCurrentRoleNames();
            // Lưu ý: .Contains có thể bị nhầm lẫn nếu tên quyền là tập con của quyền khác. 
            // Tốt nhất nên tách chuỗi thành mảng nếu RoleNames lưu dạng "Admin,Manager"
            return roleNames.Contains(roleName);
        }

        /// <summary>
        /// Phương thức hỗ trợ ép buộc đăng nhập. 
        /// Nếu chưa đăng nhập sẽ trả về RedirectToAction, nếu rồi sẽ trả về null.
        /// </summary>
        protected IActionResult? RequireLogin()
        {
            if (!IsUserLoggedIn())
                return RedirectToAction("Login", "Account");
            return null;
        }

        /// <summary>
        /// Hiển thị trang thông báo từ chối truy cập (Access Denied)
        /// </summary>
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}