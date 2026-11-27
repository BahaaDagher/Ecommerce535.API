using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce535.API.Areas.Admin.Controllers
{
    [Area(CD.ADMIN_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{CD.SUPER_ADMIN_ROLE} ,  {CD.ADMIN_ROLE}")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userManager.Users.AsEnumerable();
            return Ok(new ApiResponse<IEnumerable<ApplicationUser>>()
            {
                IsSuccess = true,
                Message = "categories returned Successfully",
                Data = users
            });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null) return NotFound();
            if (user.LockoutEnd == null || DateTime.UtcNow > user.LockoutEnd)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTime.UtcNow.AddYears(1));
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }

            return Ok(new ApiResponse<IEnumerable<Category>>()
            {
                IsSuccess = true,
                Message = "operation returned Successfully",
            });
        }
    }
}
