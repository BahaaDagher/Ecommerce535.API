using Ecommerce535.API.Repositories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce535.API.Areas.Admin.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE} , {CD.EMPLOYEE_ROLE}")]
    public class ProductController : ControllerBase
    {
        //private readonly ApplicationDbContext _context = new ApplicationDbContext();
        private readonly IRepository<Product> _productReopository; //= new Repository<Product>();
        private readonly IRepository<Category> _categoryReopository;// = new Repository<Category>();
        private readonly IRepository<Brand> _BrandReopository;// = new Repository<Brand>();
        private readonly IProductSubImageRepository _ProductSubImageReopository;// = new ProductSubImageRepository();
        private readonly IProductColorRepository _ProductColorReopository;// = new ProductColorRepository();

        public ProductController(IRepository<Product> productReopository, IRepository<Category> categoryReopository, IRepository<Brand> brandReopository, IProductSubImageRepository productSubImageReopository, IProductColorRepository productColorReopository)
        {
            _productReopository = productReopository;
            _categoryReopository = categoryReopository;
            _BrandReopository = brandReopository;
            _ProductSubImageReopository = productSubImageReopository;
            _ProductColorReopository = productColorReopository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]FilterProductRequest filter)
        {
            var products = await _productReopository.GetAllAsync(includes: [p => p.Category, p => p.Brand]);
            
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
            if (filter.IsLowQuanity)
            {
                products = products.OrderBy(p => p.Quantity);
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
                    Products = products , 
                    CurrentPage = currentPage , 
                    TotalPages = totalPages
                }
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id )
        {
            var product = await _productReopository.GetOneAsync(p=>p.Id == id);
            if(product == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid id",
                });
            }
            return Ok(new ApiResponse<Product>()
            {
                IsSuccess = true,
                Message = "product returned Successfully",
                Data = product
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateUpdateProduct createUpdateProduct)
        {
            //var product = new Product(); 
            var product = createUpdateProduct.Adapt<Product>();
            if (createUpdateProduct.ImageFile != null && createUpdateProduct.ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + createUpdateProduct.ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", fileName);


                using (var stream = System.IO.File.Create(filePath))
                {
                    createUpdateProduct.ImageFile.CopyTo(stream);
                }
                product.MainImg = fileName;
            }
            //var SavedProduct = _context.Products.Add(product);
            var SavedProduct = await _productReopository.AddAsync(product);
            //_context.SaveChanges();
            await _productReopository.CommitAsync();

            if (createUpdateProduct.SubImages != null && createUpdateProduct.SubImages.Count > 0)
            {
                foreach (var image in createUpdateProduct.SubImages)
                {
                    if (image != null && image.Length > 0)
                    {
                        // Save in wwwroot
                        var fileName = Guid.NewGuid().ToString() + "-" + image.FileName;
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", fileName);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            image.CopyTo(stream);
                        }

                        // save in DB 
                        //_context.ProductSubImages.Add(new ProductSubImage()
                        await _ProductSubImageReopository.AddAsync(new ProductSubImage()
                        {
                            Img = fileName,
                            ProductId = SavedProduct.Entity.Id
                        });
                    }
                }
                await _ProductSubImageReopository.CommitAsync();
            }
            if (createUpdateProduct.Colors != null && createUpdateProduct.Colors.Count > 0)
            {
                foreach (var color in createUpdateProduct.Colors)
                {
                    // save in DB 
                    //_context.ProductColors.Add(new ProductColor()
                    await _ProductColorReopository.AddAsync(new ProductColor()
                    {
                        Color = color,
                        ProductId = SavedProduct.Entity.Id
                    });
                }
                //_context.SaveChanges();
                await _ProductColorReopository.CommitAsync();
            }
            return CreatedAtAction( nameof(GetAll) , new ApiResponse<object>()
            {
                IsSuccess = true  , 
                Message = "Product Created Successfully"
            } ); 
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update( int id , [FromForm] CreateUpdateProduct createUpdateProduct)
        {
            //var productInDb = _context.Products.AsNoTracking().FirstOrDefault(b => b.Id == product.Id);
            var product = await _productReopository.GetOneAsync(b => b.Id == id, isTracked: false);

            product = createUpdateProduct.Adapt(product); 

            if (createUpdateProduct.ImageFile != null && createUpdateProduct.ImageFile.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + createUpdateProduct.ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    createUpdateProduct.ImageFile.CopyTo(stream);
                }


                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", product.MainImg);

                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
                product.MainImg = fileName;
            }
            _productReopository.Update(product);
            await _productReopository.CommitAsync();

            if (createUpdateProduct.SubImages != null && createUpdateProduct.SubImages.Count > 0)
            {
                foreach (var image in createUpdateProduct.SubImages)
                {
                    //var oldSubImages = _context.ProductSubImages.Where(p=>p.ProductId == product.Id);
                    var oldSubImages = await _ProductSubImageReopository.GetAllAsync(p => p.ProductId == product.Id);
                    // remove from wwwroot
                    foreach (var item in oldSubImages)
                    {
                        var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", item.Img);

                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // remove from DB 
                    // ****/
                    //_context.ProductSubImages.RemoveRange(oldSubImages);
                    _ProductSubImageReopository.RemoveRange(oldSubImages);

                    if (image != null && image.Length > 0)
                    {
                        // Save in wwwroot
                        var fileName = Guid.NewGuid().ToString() + "-" + image.FileName;
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", fileName);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            image.CopyTo(stream);
                        }

                        // save in DB 
                        //_context.ProductSubImages.Add(new ProductSubImage()
                        await _ProductSubImageReopository.AddAsync(new ProductSubImage()
                        {
                            Img = fileName,
                            ProductId = product.Id
                        });
                    }
                }
                //_context.SaveChanges();
                await _ProductSubImageReopository.CommitAsync();
            }
            if (createUpdateProduct.Colors != null && createUpdateProduct.Colors.Count > 0)
            {
                //var oldColors = _context.ProductColors.Where(p => p.ProductId == product.Id);
                var oldColors = await _ProductColorReopository.GetAllAsync(p => p.ProductId == product.Id);

                // remove from DB 
                //_context.ProductColors.RemoveRange(oldColors);
                _ProductColorReopository.RemoveRange(oldColors);
                // ****/
                foreach (var color in createUpdateProduct.Colors)
                {
                    // save in DB 
                    //_context.ProductColors.Add(new ProductColor()
                    await _ProductColorReopository.AddAsync(new ProductColor()
                    {
                        Color = color,
                        ProductId = product.Id
                    });
                }
                //_context.SaveChanges();
                await _ProductColorReopository.CommitAsync();
            }
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "product updated Successfully",
            });
        }
        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productReopository.GetOneAsync(c => c.Id == id);
            if (product == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid id",
                });
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", product.MainImg);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }

            // remove subimages from wwwroot
            //var oldSubImages = _context.ProductSubImages.Where(p => p.ProductId == product.Id);
            var oldSubImages = await _ProductSubImageReopository.GetAllAsync(p => p.ProductId == product.Id);
            foreach (var item in oldSubImages)
            {
                var old = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\", item.Img);

                if (System.IO.File.Exists(old))
                {
                    System.IO.File.Delete(old);
                }
            }

            //_context.Products.Remove(product);
            //_context.SaveChanges();
            _productReopository.Remove(product);
            await _productReopository.CommitAsync();
            return NoContent();
        }
    }
}
