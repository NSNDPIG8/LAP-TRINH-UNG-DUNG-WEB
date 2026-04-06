using SV22T1020436.DataLayers.Interfaces;
using SV22T1020436.DataLayers.SQLServer;
using SV22T1020436.Models.Common;
using SV22T1020436.Models.Sales;

namespace SV22T1020436.BusinessLayers
{
    /// <summary>
    /// Cung cấp các chức năng xử lý dữ liệu liên quan đến bán hàng
    /// bao gồm: đơn hàng (Order) và chi tiết đơn hàng (OrderDetail).
    /// </summary>
    public static class SalesDataService
    {
        private static IOrderRepository orderDB
            => new OrderRepository(Configuration.ConnectionString);

        #region Order

        /// <summary>
        /// Tìm kiếm và lấy danh sách đơn hàng dưới dạng phân trang
        /// </summary>
        public static async Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = 10,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0
                };
            }

            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize < 0) input.PageSize = 10;
            input.SearchValue ??= "";

            return await orderDB.ListAsync(input);
        }

        /// <summary>
        /// Lấy danh sách đơn hàng theo khách hàng
        /// </summary>
        public static async Task<PagedResult<OrderViewInfo>> ListOrdersByCustomerAsync(int customerID, OrderSearchInput input)
        {
            if (customerID <= 0)
                return new PagedResult<OrderViewInfo>() { Page = 1, PageSize = input?.PageSize ?? 10, RowCount = 0 };

            if (input == null)
                input = new OrderSearchInput() { Page = 1, PageSize = 10, SearchValue = "", Status = (OrderStatusEnum)0 };

            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize < 0) input.PageSize = 10;
            input.SearchValue ??= "";

            var all = await orderDB.ListAsync(input);
            var filtered = all.DataItems.Where(o => o.CustomerID == customerID).ToList();

            return new PagedResult<OrderViewInfo>()
            {
                Page = all.Page,
                PageSize = all.PageSize,
                RowCount = filtered.Count,
                DataItems = filtered
            };
        }

        /// <summary>
        /// Lấy thông tin chi tiết của một đơn hàng
        /// </summary>
        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return null;

            return await orderDB.GetAsync(orderID);
        }

        /// <summary>
        /// Lấy đơn hàng theo customerID (phục vụ Shop)
        /// </summary>
        public static async Task<OrderViewInfo?> GetOrderByCustomerAsync(int customerID, int orderID)
        {
            if (customerID <= 0 || orderID <= 0) return null;

            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.CustomerID != customerID) return null;

            return order;
        }

        /// <summary>
        /// Tạo đơn hàng mới
        /// </summary>
        public static async Task<int> AddOrderAsync(int customerID, string deliveryAddress, string deliveryProvince)
        {
            if (string.IsNullOrWhiteSpace(deliveryAddress))
                return 0;

            if (string.IsNullOrWhiteSpace(deliveryProvince))
                return 0;

            var order = new Order()
            {
                CustomerID = customerID == 0 ? null : customerID,
                DeliveryAddress = deliveryAddress.Trim(),
                DeliveryProvince = deliveryProvince.Trim(),
                Status = OrderStatusEnum.New,
                OrderTime = DateTime.Now
            };

            return await orderDB.AddAsync(order);
        }

        /// <summary>
        /// Cập nhật đơn hàng (chỉ khi trạng thái New)
        /// </summary>
        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            if (data == null || data.OrderID <= 0)
                return false;

            if (!data.CustomerID.HasValue || data.CustomerID.Value <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(data.DeliveryAddress) ||
                string.IsNullOrWhiteSpace(data.DeliveryProvince))
                return false;

            var oldOrder = await orderDB.GetAsync(data.OrderID);
            if (oldOrder == null || oldOrder.Status != OrderStatusEnum.New)
                return false;

            // Giữ nguyên các cột hệ thống
            data.OrderTime = oldOrder.OrderTime;
            data.AcceptTime = oldOrder.AcceptTime;
            data.ShippedTime = oldOrder.ShippedTime;
            data.FinishedTime = oldOrder.FinishedTime;
            data.EmployeeID = oldOrder.EmployeeID;
            data.ShipperID = oldOrder.ShipperID;
            data.Status = oldOrder.Status;

            return await orderDB.UpdateAsync(data);
        }

        /// <summary>
        /// Xóa đơn hàng (chỉ khi New / Rejected / Cancelled)
        /// </summary>
        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            if (orderID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Rejected &&
                order.Status != OrderStatusEnum.Cancelled)
                return false;

            return await orderDB.DeleteAsync(orderID);
        }

        #endregion

        #region Order Status Processing

        /// <summary>
        /// Duyệt đơn hàng
        /// </summary>
        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Từ chối đơn hàng
        /// </summary>
        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Accepted)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Giao đơn hàng
        /// </summary>
        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.Accepted)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        /// <summary>
        /// Hoàn tất đơn hàng
        /// </summary>
        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.Shipping)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        #endregion

        #region Order Detail

        /// <summary>
        /// Lấy danh sách mặt hàng của đơn hàng
        /// </summary>
        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            if (orderID <= 0)
                return new List<OrderDetailViewInfo>();

            return await orderDB.ListDetailsAsync(orderID);
        }

        /// <summary>
        /// Lấy chi tiết một mặt hàng trong đơn hàng
        /// </summary>
        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return null;

            return await orderDB.GetDetailAsync(orderID, productID);
        }

        /// <summary>
        /// Thêm mặt hàng vào đơn hàng
        /// </summary>
        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            if (data == null || data.OrderID <= 0 || data.ProductID <= 0 || data.Quantity <= 0 || data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            var oldDetail = await orderDB.GetDetailAsync(data.OrderID, data.ProductID);
            if (oldDetail != null)
            {
                return await orderDB.UpdateDetailAsync(new OrderDetail()
                {
                    OrderID = data.OrderID,
                    ProductID = data.ProductID,
                    Quantity = oldDetail.Quantity + data.Quantity,
                    SalePrice = data.SalePrice
                });
            }

            return await orderDB.AddDetailAsync(data);
        }

        /// <summary>
        /// Cập nhật mặt hàng trong đơn hàng
        /// </summary>
        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            if (data == null || data.OrderID <= 0 || data.ProductID <= 0 || data.Quantity <= 0 || data.SalePrice < 0)
                return false;

            var order = await orderDB.GetAsync(data.OrderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.UpdateDetailAsync(data);
        }

        /// <summary>
        /// Xóa mặt hàng khỏi đơn hàng
        /// </summary>
        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            if (orderID <= 0 || productID <= 0)
                return false;

            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            return await orderDB.DeleteDetailAsync(orderID, productID);
        }

        #endregion
    }
}