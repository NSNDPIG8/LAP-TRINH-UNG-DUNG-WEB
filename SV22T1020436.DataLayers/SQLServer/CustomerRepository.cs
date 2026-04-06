using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Partner;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Customers
    /// trong cơ sở dữ liệu SQL Server.
    /// Lớp này cài đặt interface ICustomerRepository
    /// và sử dụng thư viện Dapper để thao tác dữ liệu.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Customer>()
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
                                    FROM Customers
                                    WHERE CustomerName LIKE '%' + @searchValue + '%'
                                       OR ContactName LIKE '%' + @searchValue + '%'
                                       OR Phone LIKE '%' + @searchValue + '%'
                                       OR Email LIKE '%' + @searchValue + '%'";

                result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                string querySql = input.PageSize == 0
                    ? @"SELECT CustomerID, CustomerName, ContactName, Province,
                               Address, Phone, Email, IsLocked, Password, Photo
                        FROM Customers
                        WHERE CustomerName LIKE '%' + @searchValue + '%'
                           OR ContactName LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%'
                           OR Email LIKE '%' + @searchValue + '%'
                        ORDER BY CustomerName"
                    : @"SELECT CustomerID, CustomerName, ContactName, Province,
                               Address, Phone, Email, IsLocked, Password, Photo
                        FROM Customers
                        WHERE CustomerName LIKE '%' + @searchValue + '%'
                           OR ContactName LIKE '%' + @searchValue + '%'
                           OR Phone LIKE '%' + @searchValue + '%'
                           OR Email LIKE '%' + @searchValue + '%'
                        ORDER BY CustomerName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var data = await connection.QueryAsync<Customer>(querySql, parameters);
                result.DataItems = data.ToList();
            }

            return result;
        }

        public async Task<Customer?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT CustomerID, CustomerName, ContactName, Province,
                                      Address, Phone, Email, IsLocked, Password, Photo
                               FROM Customers WHERE CustomerID = @id";
                return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Customer data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Customers
                               (CustomerName, ContactName, Province, Address, Phone, Email, IsLocked, Password, Photo)
                               VALUES
                               (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @IsLocked, @Password, @Photo);
                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Customer data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Customers
                               SET CustomerName = @CustomerName, ContactName = @ContactName,
                                   Province = @Province, Address = @Address,
                                   Phone = @Phone, Email = @Email, IsLocked = @IsLocked, Password = @Password, Photo = @Photo
                               WHERE CustomerID = @CustomerID";
                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Customers WHERE CustomerID = @id";
                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
                return count > 0;
            }
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = id == 0
                    ? "SELECT COUNT(*) FROM Customers WHERE Email = @email"
                    : "SELECT COUNT(*) FROM Customers WHERE Email = @email AND CustomerID <> @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });
                return count == 0;
            }
        }
    }
}
