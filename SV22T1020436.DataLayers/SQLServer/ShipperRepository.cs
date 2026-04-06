using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Partner;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Shippers
    /// trong cơ sở dữ liệu SQL Server.
    /// Lớp này cài đặt interface IGenericRepository&lt;Shipper&gt;
    /// và sử dụng thư viện Dapper để thao tác với dữ liệu.
    /// </summary>
    public class ShipperRepository : IGenericRepository<Shipper>
    {
        private readonly string _connectionString;

        public ShipperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Shipper>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Shipper>()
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

                string countSql = @"SELECT COUNT(*) FROM Shippers
                                    WHERE ShipperName LIKE '%' + @searchValue + '%'";

                result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                string querySql = input.PageSize == 0
                    ? @"SELECT * FROM Shippers
                        WHERE ShipperName LIKE '%' + @searchValue + '%'
                        ORDER BY ShipperName"
                    : @"SELECT * FROM Shippers
                        WHERE ShipperName LIKE '%' + @searchValue + '%'
                        ORDER BY ShipperName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var data = await connection.QueryAsync<Shipper>(querySql, parameters);
                result.DataItems = data.ToList();
            }

            return result;
        }

        public async Task<Shipper?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Shippers WHERE ShipperID = @id";
                return await connection.QueryFirstOrDefaultAsync<Shipper>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Shipper data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Shippers(ShipperName, Phone)
                               VALUES(@ShipperName, @Phone);
                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Shipper data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Shippers
                               SET ShipperName = @ShipperName, Phone = @Phone
                               WHERE ShipperID = @ShipperID";
                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Shippers WHERE ShipperID = @id";
                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Orders WHERE ShipperID = @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
                return count > 0;
            }
        }
    }
}
