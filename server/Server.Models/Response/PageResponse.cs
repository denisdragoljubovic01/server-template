namespace Server.Models.Response
{
    public class PageResponse<T>
    {
        public int TotalRows { get; set; } = 0;
        public List<T> Rows { get; set; } = new List<T>(); 
    }
}