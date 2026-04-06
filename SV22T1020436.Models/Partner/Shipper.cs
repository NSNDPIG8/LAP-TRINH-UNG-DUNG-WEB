namespace SV22T1020436.Models.Partner
{
    /// <summary>
    /// Ng??i giao hàng
    /// </summary>
    public class Shipper
    {
        /// <summary>
        /// Mã ng??i giao hàng
        /// </summary>
        public int ShipperID { get; set; }

        /// <summary>
        /// Tên ng??i giao hàng
        /// </summary>
        public string ShipperName { get; set; } = string.Empty;

        /// <summary>
        /// ?i?n tho?i
        /// </summary>
        public string? Phone { get; set; }
    }
}