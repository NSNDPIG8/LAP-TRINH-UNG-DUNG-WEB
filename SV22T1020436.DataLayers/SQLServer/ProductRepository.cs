using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Catalog;
using SV22T1020436.Models.Common;

namespace SV22T1020436.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu cho mặt hàng (Products)
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm kiếm mặt hàng và trả về dữ liệu phân trang
        /// </summary>
        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            var result = new PagedResult<Product>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            using var connection = new SqlConnection(_connectionString);

            string where = "WHERE (ProductName LIKE '%' + @SearchValue + '%')";

            if (input.CategoryID > 0) where += " AND CategoryID = @CategoryID";
            if (input.SupplierID > 0) where += " AND SupplierID = @SupplierID";
            if (input.MinPrice > 0) where += " AND Price >= @MinPrice";
            if (input.MaxPrice > 0) where += " AND Price <= @MaxPrice";

            string countSql = $"SELECT COUNT(*) FROM Products {where}";
            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql, input);

            string sql = $@"SELECT * FROM Products {where}
                            ORDER BY ProductName
                            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Product>(sql, input);
            result.DataItems = data.ToList();

            return result;
        }

        /// <summary>
        /// Lấy thông tin chi tiết 1 mặt hàng
        /// </summary>
        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM Products WHERE ProductID = @productID", new { productID });
        }

        /// <summary>
        /// Thêm mặt hàng mới
        /// </summary>
        public async Task<int> AddAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Products
                           (ProductName, ProductDescription, SupplierID, CategoryID, Unit, Price, Photo, IsSelling)
                           VALUES
                           (@ProductName, @ProductDescription, @SupplierID, @CategoryID, @Unit, @Price, @Photo, @IsSelling);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Products
                           SET ProductName = @ProductName, ProductDescription = @ProductDescription,
                               SupplierID = @SupplierID, CategoryID = @CategoryID,
                               Unit = @Unit, Price = @Price, Photo = @Photo, IsSelling = @IsSelling
                           WHERE ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync("DELETE FROM Products WHERE ProductID = @productID", new { productID }) > 0;
        }

        /// <summary>
        /// Kiểm tra mặt hàng có đang được sử dụng trong OrderDetails không
        /// </summary>
        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            int count = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM OrderDetails WHERE ProductID = @productID", new { productID });
            return count > 0;
        }

        // ========================
        // PRODUCT ATTRIBUTES
        // ========================

        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            var data = await connection.QueryAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE ProductID = @productID ORDER BY DisplayOrder",
                new { productID });
            return data.ToList();
        }

        public async Task<PagedResult<ProductAttribute>> ListAttributesAsync(int productID, PaginationSearchInput input)
        {
            var result = new PagedResult<ProductAttribute>() { Page = input.Page, PageSize = input.PageSize };

            using var connection = new SqlConnection(_connectionString);

            string where = @"WHERE ProductID = @productID 
                              AND (AttributeName LIKE '%' + @SearchValue + '%' 
                                   OR AttributeValue LIKE '%' + @SearchValue + '%')";

            var parameters = new DynamicParameters(input);
            parameters.Add("productID", productID);

            result.RowCount = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM ProductAttributes {where}", parameters);

            string sql = $@"SELECT * FROM ProductAttributes {where}
                            ORDER BY DisplayOrder
                            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<ProductAttribute>(sql, parameters);
            result.DataItems = data.ToList();

            return result;
        }

        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(
                "SELECT * FROM ProductAttributes WHERE AttributeID = @attributeID", new { attributeID });
        }

        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductAttributes(ProductID, AttributeName, AttributeValue, DisplayOrder)
                           VALUES(@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductAttributes
                           SET AttributeName = @AttributeName, AttributeValue = @AttributeValue, DisplayOrder = @DisplayOrder
                           WHERE AttributeID = @AttributeID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "DELETE FROM ProductAttributes WHERE AttributeID = @attributeID", new { attributeID }) > 0;
        }

        // ========================
        // PRODUCT PHOTOS
        // ========================

        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);
            var data = await connection.QueryAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE ProductID = @productID ORDER BY DisplayOrder",
                new { productID });
            return data.ToList();
        }

        public async Task<PagedResult<ProductPhoto>> ListPhotosAsync(int productID, PaginationSearchInput input)
        {
            var result = new PagedResult<ProductPhoto>() { Page = input.Page, PageSize = input.PageSize };

            using var connection = new SqlConnection(_connectionString);

            string where = "WHERE ProductID = @productID AND (Description LIKE '%' + @SearchValue + '%')";

            var parameters = new DynamicParameters(input);
            parameters.Add("productID", productID);

            result.RowCount = await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM ProductPhotos {where}", parameters);

            string sql = $@"SELECT * FROM ProductPhotos {where}
                            ORDER BY DisplayOrder
                            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<ProductPhoto>(sql, parameters);
            result.DataItems = data.ToList();

            return result;
        }

        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(
                "SELECT * FROM ProductPhotos WHERE PhotoID = @photoID", new { photoID });
        }

        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductPhotos(ProductID, Photo, Description, DisplayOrder, IsHidden)
                           VALUES(@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductPhotos
                           SET Photo = @Photo, Description = @Description,
                               DisplayOrder = @DisplayOrder, IsHidden = @IsHidden
                           WHERE PhotoID = @PhotoID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "DELETE FROM ProductPhotos WHERE PhotoID = @photoID", new { photoID }) > 0;
        }
    }
}
