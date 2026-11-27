namespace Ecommerce535.API.DTOs.Response
{
    public class ProductResponse
    {
        public IEnumerable<Product> Products { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
    }
}
