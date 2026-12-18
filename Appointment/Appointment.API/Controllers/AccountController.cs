using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Kullanıcı hesabına gelen ekip davetleri. Hangi modda olursa olsun kullanılabilir.</summary>
    [ApiController]
    [Authorize]
    [Route("api/account")]
    public class AccountController : ControllerBase
    {
        private readonly IEmployeeAccessService _access;
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AccountController(IEmployeeAccessService access, IAuthService authService, ITokenService tokenService)
        {
            _access = access;
            _authService = authService;
            _tokenService = tokenService;
        }

        /// <summary>Yanıt bekleyen, süresi dolmamış davetler.</summary>
        [HttpGet("invites")]
        public async Task<ServiceResponse<List<EmployeeInvitationDto>>> GetInvites() =>
            ServiceResponse<List<EmployeeInvitationDto>>.Ok(await _access.GetInvitesAsync(User.GetAccountId()));

        /// <summary>Daveti kabul eder: kullanıcı işletmenin çalışanı olur, çalışan modunda token döner. İşletmeye bildirilir.</summary>
        [HttpPost("invites/{id:int}/accept")]
        public async Task<ServiceResponse<AuthResponse>> Accept(int id)
        {
            var accountId = User.GetAccountId();
            var employeeId = await _access.AcceptInviteAsync(accountId, id);
            var user = await _authService.GetUserAsync(accountId, UserRoles.Employee, employeeId);
            return ServiceResponse<AuthResponse>.Ok(_tokenService.CreateToken(user), "Ekibe katıldınız.");
        }

        /// <summary>Daveti reddeder. İşletmeye bildirilir.</summary>
        [HttpPost("invites/{id:int}/decline")]
        public async Task<ServiceResponse<bool>> Decline(int id)
        {
            await _access.DeclineInviteAsync(User.GetAccountId(), id);
            return ServiceResponse<bool>.Ok(true, "Davet reddedildi.");
        }
    }
}
