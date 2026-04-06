using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SV22T1020436.BusinessLayers;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Security;

namespace SV22T1020436.Admin.Controllers
{
    public class UserController : BaseController
    {
        private const int PAGE_SIZE = 20;
        private readonly IUserAccountService _userAccountService;
        // Chuỗi kết nối nên để ở file cấu hình appsettings.json, ở đây giữ nguyên theo code của bạn
        private const string CONNECTION_STRING = "Server=DESKTOP-PU0D4Q1\\MSSQLSERVER01;Database=LiteCommerceDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True";

        public UserController(IHttpContextAccessor httpContextAccessor, IUserAccountService userAccountService) : base(httpContextAccessor)
        {
            _userAccountService = userAccountService;
        }

        /// <summary>
        /// Hiển thị danh sách user có phân trang và tìm kiếm
        /// </summary>
        public async Task<IActionResult> Index(int page = 1, string searchValue = "")
        {
            try
            {
                var loginResult = RequireLogin();
                if (loginResult != null) return loginResult;

                if (!HasRole("Admin")) return RedirectToAction("AccessDenied", "Home");

                if (page < 1) page = 1;

                var input = new PaginationSearchInput
                {
                    Page = page,
                    PageSize = PAGE_SIZE,
                    SearchValue = searchValue ?? ""
                };

                var result = await GetUsersAsync(input);

                ViewBag.RowCount = result.RowCount;
                ViewBag.PageCount = (int)Math.Ceiling((double)result.RowCount / PAGE_SIZE);
                ViewBag.CurrentPage = page;
                ViewBag.SearchValue = searchValue;

                return View(result.DataItems);
            }
            catch (Exception)
            {
                return RedirectToAction("Index", "Home");
            }
        }

        /// <summary>
        /// Giao diện thêm mới user
        /// </summary>
        public IActionResult Create()
        {
            var loginResult = RequireLogin();
            if (loginResult != null) return loginResult;
            if (!HasRole("Admin")) return RedirectToAction("AccessDenied", "Home");

            ViewBag.Title = "Bổ sung người dùng";
            var model = new UserAccount
            {
                UserId = "",
                Photo = "nophoto.png"
            };
            return View(model);
        }

        /// <summary>
        /// Giao diện chỉnh sửa user
        /// </summary>
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var loginResult = RequireLogin();
                if (loginResult != null) return loginResult;
                if (!HasRole("Admin")) return RedirectToAction("AccessDenied", "Home");

                ViewBag.Title = "Cập nhật thông tin người dùng";
                var model = await _userAccountService.GetUserById(id);
                if (model == null) return RedirectToAction("Index");

                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Lưu dữ liệu user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(string userId, string userName, string displayName, string email, string password, string confirmPassword)
        {
            try
            {
                var loginResult = RequireLogin();
                if (loginResult != null) return loginResult;
                if (!HasRole("Admin")) return RedirectToAction("AccessDenied", "Home");

                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(email))
                {
                    ViewBag.Error = "Vui lòng nhập đầy đủ thông tin bắt buộc.";
                    return View(string.IsNullOrEmpty(userId) ? "Create" : "Edit");
                }

                if (string.IsNullOrEmpty(userId))
                {
                    // THÊM MỚI
                    if (string.IsNullOrWhiteSpace(password) || password != confirmPassword)
                    {
                        ViewBag.Error = "Mật khẩu không hợp lệ hoặc xác nhận không khớp.";
                        return View("Create");
                    }
                    if (password.Length < 6)
                    {
                        ViewBag.Error = "Mật khẩu phải có ít nhất 6 ký tự.";
                        return View("Create");
                    }

                    bool success = await _userAccountService.CreateUser(userName, displayName, email, password);
                    if (success) return RedirectToAction("Index");

                    ViewBag.Error = "Tên đăng nhập hoặc Email đã tồn tại.";
                    return View("Create");
                }
                else
                {
                    // CẬP NHẬT THÔNG TIN (Không bao gồm mật khẩu)
                    bool success = await UpdateUserBasicInfoAsync(userId, displayName, email);
                    if (success) return RedirectToAction("Index");

                    ViewBag.Error = "Có lỗi xảy ra khi cập nhật thông tin.";
                    return View("Edit");
                }
            }
            catch (Exception)
            {
                ViewBag.Error = "Lỗi hệ thống, vui lòng thử lại sau.";
                return View(string.IsNullOrEmpty(userId) ? "Create" : "Edit");
            }
        }

        /// <summary>
        /// Xác nhận xóa user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                var loginResult = RequireLogin();
                if (loginResult != null) return loginResult;
                if (!HasRole("Admin")) return RedirectToAction("AccessDenied", "Home");

                // Không cho phép user tự xóa chính mình
                if (id == GetCurrentUserId())
                {
                    TempData["ErrorMessage"] = "Bạn không thể tự xóa tài khoản của chính mình.";
                    return RedirectToAction("Index");
                }

                bool success = await DeleteUserAsync(id);
                if (success) return RedirectToAction("Index");

                TempData["ErrorMessage"] = "Không thể xóa người dùng này.";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa người dùng.";
                return RedirectToAction("Index");
            }
        }

        // --- Hỗ trợ truy vấn dữ liệu (Private Methods) ---

        private async Task<PaginationSearchResult<UserAccount>> GetUsersAsync(PaginationSearchInput input)
        {
            try
            {
                using (var connection = new SqlConnection(CONNECTION_STRING))
                {
                    await connection.OpenAsync();
                    var searchPattern = $"%{input.SearchValue}%";

                    // SQL lấy dữ liệu kèm RoleNames (STUFF + FOR XML là cách tối ưu cho SQL Server cũ)
                    string sql = @"
                        SELECT u.UserID, u.UserName, u.DisplayName, u.Email, u.Photo,
                               ISNULL(STUFF((SELECT ',' + r.RoleName 
                                             FROM UserRoles ur 
                                             INNER JOIN Roles r ON ur.RoleID = r.RoleID 
                                             WHERE ur.UserID = u.UserID 
                                             FOR XML PATH('')), 1, 1, ''), '') as RoleNames
                        FROM Users u
                        WHERE (@SearchValue = '' OR u.UserName LIKE @SearchValue OR u.DisplayName LIKE @SearchValue OR u.Email LIKE @SearchValue)
                        ORDER BY u.UserName ASC
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                        
                        SELECT COUNT(*) FROM Users 
                        WHERE (@SearchValue = '' OR UserName LIKE @SearchValue OR DisplayName LIKE @SearchValue OR Email LIKE @SearchValue);";

                    using (var multi = await connection.QueryMultipleAsync(sql, new
                    {
                        SearchValue = searchPattern,
                        Offset = (input.Page - 1) * input.PageSize,
                        PageSize = input.PageSize
                    }))
                    {
                        var users = (await multi.ReadAsync<UserAccount>()).ToList();
                        int rowCount = await multi.ReadFirstAsync<int>();

                        return new PaginationSearchResult<UserAccount> { DataItems = users, RowCount = rowCount };
                    }
                }
            }
            catch (Exception)
            {
                return new PaginationSearchResult<UserAccount> { DataItems = new List<UserAccount>(), RowCount = 0 };
            }
        }

        private async Task<bool> UpdateUserBasicInfoAsync(string userId, string displayName, string email)
        {
            try
            {
                using (var connection = new SqlConnection(CONNECTION_STRING))
                {
                    string sql = "UPDATE Users SET DisplayName = @DisplayName, Email = @Email WHERE UserID = @UserId";
                    int rows = await connection.ExecuteAsync(sql, new { userId, displayName, email });
                    return rows > 0;
                }
            }
            catch { return false; }
        }

        private async Task<bool> DeleteUserAsync(string userId)
        {
            try
            {
                using (var connection = new SqlConnection(CONNECTION_STRING))
                {
                    // Lưu ý: Nên xóa trong UserRoles trước nếu không có ON DELETE CASCADE
                    await connection.ExecuteAsync("DELETE FROM UserRoles WHERE UserID = @userId", new { userId });
                    int rows = await connection.ExecuteAsync("DELETE FROM Users WHERE UserID = @userId", new { userId });
                    return rows > 0;
                }
            }
            catch { return false; }
        }
    }
}