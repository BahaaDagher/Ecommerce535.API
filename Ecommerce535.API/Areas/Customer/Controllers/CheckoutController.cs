using Ecommerce535.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe.Checkout;

namespace Ecommerce535.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<Models.Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;

        public CheckoutController(UserManager<ApplicationUser> userManager, IEmailSender emailSender, IRepository<Cart> cartRepository, IRepository<Product> productRepository, IRepository<Order> orderRepository, IRepository<OrderItem> orderItemRepository)
        {
            _userManager = userManager;
            _emailSender = emailSender;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
        }

        [HttpPost("Success")]
        public async Task<IActionResult> Success(int orderId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound(); 
            // send email
            //await _emailSender.SendEmailAsync(
            //user.Email,
            //"Order Confiramtion",
            //$"order is placed Successfully"
            //);
            var order = await _orderRepository.GetOneAsync(o=>o.Id == orderId);
            if (order == null) return NotFound();

            // change order status
            order.OrderStatus = OrderStatus.InProgress;
            await _orderRepository.CommitAsync();

            var carts = await _cartRepository.GetAllAsync(c=>c.ApplicationUserId == user.Id , includes: [c=>c.Product]);

            // add in orderItems 
            foreach(var item in carts)
            {
                var orderItem = new OrderItem()
                {
                    OrderId = order.Id  , 
                    ProductId = item.ProductId , 
                    Count = item.Count , 
                    Price = item.Product.Price
                };
                await _orderItemRepository.AddAsync(orderItem);
            // decrease product quantity 
                var product = await _productRepository.GetOneAsync(p => p.Id == item.ProductId);
                product.Quantity -= item.Count; 
            }
            await _orderItemRepository.CommitAsync(); 
            // delete from cart 
            foreach(var item in carts)
            {
                _cartRepository.Remove(item); 
            }
            await _cartRepository.CommitAsync();
            // add transaction id 
            var service = new SessionService();
            var session = service.Get(order.SessionId);

            order.TransactionId = session.PaymentIntentId;
            await _orderRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "order created Successfully",
            });
        }
        [HttpPost("Cancel")]
        public async Task<IActionResult> Cancel(int orderId)
        {
            var order = await _orderRepository.GetOneAsync(o => o.Id == orderId);
            if (order == null) return NotFound();

            // change order status
            order.OrderStatus = OrderStatus.Canceled;
            await _orderRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "order canceld Successfully",
            });
        }
    }
}
