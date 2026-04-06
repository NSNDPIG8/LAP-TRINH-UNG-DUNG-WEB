namespace SV22T1020436.Models.Common
{
    /// <summary>
    /// Lớp dùng để biểu diễn kết quả của một truy vấn/tìm kiếm 
    /// dữ liệu đơn giản dưới dạng phân trang
    /// </summary>
    /// <typeparam name="T">Kiểu dữ liệu của các phần tử trong danh sách kết quả</typeparam>
    public class PaginationSearchResult<T>
    {
        /// <summary>
        /// Danh sách các phần tử dữ liệu tìm được trên trang hiện tại
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();
        
        /// <summary>
        /// Tổng số dòng dữ liệu tìm được (tất cả các trang)
        /// </summary>
        public int RowCount { get; set; }
        
        /// <summary>
        /// Tổng số trang
        /// </summary>
        public int PageCount 
        { 
            get
            {
                if (PageSize == 0)
                    return 1;
                return (int)Math.Ceiling((double)RowCount / PageSize);
            }
        }
        
        /// <summary>
        /// Số dòng trên mỗi trang
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// Trang hiện tại
        /// </summary>
        public int CurrentPage { get; set; }
        
        /// <summary>
        /// Giá trị tìm kiếm đã sử dụng
        /// </summary>
        public string SearchValue { get; set; } = "";
    }
}
