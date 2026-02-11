namespace ProductSearchAPI.Models
{
    public class ProductSearchRequest
    {
        public string Search { get; set; }
        public string Category { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "price";
        public bool Desc { get; set; }
    }
}
