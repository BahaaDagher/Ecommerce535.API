using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce535.API.DTOs.Request
{
    public class CreateUpdateProduct
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public IFormFile ImageFile { get; set; }
        public List<IFormFile> SubImages { get; set; }
        public List<string> Colors { get; set; }

    }
}
