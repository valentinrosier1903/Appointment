using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Giriş yapmış müşterinin profili.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Customer)]
    [Route("api/customers/me")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ServiceResponse<CustomerDto>> Get() =>
            ServiceResponse<CustomerDto>.Ok(await _customerService.GetCustomerByIdAsync(User.GetUserId()));

        [HttpPut]
        public async Task<ServiceResponse<CustomerDto>> Update(UpdateCustomerRequest request) =>
            ServiceResponse<CustomerDto>.Ok(await _customerService.UpdateCustomerAsync(User.GetUserId(), request), "Profil güncellendi.");

        /// <summary>İşletme duyurularını açar ya da kapatır. Randevu bildirimleri her zaman gelir.</summary>
        [HttpPut("announcements")]
        public async Task<ServiceResponse<CustomerDto>> SetAnnouncements(AnnouncementPreferenceRequest request) =>
            ServiceResponse<CustomerDto>.Ok(await _customerService.SetAnnouncementsEnabledAsync(User.GetUserId(), request.Enabled));
    }
}
