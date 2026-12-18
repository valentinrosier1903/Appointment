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
    /// <summary>Giriş yapmış işletmenin yönetim paneli.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Business)]
    [Route("api/my-business")]
    public class MyBusinessController : ControllerBase
    {
        private readonly IBusinessServices _businessService;
        private readonly IBusinessServicesService _servicesService;
        private readonly IBusinessWorkDateHourService _workHourService;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeAccessService _employeeAccess;
        private readonly IBusinessCustomerService _customerService;
        private readonly IAppointmentService _appointmentService;

        public MyBusinessController(
            IBusinessServices businessService,
            IBusinessServicesService servicesService,
            IBusinessWorkDateHourService workHourService,
            IEmployeeService employeeService,
            IEmployeeAccessService employeeAccess,
            IBusinessCustomerService customerService,
            IAppointmentService appointmentService)
        {
            _businessService = businessService;
            _servicesService = servicesService;
            _workHourService = workHourService;
            _employeeService = employeeService;
            _employeeAccess = employeeAccess;
            _customerService = customerService;
            _appointmentService = appointmentService;
        }

        private int BusinessId => User.GetUserId();

        #region Profil

        [HttpGet]
        public async Task<ServiceResponse<BusinessDetailDto>> Get() =>
            ServiceResponse<BusinessDetailDto>.Ok(await _businessService.GetBusinessByIdAsync(BusinessId));

        [HttpPut]
        public async Task<ServiceResponse<BusinessDetailDto>> Update(UpdateBusinessRequest request) =>
            ServiceResponse<BusinessDetailDto>.Ok(await _businessService.UpdateBusinessAsync(BusinessId, request), "İşletme bilgileri güncellendi.");

        [HttpPut("info")]
        public async Task<ServiceResponse<BusinessInfoDto>> UpdateInfo(BusinessInfoDto request) =>
            ServiceResponse<BusinessInfoDto>.Ok(await _businessService.UpdateBusinessInfoAsync(BusinessId, request), "Adres ve iletişim bilgileri güncellendi.");

        [HttpDelete]
        public async Task<ServiceResponse<bool>> Delete()
        {
            await _businessService.DeleteBusinessAsync(BusinessId);
            return ServiceResponse<bool>.Ok(true, "İşletme hesabı silindi.");
        }

        #endregion

        #region Hizmetler

        [HttpGet("services")]
        public async Task<ServiceResponse<List<BusinessServiceDto>>> GetServices() =>
            ServiceResponse<List<BusinessServiceDto>>.Ok(await _servicesService.GetByBusinessAsync(BusinessId));

        [HttpPost("services")]
        public async Task<ServiceResponse<BusinessServiceDto>> CreateService(SaveBusinessServiceRequest request) =>
            ServiceResponse<BusinessServiceDto>.Ok(await _servicesService.CreateAsync(BusinessId, request), "Hizmet eklendi.");

        [HttpPut("services/{serviceId:int}")]
        public async Task<ServiceResponse<BusinessServiceDto>> UpdateService(int serviceId, SaveBusinessServiceRequest request) =>
            ServiceResponse<BusinessServiceDto>.Ok(await _servicesService.UpdateAsync(BusinessId, serviceId, request), "Hizmet güncellendi.");

        [HttpDelete("services/{serviceId:int}")]
        public async Task<ServiceResponse<bool>> DeleteService(int serviceId)
        {
            await _servicesService.DeleteAsync(BusinessId, serviceId);
            return ServiceResponse<bool>.Ok(true, "Hizmet silindi.");
        }

        #endregion

        #region Çalışma saatleri

        [HttpGet("work-hours")]
        public async Task<ServiceResponse<List<WorkHourDto>>> GetWorkHours() =>
            ServiceResponse<List<WorkHourDto>>.Ok(await _workHourService.GetByBusinessAsync(BusinessId));

        /// <summary>Gönderilen günlerin çalışma saatlerini kaydeder (gönderilmeyen günler değişmez).</summary>
        [HttpPut("work-hours")]
        public async Task<ServiceResponse<List<WorkHourDto>>> SaveWorkHours(List<WorkHourDto> request) =>
            ServiceResponse<List<WorkHourDto>>.Ok(await _workHourService.SaveAsync(BusinessId, request), "Çalışma saatleri kaydedildi.");

        #endregion

        #region Çalışanlar

        [HttpGet("employees")]
        public async Task<ServiceResponse<List<EmployeeDto>>> GetEmployees() =>
            ServiceResponse<List<EmployeeDto>>.Ok(await _employeeService.GetByBusinessAsync(BusinessId));

        [HttpGet("employees/{employeeId:int}")]
        public async Task<ServiceResponse<EmployeeDto>> GetEmployee(int employeeId) =>
            ServiceResponse<EmployeeDto>.Ok(await _employeeService.GetEmployeeByIdAsync(BusinessId, employeeId));

        /// <summary>E-posta zorunludur: kayıt "davetli" açılır, kişi uygulamada onaylayınca ekibe girer. İşletme sahibinin kendi e-postası onay beklemez.</summary>
        [HttpPost("employees")]
        public async Task<ServiceResponse<EmployeeDto>> CreateEmployee(SaveEmployeeRequest request) =>
            ServiceResponse<EmployeeDto>.Ok(await _employeeService.CreateEmployeeAsync(BusinessId, request), "Davet gönderildi.");

        [HttpPut("employees/{employeeId:int}")]
        public async Task<ServiceResponse<EmployeeDto>> UpdateEmployee(int employeeId, SaveEmployeeRequest request) =>
            ServiceResponse<EmployeeDto>.Ok(await _employeeService.UpdateEmployeeAsync(BusinessId, employeeId, request), "Çalışan güncellendi.");

        [HttpDelete("employees/{employeeId:int}")]
        public async Task<ServiceResponse<bool>> DeleteEmployee(int employeeId)
        {
            await _employeeService.DeleteEmployeeAsync(BusinessId, employeeId);
            return ServiceResponse<bool>.Ok(true, "Çalışan silindi.");
        }

        /// <summary>
        /// Çalışanı e-postasıyla davet eder ya da daveti yeniden gönderir (7 gün geçerli). Kişi uygulamada onaylayınca kayıt hesabına bağlanır.
        /// E-postanın kayıtlı olup olmadığı yanıttan anlaşılmaz.
        /// </summary>
        [HttpPost("employees/{employeeId:int}/invite")]
        public async Task<ServiceResponse<EmployeeDto>> InviteEmployee(int employeeId, InviteEmployeeRequest request)
        {
            await _employeeAccess.InviteAsync(BusinessId, employeeId, request.Email);
            return ServiceResponse<EmployeeDto>.Ok(await _employeeService.GetEmployeeByIdAsync(BusinessId, employeeId), "Davet gönderildi.");
        }

        /// <summary>Bekleyen daveti iptal eder ya da çalışanın hesap bağını kaldırır. Daveti hiç kabul etmemiş kayıt silinir.</summary>
        [HttpDelete("employees/{employeeId:int}/access")]
        public async Task<ServiceResponse<bool>> RevokeEmployeeAccess(int employeeId)
        {
            await _employeeAccess.RevokeAsync(BusinessId, employeeId);
            return ServiceResponse<bool>.Ok(true, "Çalışanın hesap bağı kaldırıldı.");
        }

        /// <summary>Çalışanın izin (off) saatleri. from verilmezse bugünden itibaren.</summary>
        [HttpGet("employees/{employeeId:int}/time-offs")]
        public async Task<ServiceResponse<List<EmployeeTimeOffDto>>> GetTimeOffs(int employeeId, [FromQuery] DateOnly? from = null) =>
            ServiceResponse<List<EmployeeTimeOffDto>>.Ok(await _employeeService.GetTimeOffsAsync(BusinessId, employeeId, from));

        /// <summary>Çalışanın belirli bir günde randevu alamayacağı saat aralığını ekler.</summary>
        [HttpPost("employees/{employeeId:int}/time-offs")]
        public async Task<ServiceResponse<EmployeeTimeOffDto>> AddTimeOff(int employeeId, SaveEmployeeTimeOffRequest request) =>
            ServiceResponse<EmployeeTimeOffDto>.Ok(await _employeeService.AddTimeOffAsync(BusinessId, employeeId, request), "İzin eklendi.");

        [HttpDelete("employees/{employeeId:int}/time-offs/{timeOffId:int}")]
        public async Task<ServiceResponse<bool>> DeleteTimeOff(int employeeId, int timeOffId)
        {
            await _employeeService.DeleteTimeOffAsync(BusinessId, employeeId, timeOffId);
            return ServiceResponse<bool>.Ok(true, "İzin silindi.");
        }

        #endregion

        #region Müşteriler ve randevular

        /// <summary>İşletmenin eklediği müşteriler ve randevu almış uygulama kullanıcıları (aynı telefon tek satır).</summary>
        [HttpGet("customers")]
        public async Task<ServiceResponse<List<BusinessCustomerDto>>> GetCustomers() =>
            ServiceResponse<List<BusinessCustomerDto>>.Ok(await _customerService.GetAsync(BusinessId));

        [HttpPost("customers")]
        public async Task<ServiceResponse<BusinessCustomerDto>> AddCustomer(SaveBusinessCustomerRequest request) =>
            ServiceResponse<BusinessCustomerDto>.Ok(await _customerService.AddAsync(BusinessId, request), "Müşteri eklendi.");

        /// <summary>Telefon rehberinden seçilen kişileri toplu ekler; kayıtlı ve geçersiz numaralar atlanır.</summary>
        [HttpPost("customers/import")]
        public async Task<ServiceResponse<ImportCustomersResult>> ImportCustomers(ImportCustomersRequest request) =>
            ServiceResponse<ImportCustomersResult>.Ok(await _customerService.ImportAsync(BusinessId, request));

        [HttpPut("customers/{recordNo:int}")]
        public async Task<ServiceResponse<BusinessCustomerDto>> UpdateCustomer(int recordNo, SaveBusinessCustomerRequest request) =>
            ServiceResponse<BusinessCustomerDto>.Ok(await _customerService.UpdateAsync(BusinessId, recordNo, request), "Müşteri güncellendi.");

        [HttpDelete("customers/{recordNo:int}")]
        public async Task<ServiceResponse<bool>> DeleteCustomer(int recordNo)
        {
            await _customerService.DeleteAsync(BusinessId, recordNo);
            return ServiceResponse<bool>.Ok(true, "Müşteri silindi.");
        }

        /// <summary>İşletmenin randevuları. from/to: yyyy-MM-dd, status: Pending|Approved|Cancelled|Completed.</summary>
        [HttpGet("appointments")]
        public async Task<ServiceResponse<List<AppointmentDto>>> GetAppointments([FromQuery] AppointmentQuery query) =>
            ServiceResponse<List<AppointmentDto>>.Ok(await _appointmentService.GetBusinessAppointmentsAsync(BusinessId, query));

        [HttpPost("appointments/{appointmentId:int}/approve")]
        public Task<ServiceResponse<AppointmentDto>> Approve(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Approved, "Randevu onaylandı.");

        [HttpPost("appointments/{appointmentId:int}/cancel")]
        public Task<ServiceResponse<AppointmentDto>> Cancel(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Cancelled, "Randevu iptal edildi.");

        [HttpPost("appointments/{appointmentId:int}/complete")]
        public Task<ServiceResponse<AppointmentDto>> Complete(int appointmentId) =>
            ChangeStatus(appointmentId, AppointmentStatus.Completed, "Randevu tamamlandı.");

        private async Task<ServiceResponse<AppointmentDto>> ChangeStatus(int appointmentId, AppointmentStatus status, string message) =>
            ServiceResponse<AppointmentDto>.Ok(await _appointmentService.ChangeStatusByBusinessAsync(BusinessId, appointmentId, status), message);

        #endregion
    }
}
