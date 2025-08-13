using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.BLL.Services.Interfaces
{
    public interface IAuthenticationService
    {

        Task<UserResponse> RegisterAsync(RegisterRequest ReqisterRequest);
        Task<UserResponse>LoginAsync(LoginRequest LoginRequest);
        Task<string> ConfirmEmail(string token, string userId);
         Task<bool> ForgetPassword(ForgetPasswordRequest request);
        Task<bool> ResetPassword(ResetPasswordRequest request);

    }
}
