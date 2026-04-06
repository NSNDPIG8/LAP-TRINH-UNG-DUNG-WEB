namespace SV22T1020436.Models.Sales
{
    /// <summary>
    /// Thông tin của một đơn hàng khi xem chi tiết (DTO)
    /// </summary>
    public class OrderViewInfo : Order
    {
        public string EmployeeName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string CustomerContactName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string CustomerPhone { get; set; } = "";
        public string CustomerAddress { get; set; } = "";
        public string ShipperName { get; set; } = "";
        public string ShipperPhone { get; set; } = "";
        public decimal? TotalPrice { get; set; }
    }
}
