namespace Ecommerce535.API.Models
{
    public enum OrderStatus
    {
        Pending  , 
        InProgress , 
        Shipped  , 
        Completed  , 
        Canceled 
    }
    public enum PaymentMethod
    {
        Cash  , 
        Card
    }
    public class Order
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus OrderStatus  { get; set; } = OrderStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 

        public string? SessionId { get; set; }
        public string? TransactionId  { get; set; }
    }
}
