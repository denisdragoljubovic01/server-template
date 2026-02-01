namespace Server.Models.Request
{
    public class PageRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int OrderIndicator { get; set; } = 0;
        public string? SortField { get; set; } = string.Empty;
        private string? textSearch { get; set; } = string.Empty;
        public string? TextSearch
        {
            get
            {
                return textSearch;
            }
         
            set
            {
                textSearch = value?.Trim().ToLower();
            }
        }
    }
}