using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;
        }

        /// <summary>Yeni işletme kaydı. Varsayılan çalışma saatleri (Pzt–Cmt 09:00–18:00) oluşturulur.</summary>
        [HttpPost("register/business")]
        public async Task<ServiceResponse<AuthResponse>> RegisterBusiness(RegisterBusinessRequest request)
        {
            var user = await _authService.RegisterBusinessAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "İşletme kaydı oluşturuldu.");
        }

        /// <summary>Yeni müşteri kaydı.</summary>
        [HttpPost("register/customer")]
        public async Task<ServiceResponse<AuthResponse>> RegisterCustomer(RegisterCustomerRequest request)
        {
            var user = await _authService.RegisterCustomerAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Kayıt oluşturuldu.");
        }

        /// <summary>Giriş. Role: "Business" veya "Customer".</summary>
        [HttpPost("login")]
        public async Task<ServiceResponse<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _authService.LoginAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<ServiceResponse<bool>> ChangePassword(ChangePasswordRequest request)
        {
            await _authService.ChangePasswordAsync(User.GetRole(), User.GetUserId(), request);
            return ServiceResponse<bool>.Ok(true, "Şifre güncellendi.");
        }
    }
}
