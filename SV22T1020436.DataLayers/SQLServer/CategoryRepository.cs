using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Common;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đối với bảng Categories
    /// trong cơ sở dữ liệu SQL Server.
    /// Lớp này cài đặt interface IGenericRepository&lt;Category&gt;
    /// và sử dụng thư viện Dapper để thao tác dữ liệu.
    /// </summary>
    public class CategoryRepository : IGenericRepository<Category>
    {
        private readonly string _connectionString;

        public CategoryRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<PagedResult<Category>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Category>()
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
                                    FROM Categories
                                    WHERE CategoryName LIKE '%' + @searchValue + '%'";

                result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);

                string querySql = input.PageSize == 0
                    ? @"SELECT * FROM Categories
                        WHERE CategoryName LIKE '%' + @searchValue + '%'
                        ORDER BY CategoryName"
                    : @"SELECT * FROM Categories
                        WHERE CategoryName LIKE '%' + @searchValue + '%'
                        ORDER BY CategoryName
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

                var data = await connection.QueryAsync<Category>(querySql, parameters);
                result.DataItems = data.ToList();
            }

            return result;
        }

        public async Task<Category?> GetAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Categories WHERE CategoryID = @id";
                return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { id });
            }
        }

        public async Task<int> AddAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Categories(CategoryName, Description)
                               VALUES(@CategoryName, @Description);
                               SELECT CAST(SCOPE_IDENTITY() AS INT);";
                return await connection.ExecuteScalarAsync<int>(sql, data);
            }
        }

        public async Task<bool> UpdateAsync(Category data)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Categories
                               SET CategoryName = @CategoryName, Description = @Description
                               WHERE CategoryID = @CategoryID";
                int rows = await connection.ExecuteAsync(sql, data);
                return rows > 0;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Categories WHERE CategoryID = @id";
                int rows = await connection.ExecuteAsync(sql, new { id });
                return rows > 0;
            }
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM Products WHERE CategoryID = @id";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { id });
                return count > 0;
            }
        }
    }
}
