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
        private readonly IEmployeeAccessService _employeeAccess;

        public AuthController(IAuthService authService, ITokenService tokenService, IEmployeeAccessService employeeAccess)
        {
            _employeeAccess = employeeAccess;
            _authService = authService;
            _tokenService = tokenService;
        }

        /// <summary>
        /// Kullanıcı hesabı ile işletmesini birlikte oluşturur; işletme modunda token döner. E-posta kayıtlıysa 409:
        /// kullanıcı giriş yapıp POST /api/auth/business ile işletme açar. Varsayılan çalışma saatleri (Pzt–Cmt 09:00–18:00) oluşturulur.
        /// </summary>
        [HttpPost("register/business")]
        public async Task<ServiceResponse<AuthResponse>> RegisterBusiness(RegisterBusinessRequest request)
        {
            var user = await _authService.RegisterBusinessAsync(request);
            await _employeeAccess.NotifyPendingInvitesAsync(user.AccountId);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "İşletme kaydı oluşturuldu.");
        }

        /// <summary>Yeni kullanıcı kaydı. Bu e-postaya daha önce gelmiş ekip davetleri bildirim olarak iletilir.</summary>
        [HttpPost("register/customer")]
        public async Task<ServiceResponse<AuthResponse>> RegisterCustomer(RegisterCustomerRequest request)
        {
            var user = await _authService.RegisterCustomerAsync(request);
            await _employeeAccess.NotifyPendingInvitesAsync(user.AccountId);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Kayıt oluşturuldu.");
        }

        /// <summary>
        /// Tek giriş: yalnızca e-posta ve şifre. Açılan mod: işletmesi varsa işletme, yoksa çalıştığı işletme, yoksa müşteri.
        /// Yanıttaki user.modes hesabın geçebileceği tüm modları listeler.
        /// </summary>
        [HttpPost("login")]
        public async Task<ServiceResponse<AuthResponse>> Login(LoginRequest request)
        {
            var user = await _authService.LoginAsync(request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>Hesabın modlarından birine (müşteri, işletmesi, çalıştığı bir işletme) geçer ve o mod için token döner.</summary>
        [Authorize]
        [HttpPost("switch-mode")]
        public async Task<ServiceResponse<AuthResponse>> SwitchMode(SwitchModeRequest request)
        {
            var user = await _authService.SwitchModeAsync(User.GetAccountId(), request.Role, request.Id);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>Oturumu, hesabın güncel modlarıyla yeniler (ör. ekipten çıkarıldıktan ya da işletme açtıktan sonra).</summary>
        [Authorize]
        [HttpGet("me")]
        public async Task<ServiceResponse<AuthResponse>> Me()
        {
            var user = await _authService.GetUserAsync(User.GetAccountId(), User.GetRole(), User.GetUserId());
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user));
        }

        /// <summary>İşletmesi olmayan kullanıcının hesabına işletme açar; işletme modunda token döner.</summary>
        [Authorize]
        [HttpPost("business")]
        public async Task<ServiceResponse<AuthResponse>> OpenBusiness(OpenBusinessRequest request)
        {
            var user = await _authService.OpenBusinessAsync(User.GetAccountId(), request);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "İşletmeniz açıldı.");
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
            await _employeeAccess.NotifyPendingInvitesAsync(user.AccountId);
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
            await _authService.ChangePasswordAsync(User.GetAccountId(), request);
            return ServiceResponse<bool>.Ok(true, "Şifre güncellendi.");
        }
    }
}
