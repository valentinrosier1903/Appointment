using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Giriş yapmış çalışanın ekranları. Neyi görebileceğini işletmenin verdiği yetkiler belirler.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Employee)]
    [Route("api/employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeAccessService _access;
        private readonly IAppointmentService _appointmentService;
        private readonly IFinanceService _financeService;
        private readonly IBusinessCustomerService _customerService;

        public EmployeeController(
            IEmployeeAccessService access,
            IAppointmentService appointmentService,
            IFinanceService financeService,
            IBusinessCustomerService customerService)
        {
            _access = access;
            _appointmentService = appointmentService;
            _financeService = financeService;
            _customerService = customerService;
        }

        private int EmployeeId => User.GetUserId();

        /// <summary>Çalışanın bilgileri, işletmesi ve yetkileri.</summary>
        [HttpGet]
        public async Task<ServiceResponse<EmployeeProfileDto>> Get() =>
            ServiceResponse<EmployeeProfileDto>.Ok(await _access.GetProfileAsync(EmployeeId));

        /// <summary>Çalışan işletmeden ayrılır: ekip listesinden çıkar, işletmeye bildirilir. Oturum başka bir moda geçmelidir (GET /api/auth/me).</summary>
        [HttpDelete]
        public async Task<ServiceResponse<bool>> Leave()
        {
            await _access.LeaveAsync(EmployeeId);
            return ServiceResponse<bool>.Ok(true, "İşletmeden ayrıldınız.");
        }

        /// <summary>Kendi randevuları; "tüm randevuları görebilir" yetkisi varsa işletmenin hepsi.</summary>
        [HttpGet("appointments")]
        public async Task<ServiceResponse<List<AppointmentDto>>> GetAppointments([FromQuery] AppointmentQuery query)
        {
            var (businessId, only) = await _access.GetScopeAsync(EmployeeId);
            if (only != null) query.EmployeeId = only;
            return ServiceResponse<List<AppointmentDto>>.Ok(await _appointmentService.GetBusinessAppointmentsAsync(businessId, query));
        }

        [HttpPost("appointments/{appointmentId:int}/approve")]
        public Task<ServiceResponse<AppointmentDto>> Approve(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Approved, "Randevu onaylandı.");

        [HttpPost("appointments/{appointmentId:int}/cancel")]
        public Task<ServiceResponse<AppointmentDto>> Cancel(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Cancelled, "Randevu iptal edildi.");

        [HttpPost("appointments/{appointmentId:int}/complete")]
        public Task<ServiceResponse<AppointmentDto>> Complete(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Completed, "Randevu tamamlandı.");

        private async Task<ServiceResponse<AppointmentDto>> ChangeStatus(int appointmentId, AppointmentStatus status, string message)
        {
            var businessId = await _access.RequireOwnAppointmentAsync(EmployeeId, appointmentId);
            return ServiceResponse<AppointmentDto>.Ok(
                await _appointmentService.ChangeStatusByBusinessAsync(businessId, appointmentId, status, byEmployee: true), message);
        }

        [HttpGet("finance/summary")]
        public async Task<ServiceResponse<FinanceSummaryDto>> FinanceSummary([FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null) =>
            ServiceResponse<FinanceSummaryDto>.Ok(await _financeService.GetSummaryAsync(await _access.RequireAsync(EmployeeId, p => p.GainSee), from, to));

        [HttpGet("finance/expenses")]
        public async Task<ServiceResponse<List<ExpenseDto>>> Expenses([FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null) =>
            ServiceResponse<List<ExpenseDto>>.Ok(await _financeService.GetExpensesAsync(await _access.RequireAsync(EmployeeId, p => p.GainSee), from, to));

        /// <summary>Müşteri ekler. Yetki yalnızca eklemeyi kapsar; işletmenin müşteri listesi çalışana açılmaz.</summary>
        [HttpPost("customers")]
        public async Task<ServiceResponse<BusinessCustomerDto>> AddCustomer(SaveBusinessCustomerRequest request) =>
            ServiceResponse<BusinessCustomerDto>.Ok(await _customerService.AddAsync(await _access.RequireAsync(EmployeeId, p => p.AddedCustomer), request), "Müşteri eklendi.");
    }
}
