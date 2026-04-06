namespace SV22T1020436.Models.Catalog
{
    /// <summary>
    /// M?t hàng
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Mã m?t hàng
        /// </summary>
        public int ProductID { get; set; }

        /// <summary>
        /// Tên m?t hàng
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Mô t? m?t hàng
        /// </summary>
        public string? ProductDescription { get; set; }

        /// <summary>
        /// Mã nhà cung c?p
        /// </summary>
        public int? SupplierID { get; set; }

        /// <summary>
        /// Mã lo?i hàng
        /// </summary>
        public int? CategoryID { get; set; }

        /// <summary>
        /// ??n v? tính
        /// </summary>
        public string Unit { get; set; } = string.Empty;

        /// <summary>
        /// Giá
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Tên file ?nh ??i di?n c?a m?t hàng (n?u có)
        /// </summary>
        public string? Photo { get; set; }

        /// <summary>
        /// M?t hàng hi?n có ?ang ???c bán hay không?
        /// </summary>
        public bool IsSelling { get; set; }
    }
}