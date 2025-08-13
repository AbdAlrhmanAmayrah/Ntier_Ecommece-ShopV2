using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace Ecommerce_Shop.PL.Areas.Identity.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Identity")]
    public class AccountController : ControllerBase
    {

        private readonly IAuthenticationService _authenticationService;
        public AccountController(IAuthenticationService authenticationService ) {

            _authenticationService = authenticationService;
        }

        [HttpPost("Register")]

        public async Task<ActionResult<UserResponse>>Register(RegisterRequest registerRequest)
        {
            var result=await _authenticationService.RegisterAsync(registerRequest);
            return Ok(result);
        }

        [HttpGet("ConfirmEmail")]
        public async Task<ActionResult<string>> ConfirmEmail([FromQuery]string token,string userId)
        {
            var result = await _authenticationService.ConfirmEmail(token, userId);
            return Ok(result);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserResponse>> Login(LoginRequest loginRequest)
        {
            var result =await _authenticationService.LoginAsync(loginRequest);
            return Ok(result);
        }

        [HttpPost("Forget-Password")]

        public async Task<ActionResult<string>> ForgetPassword([FromBody]ForgetPasswordRequest request)
        {
            var result =await _authenticationService.ForgetPassword(request);
            return Ok(result);

        }

        [HttpPatch("Reset-Password")]
        public async Task <ActionResult<bool>>ResetPassword([FromBody]ResetPasswordRequest resetPasswordRequest)
        {
            var result =await _authenticationService.ResetPassword(resetPasswordRequest);
            return Ok(result);
        }

    }
}
