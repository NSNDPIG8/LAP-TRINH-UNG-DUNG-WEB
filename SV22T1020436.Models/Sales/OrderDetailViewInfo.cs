namespace SV22T1020436.Models.Sales
{
    /// <summary>
    /// DTO hiển thị thông tin chi tiết của mặt hàng trong đơn hàng
    /// </summary>
    public class OrderDetailViewInfo : OrderDetail
    {
        public string ProductName { get; set; } = "";
        public string Unit { get; set; } = "";
        public string Photo { get; set; } = "";
    }
}
