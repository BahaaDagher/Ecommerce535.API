
using Ecommerce535.API.JwtFeatures;
using Ecommerce535.API.Repositories;
using Ecommerce535.API.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce535.API.Areas.Identity.Controllers
{
    [Area(CD.IDENTITY_AREA)]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRepository<ApplicationUserOtp> _applicationUserOtpRepository;
        private readonly IEmailSender _emailSender;
        private readonly IJwtHandler _jwtHandler;
        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IRepository<ApplicationUserOtp> applicationUserOtpRepository, IEmailSender emailSender, IJwtHandler jwtHandler)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _applicationUserOtpRepository = applicationUserOtpRepository;
            _emailSender = emailSender;
            _jwtHandler = jwtHandler;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            ApplicationUser user = new ApplicationUser()
            {
                Name = registerRequest.Name,
                Address = registerRequest.Address,
                UserName = registerRequest.UserName,
                Email = registerRequest.Email
            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false , 
                    Message = "invalid data" , 
                    Errors = result.Errors.Select(e=>e.Description)
                });  
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            //var link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", id = user.Id, token }, Request.Scheme);
            //await _emailSender.SendEmailAsync(
            //    registerVM.Email,
            //    "Ecommerce535 Confirmation Mail ",
            //    $"<h1> please click <a href='{link}'> here</a> to confirm Your Mail</h1>"
            //    );
            await _userManager.AddToRoleAsync(user, CD.CUSTOMER_ROLE);

            return CreatedAtAction(nameof(Login) , new ApiResponse<object>()
            {
                IsSuccess = true  , 
                Message = "User Created Successfully" 
            });
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.UserNameOrEmail) ??
                        await _userManager.FindByNameAsync(loginRequest.UserNameOrEmail);

            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false , 
                    Message = "invalid userName or Email or Password" , 
                });
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, true);
            if (!result.Succeeded)
            {
                List<string> errors = new List<string>();  
                if (result.IsLockedOut)
                {
                    errors.Add("your are Locked Right Now please try again later"); 
                }
                else if (result.IsNotAllowed)
                {
                    errors.Add("confirm Your mail first");
                }
                else
                {
                    errors.Add("invalid userName or Email or Password ");
                }
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid data",
                    Errors = errors
                });
            }
            var token = await _jwtHandler.GenerateAccessTokenAsync(user); 
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true  , 
                Message = "Login Successfully",
                Data = token
            }); 
        }
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string id, string token)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            var result = await _userManager.ConfirmEmailAsync(user, token);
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
                Message = "Confirm Email Successfully"
            });
        }

      
        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest resendEmailConfirmationVM)
        {
            var user = await _userManager.FindByEmailAsync(resendEmailConfirmationVM.UserNameOrEmail) ??
                       await _userManager.FindByNameAsync(resendEmailConfirmationVM.UserNameOrEmail);

            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid user",
                });
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action("ConfirmEmail", "Account", new { area = "Identity", id = user.Id, token }, Request.Scheme);
            await _emailSender.SendEmailAsync(
                user.Email,
                "Ecommerce535 Confirmation Mail ",
                $"<h1> please click <a href='{link}'> here</a> to confirm Your Mail</h1>"
                );
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Resend Email Confiration Successfully"
            });
        }
       
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordVM)
        {
            var user = await _userManager.FindByNameAsync(forgetPasswordVM.UserNameOrEmail) ??
                await _userManager.FindByEmailAsync(forgetPasswordVM.UserNameOrEmail);
            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid user",
                });
            }

            string otp = new Random().Next(1000, 9999).ToString();
            var applicationUserOtp = new ApplicationUserOtp(user.Id, otp);

            await _applicationUserOtpRepository.AddAsync(applicationUserOtp);
            await _applicationUserOtpRepository.CommitAsync();

            await _emailSender.SendEmailAsync(
                user.Email,
                "Ecommerce535 Forget Password ",
                $" use this OTP {otp} to Reset your password"
                );
            return RedirectToAction(nameof(VerifyOTP), new { userId = user.Id });
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "otp send Successfully" ,
                Data = new { userId = user.Id }
            });

        }
       
        [HttpPost("VerifyOTP")]
        public async Task<IActionResult> VerifyOTP(VerifyOTPRequest verifyOTPVM)
        {
            var user = await _userManager.FindByIdAsync(verifyOTPVM.UserId);
            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid user",
                });
            }
            var applicationUserOtps = await _applicationUserOtpRepository.GetAllAsync(a =>
                a.ApplicationUserId == user.Id &&
                a.IsValid &&
                a.ValidTo >= DateTime.UtcNow
                );
            var applicationUserOtp = applicationUserOtps.OrderBy(o => o.CreatedAt).LastOrDefault();
            if (applicationUserOtp == null || applicationUserOtp.OTP != verifyOTPVM.OTP)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid / Expired OTP",
                });
            }
            applicationUserOtp.IsValid = false;
            await _applicationUserOtpRepository.CommitAsync();
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Confirm OTP Successfully" ,
                Data =  new { userId = user.Id, token }
            });
        }
       
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest resetPasswordVM)
        {
            var user = await _userManager.FindByIdAsync(resetPasswordVM.UserId);
            if (user == null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "invalid user",
                });
            }

            var result = await _userManager.ResetPasswordAsync(user, resetPasswordVM.Token, resetPasswordVM.NewPassword);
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
                Message = "Reset Password done Successfully"
            });
        }
    }
}
