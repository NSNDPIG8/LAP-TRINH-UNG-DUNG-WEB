using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Sales;

namespace SV22T1020436.DataLayers.SQLServer
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Lấy danh sách đơn hàng (phân trang)
        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var parameters = new
            {
                Page = input.Page,
                PageSize = input.PageSize,
                SearchValue = input.SearchValue ?? "",
                Status = (int)input.Status,
                DateFrom = input.DateFrom,
                DateTo = input.DateTo
            };

            var sql = @"
SELECT COUNT(*) 
FROM Orders o
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
WHERE (@SearchValue = '' OR o.OrderID LIKE '%' + @SearchValue + '%' OR c.CustomerName LIKE N'%' + @SearchValue + '%')
AND (@Status = 0 OR o.Status = @Status)
AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)

SELECT o.*, 
       c.CustomerName, c.ContactName AS CustomerContactName,
       c.Email AS CustomerEmail, c.Phone AS CustomerPhone,
       c.Address AS CustomerAddress,
       e.FullName AS EmployeeName,
       s.ShipperName, s.Phone AS ShipperPhone,
       ISNULL((SELECT SUM(od.Quantity * od.SalePrice) 
               FROM OrderDetails od 
               WHERE od.OrderID = o.OrderID), 0) AS TotalPrice
FROM Orders o
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
WHERE (@SearchValue = '' OR o.OrderID LIKE '%' + @SearchValue + '%' OR c.CustomerName LIKE N'%' + @SearchValue + '%')
AND (@Status = 0 OR o.Status = @Status)
AND (@DateFrom IS NULL OR o.OrderTime >= @DateFrom)
AND (@DateTo IS NULL OR o.OrderTime <= @DateTo)
ORDER BY o.OrderID DESC
OFFSET (@Page - 1) * @PageSize ROWS
FETCH NEXT @PageSize ROWS ONLY";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);

            int rowCount = await multi.ReadSingleAsync<int>();
            var data = (await multi.ReadAsync<OrderViewInfo>()).ToList();

            return new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data
            };
        }

        // Lấy thông tin 1 đơn hàng
        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
SELECT o.*, 
       c.CustomerName, c.ContactName AS CustomerContactName,
       c.Email AS CustomerEmail, c.Phone AS CustomerPhone,
       c.Address AS CustomerAddress,
       e.FullName AS EmployeeName,
       s.ShipperName, s.Phone AS ShipperPhone,
       ISNULL((SELECT SUM(od.Quantity * od.SalePrice) 
               FROM OrderDetails od 
               WHERE od.OrderID = o.OrderID), 0) AS TotalPrice
FROM Orders o
LEFT JOIN Customers c ON o.CustomerID = c.CustomerID
LEFT JOIN Employees e ON o.EmployeeID = e.EmployeeID
LEFT JOIN Shippers s ON o.ShipperID = s.ShipperID
WHERE o.OrderID = @orderID";

            return await connection.QueryFirstOrDefaultAsync<OrderViewInfo>(sql, new { orderID });
        }

        // Thêm đơn hàng
        public async Task<int> AddAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
INSERT INTO Orders(CustomerID, OrderTime, DeliveryProvince, DeliveryAddress, Status)
VALUES(@CustomerID, @OrderTime, @DeliveryProvince, @DeliveryAddress, @Status);
SELECT CAST(SCOPE_IDENTITY() AS INT)";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        // Cập nhật đơn hàng
        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
UPDATE Orders
SET CustomerID = @CustomerID,
    DeliveryProvince = @DeliveryProvince,
    DeliveryAddress = @DeliveryAddress,
    EmployeeID = @EmployeeID,
    AcceptTime = @AcceptTime,
    ShipperID = @ShipperID,
    ShippedTime = @ShippedTime,
    FinishedTime = @FinishedTime,
    Status = @Status
WHERE OrderID = @OrderID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        // Xóa đơn hàng
        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.ExecuteAsync("DELETE FROM Orders WHERE OrderID = @orderID", new { orderID }) > 0;
        }

        // Lấy danh sách chi tiết đơn hàng
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
SELECT d.*, p.ProductName, p.Unit, p.Photo
FROM OrderDetails d
JOIN Products p ON d.ProductID = p.ProductID
WHERE d.OrderID = @orderID";

            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql, new { orderID });
            return data.ToList();
        }

        // Lấy 1 chi tiết đơn hàng
        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
SELECT d.*, p.ProductName, p.Unit, p.Photo
FROM OrderDetails d
JOIN Products p ON d.ProductID = p.ProductID
WHERE d.OrderID = @orderID AND d.ProductID = @productID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql, new { orderID, productID });
        }

        // Thêm chi tiết đơn hàng
        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
INSERT INTO OrderDetails(OrderID, ProductID, Quantity, SalePrice)
VALUES(@OrderID, @ProductID, @Quantity, @SalePrice)";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        // Cập nhật chi tiết đơn hàng
        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = @"
UPDATE OrderDetails
SET Quantity = @Quantity, SalePrice = @SalePrice
WHERE OrderID = @OrderID AND ProductID = @ProductID";

            return await connection.ExecuteAsync(sql, data) > 0;
        }

        // Xóa chi tiết đơn hàng
        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            var sql = "DELETE FROM OrderDetails WHERE OrderID = @orderID AND ProductID = @productID";
            return await connection.ExecuteAsync(sql, new { orderID, productID }) > 0;
        }
    }
}
