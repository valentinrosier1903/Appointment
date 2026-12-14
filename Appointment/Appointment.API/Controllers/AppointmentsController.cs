using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Müşterinin randevu işlemleri.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Customer)]
    [Route("api/appointments")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        /// <summary>Müşterinin tüm randevuları (yeniden eskiye).</summary>
        [HttpGet]
        public async Task<ServiceResponse<List<AppointmentDto>>> GetMine() =>
            ServiceResponse<List<AppointmentDto>>.Ok(await _appointmentService.GetCustomerAppointmentsAsync(User.GetUserId()));

        /// <summary>Randevu oluşturur. Saat önce /api/businesses/{id}/available-slots ile alınmalıdır.</summary>
        [HttpPost]
        public async Task<ServiceResponse<AppointmentDto>> Create(CreateAppointmentRequest request) =>
            ServiceResponse<AppointmentDto>.Ok(await _appointmentService.CreateAppointmentAsync(User.GetUserId(), request), "Randevunuz alındı, işletme onayı bekleniyor.");

        [HttpPost("{id:int}/cancel")]
        public async Task<ServiceResponse<AppointmentDto>> Cancel(int id) =>
            ServiceResponse<AppointmentDto>.Ok(await _appointmentService.CancelByCustomerAsync(User.GetUserId(), id), "Randevunuz iptal edildi.");
    }
}
