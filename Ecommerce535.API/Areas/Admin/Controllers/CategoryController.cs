using Ecommerce535.API.Repositories;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;

namespace Ecommerce535.API.Areas.Admin.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE} , {CD.EMPLOYEE_ROLE}")]
    public class CategoryController : ControllerBase
    {
        private readonly IRepository<Category> _categoryRepository;//= new Repository<Category>();

        public CategoryController(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var categories = _context.Categories.AsQueryable();
            var categories = await _categoryRepository.GetAllAsync();
            // filter 
            return Ok(new ApiResponse<IEnumerable<Category>>()
            {
                IsSuccess = true  , 
                Message = "categories returned Successfully" , 
                Data = categories
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id )
        {
            var category = await _categoryRepository.GetOneAsync(c=>c.Id == id);
            if(category is null) return NotFound(new ApiResponse<object>()
            {
                IsSuccess  = false  , 
                Message = "invalid id" ,
            });
            // filter 
            return Ok(new ApiResponse<Category>()
            {
                IsSuccess = true,
                Message = "categories returned Successfully",
                Data = category
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateUpdateCategory createUpdateCategory)
        {
            //var category = new Category();
            //category.Name = createUpdateCategory.Name; 
            //category.Description= createUpdateCategory.Description; 
            //category.Status = createUpdateCategory.Status; 

            var category = createUpdateCategory.Adapt<Category>();
            

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.CommitAsync();
            return CreatedAtAction( nameof(GetAll), new ApiResponse<object>()
            {
                IsSuccess = true , 
                Message = "category inserted Successfully"
            } );
        }
        [HttpPut("{id}")]
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE}")]
        public async Task<IActionResult> Update(int id ,CreateUpdateCategory createUpdateCategory)
        {
            var category = await _categoryRepository.GetOneAsync(c=>c.Id == id);
            if (category is null) return NotFound(new ApiResponse<object>()
            {
                IsSuccess = false,
                Message = "invalid id",
            });
            category = createUpdateCategory.Adapt(category); 
            _categoryRepository.Update(category);
            await _categoryRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "category Updated Successfully"
            });
        }
        [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} , {CD.ADMIN_ROLE}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid id",
                });
            }
            _categoryRepository.Remove(category);
            await _categoryRepository.CommitAsync();
            return NoContent();
        }
    }
}
