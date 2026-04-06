using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Partner;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp cài đặt các chức năng truy xuất dữ liệu đối với bảng Suppliers
    /// trong SQL Server.
    /// Lớp này sử dụng thư viện Dapper để thực hiện các thao tác CRUD
    /// và cài đặt interface IGenericRepository&lt;Supplier&gt;.
    /// </summary>
    public class SupplierRepository : IGenericRepository<Supplier>
    {
        private readonly string _connectionString;

        public SupplierRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Supplier>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Supplier>()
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

                string countSql = @"SELECT COUNT(*) FROM Suppliers
                                    WHERE SupplierName LIKE '%' + @searchValue + '%'
                                       OR ContactName LIKE '%' + @searchValue + '%'";

                result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                string querySql = input.PageSize == 0
                    ? @"SELECT * FROM Suppliers
                        WHERE SupplierName LIKE '%' + @searchValue + '%'
                           OR ContactName LIKE '%' + @searchValue + '%'
                        ORDER BY SupplierName"
                    : @"SELECT * FROM Suppliers
                        WHERE SupplierName LIKE '%' + @searchValue + '%'
                           OR ContactName LIKE '%' + @searchValue + '%'
                        ORDER BY SupplierName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var data = await connection.QueryAsync<Supplier>(querySql, parameters);
                result.DataItems = data.ToList();
            }

            return result;
        }

        public async Task<Supplier?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Suppliers WHERE SupplierID = @id";
                return await connection.QueryFirstOrDefaultAsync<Supplier>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Supplier data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Suppliers
                               (SupplierName, ContactName, Province, Address, Phone, Email)
                               VALUES
                               (@SupplierName, @ContactName, @Province, @Address, @Phone, @Email);
                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Supplier data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Suppliers
                               SET SupplierName = @SupplierName, ContactName = @ContactName,
                                   Province = @Province, Address = @Address,
                                   Phone = @Phone, Email = @Email
                               WHERE SupplierID = @SupplierID";
                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Suppliers WHERE SupplierID = @id";
                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Products WHERE SupplierID = @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
                return count > 0;
            }
        }
    }
}
