using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce535.API.Areas.Identity.Controllers
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            // manual mapping 
            //var applicationUserVm = new ApplicationUserVM();
            //applicationUserVm.Name = user.Name; 
            //applicationUserVm.Address = user.Address; 
            //applicationUserVm.PhoneNumber = user.PhoneNumber; 
            //applicationUserVm.Email = user.Email; 

            var applicationUserVm = user.Adapt<ApplicationUserResponse>();


            return Ok(new ApiResponse<ApplicationUserResponse>()
            {
                IsSuccess = true,
                Message = "data returned Successfully" , 
                Data = applicationUserVm
            });
        }
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ApplicationUserRequest applicationUserRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound(new ApiResponse<object>()
            {
                IsSuccess = false,
                Message = "invalid user",
            });

            user.Name = applicationUserRequest.Name;
            user.PhoneNumber = applicationUserRequest.PhoneNumber;
            user.Address = applicationUserRequest.Address;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            else
            {
                return Ok(new ApiResponse<object>()
                {
                    IsSuccess = true,
                    Message = "user data updated  Successfully"
                });
            }
        }
        [HttpPut("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ChangePasswordRequest changePasswordRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, changePasswordRequest.CurrentPassword, changePasswordRequest.NewPassword);


            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "password changed Successfully"
            });
        }
    }
}
