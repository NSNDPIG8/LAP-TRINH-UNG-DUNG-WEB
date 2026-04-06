using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.HR;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Employees
    /// trong cơ sở dữ liệu SQL Server.
    /// Lớp này cài đặt interface IEmployeeRepository
    /// và sử dụng thư viện Dapper để thao tác dữ liệu.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Employee>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var parameters = new
                {
                    searchValue = input.SearchValue,
                    offset = input.Offset,
                    pageSize = input.PageSize
                };

                string countSql = @"SELECT COUNT(*)
                                    FROM Employees
                                    WHERE FullName LIKE '%' + @searchValue + '%'
                                       OR Phone LIKE '%' + @searchValue + '%'";

                result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                string querySql = input.PageSize == 0
                    ? @"SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking
                        FROM Employees
                        WHERE FullName LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%'
                        ORDER BY FullName"
                    : @"SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking
                        FROM Employees
                        WHERE FullName LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%'
                        ORDER BY FullName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var data = await connection.QueryAsync<Employee>(querySql, parameters);
                result.DataItems = data.ToList();
            }

            return result;
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT EmployeeID, FullName, BirthDate, Address, Phone, Email, Photo, IsWorking
                               FROM Employees WHERE EmployeeID = @id";
                return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Employee data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Employees
                               (FullName, BirthDate, Address, Phone, Email, Photo, IsWorking)
                               VALUES
                               (@FullName, @BirthDate, @Address, @Phone, @Email, @Photo, @IsWorking);
                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Employee data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Employees
                               SET FullName = @FullName, BirthDate = @BirthDate,
                                   Address = @Address, Phone = @Phone,
                                   Email = @Email, Photo = @Photo, IsWorking = @IsWorking
                               WHERE EmployeeID = @EmployeeID";
                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Employees WHERE EmployeeID = @id";
                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Orders WHERE EmployeeID = @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
                return count > 0;
            }
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = id == 0
                    ? "SELECT COUNT(*) FROM Employees WHERE Email = @email"
                    : "SELECT COUNT(*) FROM Employees WHERE Email = @email AND EmployeeID <> @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });
                return count == 0;
            }
        }

        public async Task<bool> SetPasswordAsync(int employeeID, string passwordHash)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = "UPDATE Employees SET Password = @passwordHash WHERE EmployeeID = @employeeID";
            return await connection.ExecuteAsync(sql, new { employeeID, passwordHash }) > 0;
        }

        public async Task<string?> GetRoleNamesAsync(int employeeID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteScalarAsync<string>(
                "SELECT RoleNames FROM Employees WHERE EmployeeID = @employeeID", new { employeeID });
        }

        public async Task<bool> UpdateRoleNamesAsync(int employeeID, string roleNames)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "UPDATE Employees SET RoleNames = @roleNames WHERE EmployeeID = @employeeID",
                new { employeeID, roleNames }) > 0;
        }
    }
}
