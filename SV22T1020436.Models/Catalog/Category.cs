namespace SV22T1020436.Models.Catalog
{
    /// <summary>
    /// Lo?i hàng
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Mã lo?i hàng
        /// </summary>
        public int CategoryID { get; set; }

        /// <summary>
        /// Tên lo?i hàng
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Mô t? lo?i hàng
        /// </summary>
        public string? Description { get; set; }
    }
}