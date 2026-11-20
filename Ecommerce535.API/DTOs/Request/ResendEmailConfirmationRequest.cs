namespace Ecommerce535.API.DTOs.Request
{
    public class ResendEmailConfirmationRequest
    {
        public int Id { get; set; }
        public string UserNameOrEmail { get; set; }
    }
}
