using Ecommerce535.API.Repositories;
using Ecommerce535.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce535.API.Areas.Customer.Controllers
{
    [Area(CD.CUSTOMER_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;//= new ApplicationDbContext();
        private readonly IRepository<Product> _productRepository;

        public HomeController(ApplicationDbContext context, IRepository<Product> productRepository)
        {
            _context = context;
            _productRepository = productRepository;
        }
        [HttpGet]
        public IActionResult GetAll([FromQuery]FilterProductRequest filter)
        {
            var products = _context.Products.AsQueryable();
            products = products.Include(p => p.Category);
            // filter 
            if (filter.ProductName != null)
            {
                products = products.Where(p => p.Name.Contains(filter.ProductName));
            }
            if (filter.MinPrice > 0)
            {
                products = products.Where(p => p.Price >= filter.MinPrice);
            }
            if (filter.MaxPrice > 0)
            {
                products = products.Where(p => p.Price <= filter.MaxPrice);
            }
            if (filter.CategoryId > 0)
            {
                products = products.Where(p => p.CategoryId == filter.CategoryId);
            }
            if (filter.BrandId > 0)
            {
                products = products.Where(p => p.BrandId == filter.BrandId);
            }
            if (filter.IsHot)
            {
                products = products.Where(p => p.Discount > 40);
            }
            var totalPages = (int)Math.Ceiling(products.Count() / 8.0);
            var currentPage = filter.page;
            products = products.Skip((filter.page - 1) * 8).Take(8);

            return Ok(new ApiResponse<ProductResponse>()
            {
                IsSuccess = true,
                Message = "products returned Successfully",
                Data = new ProductResponse()
                {
                    Products = products,
                    CurrentPage = currentPage,
                    TotalPages = totalPages
                }
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _productRepository.GetOneAsync(p => p.Id == id, includes: [p => p.Category]);
            if (product is null) return NotFound();

            var relatedProducts = await _productRepository.GetAllAsync(p =>
            p.CategoryId == product.CategoryId && p.Id != product.Id);

            relatedProducts = relatedProducts.Skip(0).Take(4);

            
            return Ok(new ApiResponse<ProductWithRelatedResponse>()
            {
                IsSuccess = true,
                Message = "categories returned Successfully",
                Data = new ProductWithRelatedResponse()
                {
                    Product = product,
                    RelatedProducts = relatedProducts
                }
            });
        }
    }
}
