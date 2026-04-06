namespace SV22T1020436.Models.Sales
{
    public static class OrderStatusExtensions
    {
        public static string GetDescription(this OrderStatusEnum status)
        {
            return status switch
            {
                OrderStatusEnum.Rejected  => "Đơn hàng bị từ chối",
                OrderStatusEnum.Cancelled => "Đơn hàng đã bị hủy",
                OrderStatusEnum.New       => "Đơn hàng vừa tạo",
                OrderStatusEnum.Accepted  => "Đơn hàng đã được duyệt",
                OrderStatusEnum.Shipping  => "Đơn hàng đang được vận chuyển",
                OrderStatusEnum.Completed => "Đơn hàng đã hoàn tất",
                _                         => ""
            };
        }
    }
}
