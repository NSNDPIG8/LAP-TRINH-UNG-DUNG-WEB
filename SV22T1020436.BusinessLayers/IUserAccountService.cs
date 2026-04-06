using SV22T1020436.Models.Security;

namespace SV22T1020436.BusinessLayers
{
    /// <summary>
    /// Interface cho các dịch vụ liên quan đến tài khoản người dùng
    /// </summary>
    public interface IUserAccountService
    {
        /// <summary>
        /// Xác thực người dùng dựa trên email và mật khẩu
        /// </summary>
        /// <param name="email">Email đăng nhập</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>Thông tin tài khoản nếu xác thực thành công, null nếu thất bại</returns>
        Task<UserAccount?> Authenticate(string email, string password);

        /// <summary>
        /// Lấy thông tin tài khoản theo ID
        /// </summary>
        /// <param name="userId">ID tài khoản</param>
        /// <returns>Thông tin tài khoản</returns>
        Task<UserAccount?> GetUserById(string userId);

        /// <summary>
        /// Đổi mật khẩu người dùng
        /// </summary>
        /// <param name="userId">ID tài khoản</param>
        /// <param name="oldPassword">Mật khẩu cũ</param>
        /// <param name="newPassword">Mật khẩu mới</param>
        /// <returns>True nếu thành công, false nếu thất bại</returns>
        Task<bool> ChangePassword(string userId, string oldPassword, string newPassword);

        /// <summary>
        /// Tạo tài khoản người dùng mới
        /// </summary>
        /// <param name="userName">Tên đăng nhập</param>
        /// <param name="displayName">Tên hiển thị</param>
        /// <param name="email">Email</param>
        /// <param name="password">Mật khẩu</param>
        /// <returns>True nếu thành công, false nếu thất bại</returns>
        Task<bool> CreateUser(string userName, string displayName, string email, string password);

        /// <summary>
        /// Kiểm tra email đã tồn tại chưa
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <returns>True nếu đã tồn tại, false nếu chưa</returns>
        Task<bool> EmailExists(string email);
    }
}
