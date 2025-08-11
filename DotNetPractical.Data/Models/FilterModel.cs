namespace DotNetPractical.Data.Models
{
    public class FilterModel
    {
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 1000;
        public string SortOrderBy { get; set; } = string.Empty;
        public string SortOrderColumn { get; set; } = string.Empty;
        public string? SearchText { get; set; } = string.Empty;
    }
}
