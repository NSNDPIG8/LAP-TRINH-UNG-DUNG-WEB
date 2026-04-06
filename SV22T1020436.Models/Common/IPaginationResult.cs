namespace SV22T1020436.Models.Common
{
    /// <summary>
    /// Interface dùng cho phân trang, cho phép _Pager partial view dùng chung
    /// </summary>
    public interface IPaginationResult
    {
        int Page { get; set; }
        int PageSize { get; set; }
        int RowCount { get; set; }
        int PageCount { get; }
        bool HasPreviousPage { get; }
        bool HasNextPage { get; }
    }
}
