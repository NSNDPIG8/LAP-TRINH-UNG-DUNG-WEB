using SV22T1020436.Models.Security;

namespace SV22T1020436.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu liên quan đến tài khoản
    /// </summary>
    public interface IUserAccountRepository
    {
        /// <summary>
        /// Kiểm tra xem tên đăng nhập và mật khẩu có hợp lệ không.
        /// Trả về thông tin tài khoản nếu hợp lệ, ngược lại trả về null.
        /// </summary>
        Task<UserAccount?> Authorize(string userName, string password);

        /// <summary>
        /// Đổi mật khẩu của tài khoản
        /// </summary>
        Task<bool> ChangePassword(string userName, string password);
    }
}
