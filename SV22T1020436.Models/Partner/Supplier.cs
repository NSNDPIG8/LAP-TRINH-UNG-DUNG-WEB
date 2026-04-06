namespace SV22T1020436.Models.Partner
{
    /// <summary>
    /// Nhà cung c?p
    /// </summary>
    public class Supplier
    {
        /// <summary>
        /// Mã nhà cung c?p
        /// </summary>
        public int SupplierID { get; set; }

        /// <summary>
        /// Tên nhà cung c?p
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>
        /// Tên giao d?ch
        /// </summary>
        public string ContactName { get; set; } = string.Empty;

        /// <summary>
        /// T?nh thành
        /// </summary>
        public string? Province { get; set; }

        /// <summary>
        /// ??a ch?
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// ?i?n tho?i
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string? Email { get; set; }
    }
}