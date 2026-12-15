using Appointment.Core.Aggregates.Appointment;
using Appointment.Service.DTOs;

namespace Appointment.Service.Interfaces
{
    public interface IAuthService
    {
        Task<AuthUserDto> RegisterBusinessAsync(RegisterBusinessRequest request);
        Task<AuthUserDto> RegisterCustomerAsync(RegisterCustomerRequest request);
        Task<AuthUserDto> LoginAsync(LoginRequest request);
        Task ChangePasswordAsync(string role, int userId, ChangePasswordRequest request);

        /// <summary>
        /// İşletme → bağlı müşteri profiline (yoksa oluşturur), bağlı müşteri profili → işletmesine geçer.
        /// </summary>
        Task<AuthUserDto> SwitchRoleAsync(string currentRole, int userId);

        /// <summary>Google / Facebook / Apple ile giriş.</summary>
        Task<AuthUserDto> ExternalLoginAsync(ExternalLoginRequest request);
        List<ExternalProviderDto> GetExternalProviders();
    }

    public interface IBusinessServices
    {
        /// <param name="customerId">Verilirse IsFavorite alanı doldurulur.</param>
        Task<List<BusinessSummaryDto>> SearchAsync(BusinessSearchQuery query, int? customerId = null);
        Task<BusinessDetailDto> GetBusinessByIdAsync(int id, int? customerId = null);
        Task<BusinessDetailDto> UpdateBusinessAsync(int id, UpdateBusinessRequest request);
        Task<BusinessInfoDto> UpdateBusinessInfoAsync(int businessId, BusinessInfoDto request);
        Task DeleteBusinessAsync(int id);
    }

    public interface IFavoriteService
    {
        Task<List<BusinessSummaryDto>> GetFavoritesAsync(int customerId, double? latitude = null, double? longitude = null);
        Task AddAsync(int customerId, int businessId);
        Task RemoveAsync(int customerId, int businessId);
    }

    public interface IBusinessSectorService
    {
        Task<List<BusinessSectorDto>> GetAllBusinessSectorAsync();
    }

    public interface IBusinessServicesService
    {
        Task<List<BusinessServiceDto>> GetByBusinessAsync(int businessId);
        Task<BusinessServiceDto> CreateAsync(int businessId, SaveBusinessServiceRequest request);
        Task<BusinessServiceDto> UpdateAsync(int businessId, int serviceId, SaveBusinessServiceRequest request);
        Task DeleteAsync(int businessId, int serviceId);
    }

    public interface IBusinessWorkDateHourService
    {
        Task<List<WorkHourDto>> GetByBusinessAsync(int businessId);
        Task<List<WorkHourDto>> SaveAsync(int businessId, List<WorkHourDto> workHours);
    }

    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetByBusinessAsync(int businessId);
        Task<EmployeeDto> GetEmployeeByIdAsync(int businessId, int employeeId);
        Task<EmployeeDto> CreateEmployeeAsync(int businessId, SaveEmployeeRequest request);
        Task<EmployeeDto> UpdateEmployeeAsync(int businessId, int employeeId, SaveEmployeeRequest request);
        Task DeleteEmployeeAsync(int businessId, int employeeId);
    }

    public interface ICustomerService
    {
        Task<CustomerDto> GetCustomerByIdAsync(int id);
        Task<CustomerDto> UpdateCustomerAsync(int id, UpdateCustomerRequest request);
        /// <summary>İşletmeden en az bir randevu almış müşteriler.</summary>
        Task<List<CustomerDto>> GetByBusinessAsync(int businessId);
    }

    public interface IAvailabilityService
    {
        Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int businessId, int serviceId, DateOnly date, int? employeeId);
    }

    public interface IAppointmentService
    {
        Task<AppointmentDto> CreateAppointmentAsync(int customerId, CreateAppointmentRequest request);
        Task<List<AppointmentDto>> GetCustomerAppointmentsAsync(int customerId);
        Task<List<AppointmentDto>> GetBusinessAppointmentsAsync(int businessId, AppointmentQuery query);
        Task<AppointmentDto> GetAppointmentAsync(int id);
        Task<AppointmentDto> CancelByCustomerAsync(int customerId, int appointmentId);
        Task<AppointmentDto> ChangeStatusByBusinessAsync(int businessId, int appointmentId, AppointmentStatus newStatus);
    }

    /// <summary>Uygulamanın yapılandırılmış saat dilimine göre "şu an".</summary>
    public interface IAppClock
    {
        DateTime Now { get; }
        DateOnly Today { get; }
    }
}
