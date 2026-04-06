namespace SV22T1020436.Models.Sales
{
    /// <summary>
    /// Thông tin don hàng khi hi?n th? trong danh sách tìm ki?m (DTO)
    /// </summary>
    public class OrderSearchInfo : Order
    {
        /// <summary>
        /// Tên khách hàng
        /// </summary>
        public string CustomerName { get; set; } = "";
        /// <summary>
        /// Ði?n tho?i khách hàng
        /// </summary>
        public string CustomerPhone { get; set; } = "";
        /// <summary>
        /// Tên nhân viên ph? trách don hàng
        /// </summary>
        public string EmployeeName { get; set; } = "";
        /// <summary>
        /// T?ng s? ti?n
        /// </summary>
        public decimal SumOfPrice { get; set; }
    }


}
