using SV22T1020436.Models.HR;

namespace SV22T1020436.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Employee
    /// </summary>
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        /// <summary>
        /// Kiểm tra xem email của nhân viên có hợp lệ không
        /// </summary>
        Task<bool> ValidateEmailAsync(string email, int id = 0);

        /// <summary>Đặt mật khẩu cho nhân viên</summary>
        Task<bool> SetPasswordAsync(int employeeID, string passwordHash);

        /// <summary>Lấy danh sách role của nhân viên (chuỗi phân cách bởi dấu phẩy)</summary>
        Task<string?> GetRoleNamesAsync(int employeeID);

        /// <summary>Cập nhật danh sách role của nhân viên</summary>
        Task<bool> UpdateRoleNamesAsync(int employeeID, string roleNames);
    }
}
