namespace SV22T1020436.Models.Common
{
    /// <summary>
    /// L?p dùng ?? bi?u di?n k?t qu? truy v?n/tìm ki?m d? li?u d??i d?ng phân trang
    /// </summary>
    /// <typeparam name="T">Ki?u c?a d? li?u truy v?n ???c</typeparam>
    public class PagedResult<T> where T : class
    {
        /// <summary>
        /// Trang ?ang ???c hi?n th?
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        /// S? dòng ???c hi?n th? trên m?i trang (0 có ngh?a là hi?n th? t?t c? các dòng trên m?t trang/không phân trang)
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// T?ng s? dòng d? li?u ???c tìm th?y
        /// </summary>
        public int RowCount { get; set; }

        /// <summary>
        /// Danh sách các dòng d? li?u ???c hi?n th? trên trang hi?n t?i
        /// </summary>
        public List<T> DataItems { get; set; } = new List<T>();

        /// <summary>
        /// T?ng s? trang
        /// </summary>
        public int PageCount
        {
            get
            {
                if (PageSize == 0)
                    return 1;
                return (int)Math.Ceiling((decimal)RowCount / PageSize);
            }
        }

        /// <summary>
        /// Có trang tr??c không?
        /// </summary>
        public bool HasPreviousPage => Page > 1;

        /// <summary>
        /// Có trang sau không?
        /// </summary>
        public bool HasNextPage => Page < PageCount;

        /// <summary>
        /// L?y danh sách các trang ???c hi?n th? trên thanh phân trang
        /// </summary>
        /// <param name="n">S? l??ng trang lân c?n trang hi?n t?i c?n ???c hi?n th?</param>
        public List<PageItem> GetDisplayPages(int n = 5)
        {
            var result = new List<PageItem>();

            if (PageCount == 0)
                return result;

            n = n > 0 ? n : 5; // Giá tr? n không h?p l?, ??t l?i v? m?c ??nh            

            int currentPage = Page;
            if (currentPage < 1)
                currentPage = 1;
            else if (currentPage > PageCount)
                currentPage = PageCount;

            int displayedPages = 2 * n + 1;
            int startPage = currentPage - n;
            int endPage = currentPage + n;

            // N?u thi?u bên trái
            if (startPage < 1)
            {
                endPage += (1 - startPage);
                startPage = 1;
            }

            // N?u thi?u bên ph?i
            if (endPage > PageCount)
            {
                startPage -= (endPage - PageCount);
                endPage = PageCount;
            }

            if (startPage < 1)
                startPage = 1;

            if (endPage - startPage + 1 > displayedPages)
                endPage = startPage + displayedPages - 1;

            // Trang ??u
            if (startPage > 1)
            {
                result.Add(new PageItem(1, currentPage == 1));
                if (startPage > 2)
                    result.Add(new PageItem(0)); // "..."
            }

            // Các trang gi?a
            for (int i = startPage; i <= endPage; i++)
            {
                result.Add(new PageItem(i, i == currentPage));
            }

            // Trang cu?i
            if (endPage < PageCount)
            {
                if (endPage < PageCount - 1)
                    result.Add(new PageItem(0)); // "..."
                result.Add(new PageItem(PageCount, currentPage == PageCount));
            }

            return result;
        }
    }
}