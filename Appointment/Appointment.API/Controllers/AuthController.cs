using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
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
        private readonly IEmployeeAccessService _employeeAccess;

        public AuthController(IAuthService authService, ITokenService tokenService, IEmployeeAccessService employeeAccess)
        {
            _employeeAccess = employeeAccess;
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

        /// <summary>Çalışan, işletmesinden aldığı davet koduyla e-posta ve şifresini belirler; oturum token'ı döner.</summary>
        [HttpPost("employee/activate")]
        public async Task<ServiceResponse<AuthResponse>> ActivateEmployee(ActivateEmployeeRequest request)
        {
            var user = await _employeeAccess.ActivateAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Hesabınız hazır.");
        }

        /// <summary>Giriş. Role: "Business", "Customer" veya "Employee".</summary>
        [HttpPost("login")]
        public async Task<ServiceResponse<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _authService.LoginAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>
        /// Rol değiştirir ve yeni rol için token döner. İşletme → müşteri moduna (ilk seferde müşteri profili
        /// oluşturulur), bağlı müşteri profili → işletmesine geçer.
        /// </summary>
        [Authorize]
        [HttpPost("switch-role")]
        public async Task<ServiceResponse<AuthResponse>> SwitchRole()
        {
            var user = await _authService.SwitchRoleAsync(User.GetRole(), User.GetUserId());
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>
        /// İşletmeyi, aynı e-postayla ayrı açılmış müşteri hesabına bağlar ve müşteri token'ı döner.
        /// switch-role 409 döndüğünde kullanılır; müşteri hesabının şifresi gerekir.
        /// </summary>
        [Authorize(Roles = UserRoles.Business)]
        [HttpPost("link-customer")]
        public async Task<ServiceResponse<AuthResponse>> LinkCustomer(LinkCustomerRequest request)
        {
            var user = await _authService.LinkCustomerAsync(User.GetUserId(), request.Password);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Hesaplarınız bağlandı.");
        }

        /// <summary>Hangi sosyal giriş sağlayıcılarının etkin olduğunu döner.</summary>
        [HttpGet("external/providers")]
        public ServiceResponse<List<ExternalProviderDto>> ExternalProviders() =>
            ServiceResponse<List<ExternalProviderDto>>.Ok(_authService.GetExternalProviders());

        /// <summary>Google (id_token) / Facebook (access_token) ile giriş. Sağlayıcı yapılandırılmamışsa 501 döner.</summary>
        [HttpPost("external")]
        public async Task<ServiceResponse<AuthResponse>> ExternalLogin(ExternalLoginRequest request)
        {
            var user = await _authService.ExternalLoginAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>
        /// Şifre sıfırlama kodu ister. Hesap varsa e-postasına 6 haneli kod gönderilir;
        /// hesabın var olup olmadığı belli olmasın diye yanıt her durumda aynıdır.
        /// </summary>
        [HttpPost("forgot-password")]
        public async Task<ServiceResponse<bool>> ForgotPassword(ForgotPasswordRequest request)
        {
            await _authService.RequestPasswordResetAsync(request);
            return ServiceResponse<bool>.Ok(true, "Bu e-postayla kayıtlı bir hesap varsa doğrulama kodu gönderildi.");
        }

        /// <summary>E-postadaki kodla yeni şifre belirler ve oturum token'ı döner.</summary>
        [HttpPost("reset-password")]
        public async Task<ServiceResponse<AuthResponse>> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _authService.ResetPasswordAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Şifreniz güncellendi.");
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
