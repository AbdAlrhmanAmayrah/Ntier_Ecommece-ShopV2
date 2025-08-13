using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;

using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Ecommerce_Shop.BLL.Services.Classes
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;

        public AuthenticationService(UserManager<ApplicationUser> userManager,IConfiguration configuration, IEmailSender emailSender  )
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailSender = emailSender;
        }
        public async Task<UserResponse> LoginAsync(DAL.DTO.Requests.LoginRequest LoginRequest)
        {
            var user = await _userManager.FindByEmailAsync(LoginRequest.Email);
            if (user == null) {

                throw new Exception("invalid email or password");
            }


            if(!await _userManager.IsEmailConfirmedAsync(user)){
                throw new Exception(" email not confirmed...please confirm your email");
            }

        var IsPassValid=    await _userManager.CheckPasswordAsync(user, LoginRequest.Password);
            if (!IsPassValid) {

                throw new Exception("invalid email or password");
            }

            return new UserResponse()
            {
                Token = await CreateTokenAsync(user)
                
            };
        }


        public async Task <string> ConfirmEmail(string token,string userId)
        {
            var user= await _userManager.FindByIdAsync(userId);
            if (user == null)
            {

                throw new Exception("User not Exist");
            }
            var result =await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded) {


                return "Email Confirmed Successfully";
            }

            return "Email Confirmation Failed";

        }


        public async Task<bool> ForgetPassword(ForgetPasswordRequest request)

        {

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null) {

                throw new Exception("User not Exist");

            }

            var random=new Random();
            var code = random.Next(1000, 9999).ToString();

            user.CodeResetPassword=code;
            user.PasswordResetCodeExpired=DateTime.UtcNow.AddMinutes(15);

            await _userManager.UpdateAsync(user);

            await _emailSender.SendEmailAsync(request.Email, "Reset Password", $"<p> your Reset Password Code is {code}</p>");

            return true;

        }

        public async Task<bool> ResetPassword(ResetPasswordRequest request)
        {

            var user =await  _userManager.FindByEmailAsync(request.Email);
            if (user==null)
            {
                throw new Exception("User Not Found");

            }

            if(user.CodeResetPassword != request.Code)
            {

                return false;
            }

            if (user.PasswordResetCodeExpired < DateTime.UtcNow)
            {
                return false;
            }

            var token =await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);


            if (result.Succeeded) {

                await _emailSender.SendEmailAsync(user.Email, "Change your Password", "<h1>Your Password is Changed</h1>");
            }
            return true;

        }

        public async Task<UserResponse> RegisterAsync(RegisterRequest ReqisterRequest)
        {
            var user = new ApplicationUser()
            {
                FullName= ReqisterRequest.FullName,
                Email= ReqisterRequest.Email, 
                UserName= ReqisterRequest.UserName, 
                PhoneNumber= ReqisterRequest.PhoneNumber,   
            };

           var result= await _userManager.CreateAsync(user, ReqisterRequest.Password);

            if (result.Succeeded)
            {


                var token=  await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var escapeToken=Uri.EscapeDataString(token);
                var emailUrl = $"https://localhost:7245/api/Identity/Account/ConfirmEmail?token={escapeToken}&userId={user.Id}";

                await _emailSender.SendEmailAsync(user.Email,"Welcome to Our Shop",$"<h1>Hello Ya {user.UserName}</h1>"+$"<a href='{emailUrl}'>Confirm</a>");

                return new UserResponse()
                {
                    Token = await CreateTokenAsync(user)
                };
            }
            else
            {
                throw new Exception($"{result.Errors}");
            }

        }
        
        private async Task<String>CreateTokenAsync(ApplicationUser user)
        {
            var Claims =new List<Claim>()
            {
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.NameIdentifier,user.Id),
            };

            var Roles=await _userManager.GetRolesAsync(user);

            foreach (var role in Roles) {

                Claims.Add (new Claim (ClaimTypes.Role, role));
            
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("jwtOptions")["SecretKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(

                claims: Claims,
                expires: DateTime.Now.AddDays(15),
                signingCredentials: credentials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
