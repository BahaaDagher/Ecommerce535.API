using Ecommerce535.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace Ecommerce535.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<Models.Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;

        public CartController(UserManager<ApplicationUser> userManager, IRepository<Cart> cartRepository, IRepository<Models.Product> productRepository, IRepository<Order> orderRepository)
        {
            _userManager = userManager;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();
            var carts = await _cartRepository.GetAllAsync(c => c.ApplicationUserId == user.Id, includes: [c => c.Product]);
            return Ok(new ApiResponse<IEnumerable<Cart>>()
            {
                IsSuccess = true,
                Message = "carts returned Successfully",
                Data = carts
            });
        }
        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart(int productId, int count)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            var excitCart = await _cartRepository.GetOneAsync(c =>
            c.ProductId == productId &&
            c.ApplicationUserId == user.Id);

            if (excitCart != null)
            {
                excitCart.Count += count;
                await _cartRepository.CommitAsync();
                return Ok(new ApiResponse<object>()
                {
                    IsSuccess = true,
                    Message = "count added Successfully",
                });
            }

            var cart = new Cart()
            {
                ApplicationUserId = user.Id,
                ProductId = productId,
                Count = count
            };
            await _cartRepository.AddAsync(cart);
            await _cartRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "cart created Successfully"
            });
        }
        [HttpPut("{productId}/IncrementProduct")]
        public async Task<IActionResult> IncrementProduct(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            var cart = await _cartRepository.GetOneAsync(c =>
            c.ProductId == productId &&
            c.ApplicationUserId == user.Id);

            if (cart == null) return NotFound();

            var product = await _productRepository.GetOneAsync(p => p.Id == productId);
            if (product is null) return NotFound();
            if (cart.Count == product.Quantity)
            {
                // notification can't add more than the Quantity of the Product 
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid operation",
                });
            }
            cart.Count++;
            await _cartRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "opertaion done Successfully",
            });
        }
        [HttpPut("{productId}/DecrementProduct")]
        public async Task<IActionResult> DecrementProduct(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            var cart = await _cartRepository.GetOneAsync(c =>
            c.ProductId == productId &&
            c.ApplicationUserId == user.Id);

            if (cart == null) return NotFound();

            var product = await _productRepository.GetOneAsync(p => p.Id == productId);
            if (product is null) return NotFound();
            if (cart.Count == 1)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid operation",
                });

            }
            cart.Count--;
            await _cartRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "opertaion done Successfully",
            });
        }
        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            var cart = await _cartRepository.GetOneAsync(c =>
            c.ProductId == productId &&
            c.ApplicationUserId == user.Id);

            if (cart == null) return NotFound();

            _cartRepository.Remove(cart);
            await _cartRepository.CommitAsync();
            return NoContent(); 
        }
        [HttpPost("Pay")]
        public async Task<IActionResult> Pay()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();
            var carts = await _cartRepository.GetAllAsync(c => c.ApplicationUserId == user.Id, includes: [c => c.Product]);
            var order = new Order()
            {
                ApplicationUserId = user.Id,
                TotalPrice = carts.Sum(c=>c.Count * c.Product.Price)
            }; 
            await _orderRepository.AddAsync(order);
            await _orderRepository.CommitAsync();
            var options = new SessionCreateOptions
            {
                AllowedPaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/Customer/Checkout/Success?orderId={order.Id}",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/Customer/Checkout/Cancel?orderId={order.Id}",
            };
          
            foreach (var item in carts)
            {
                options.LineItems.Add(new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "egp",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Name,
                            Description = item.Product.Description
                        },
                        UnitAmount = (long)(item.Product.Price * 100),
                    },
                    Quantity = item.Count,
                });
            }
            var service = new SessionService();
            var session = service.Create(options);
            order.SessionId = session.Id;
            await _orderRepository.CommitAsync();
            return Ok(new ApiResponse<string>()
            {
                IsSuccess = true,
                Message = "URL  generated Successfully",
                Data = session.Url
            });
        }
    }
}
