using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce535.API.Models
{
    [PrimaryKey(nameof(ProductId) , nameof(OrderId))]
    public class OrderItem
    {
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }
        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
    }
}
