using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.DataDictionary;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý dữ liệu tỉnh thành
    /// </summary>
    public class ProvinceRepository : IDataDictionaryRepository<Province>
    {
        private readonly string _connectionString;

        public ProvinceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy danh sách tỉnh thành
        /// </summary>
        public async Task<List<Province>> ListAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = "SELECT ProvinceName FROM Provinces ORDER BY ProvinceName";
            var data = await connection.QueryAsync<Province>(sql);
            return data.ToList();
        }

        /// <summary>
        /// Tìm kiếm và lấy danh sách tỉnh thành dưới dạng phân trang
        /// </summary>
        public async Task<PagedResult<Province>> ListAsync(PaginationSearchInput input)
        {
            var result = new PagedResult<Province>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            string where = "WHERE (ProvinceName LIKE '%' + @SearchValue + '%')";

            string countSql = $"SELECT COUNT(*) FROM Provinces {where}";
            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, input);

            string sql = $@"SELECT ProvinceName
                            FROM Provinces
                            {where}
                            ORDER BY ProvinceName
                            OFFSET @Offset ROWS
                            FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Province>(sql, input);
            result.DataItems = data.ToList();

            return result;
        }
    }
}
