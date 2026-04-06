using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020436.Admin
{
    /// <summary>
    /// Thông tin tài khoản người dùng được lưu trong phiên đăng nhập (Cookie)
    /// </summary>
    public class WebUserData
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public string? Photo { get; set; }
        public List<string>? Roles { get; set; }

        /// <summary>
        /// Chuyển đổi thông tin người dùng thành danh sách các Claim
        /// </summary>
        private List<Claim> Claims
        {
            get
            {
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(nameof(UserId), UserId ?? ""),
                    new Claim(nameof(UserName), UserName ?? ""),
                    new Claim(nameof(DisplayName), DisplayName ?? ""),
                    new Claim(nameof(Email), Email ?? ""),
                    new Claim(nameof(Photo), Photo ?? "")
                };
                if (Roles != null)
                {
                    foreach (var role in Roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }
                return claims;
            }
        }

        /// <summary>
        /// Tạo Principal (đối tượng đại diện cho người dùng) dựa trên thông tin hiện có
        /// </summary>
        public ClaimsPrincipal CreatePrincipal()
        {
            var claimIdentity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimPrincipal = new ClaimsPrincipal(claimIdentity);
            return claimPrincipal;
        }
    }

    /// <summary>
    /// Định nghĩa tên của các Role (quyền) sử dụng trong hệ thống
    /// </summary>
    public class WebUserRoles
    {
        /// <summary>
        /// Quyền Quản trị hệ thống
        /// </summary>
        public const string Administrator = "admin";
        /// <summary>
        /// Quyền Quản lý dữ liệu (Danh mục, Sản phẩm...)
        /// </summary>
        public const string DataManager = "datamanager";
        /// <summary>
        /// Quyền Nhân viên bán hàng (Xử lý đơn hàng)
        /// </summary>
        public const string Sales = "sales";
    }

    /// <summary>
    /// Các phương thức mở rộng cho ClaimsPrincipal để lấy dữ liệu người dùng nhanh hơn
    /// </summary>
    public static class WebUserExtensions
    {
        /// <summary>
        /// Lấy thông tin chi tiết WebUserData từ đối tượng ClaimsPrincipal (User trong Controller)
        /// </summary>
        public static WebUserData? GetUserData(this ClaimsPrincipal principal)
        {
            try
            {
                if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                    return null;

                var userData = new WebUserData();

                userData.UserId = principal.FindFirstValue(nameof(userData.UserId));
                userData.UserName = principal.FindFirstValue(nameof(userData.UserName));
                userData.DisplayName = principal.FindFirstValue(nameof(userData.DisplayName));
                userData.Email = principal.FindFirstValue(nameof(userData.Email));
                userData.Photo = principal.FindFirstValue(nameof(userData.Photo));

                userData.Roles = new List<string>();
                foreach (var claim in principal.FindAll(ClaimTypes.Role))
                {
                    userData.Roles.Add(claim.Value);
                }

                return userData;
            }
            catch
            {
                return null;
            }
        }
    }
}