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
        /// Hesap varsa e-postasına tek kullanımlık şifre sıfırlama kodu gönderir.
        /// Hesabın var olup olmadığı belli olmasın diye her durumda sessizce döner.
        /// </summary>
        Task RequestPasswordResetAsync(ForgotPasswordRequest request);

        /// <summary>Kodu doğrular, şifreyi değiştirir ve kullanıcıyı döner (doğrudan giriş için).</summary>
        Task<AuthUserDto> ResetPasswordAsync(ResetPasswordRequest request);

        /// <summary>
        /// İşletme → bağlı müşteri profiline (yoksa oluşturur), bağlı müşteri profili → işletmesine geçer.
        /// </summary>
        Task<AuthUserDto> SwitchRoleAsync(string currentRole, int userId);

        /// <summary>Google / Facebook ile giriş.</summary>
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

        /// <summary>Çalışanın bugünden itibaren (ya da verilen tarihten sonraki) izin saatleri.</summary>
        Task<List<EmployeeTimeOffDto>> GetTimeOffsAsync(int businessId, int employeeId, DateOnly? from = null);
        Task<EmployeeTimeOffDto> AddTimeOffAsync(int businessId, int employeeId, SaveEmployeeTimeOffRequest request);
        Task DeleteTimeOffAsync(int businessId, int employeeId, int timeOffId);
    }

    public interface INotificationService
    {
        Task NotifyAsync(string role, int userId, string title, string body, int? appointmentId = null);
        /// <summary>Son bildirimler, yeniden eskiye.</summary>
        Task<List<NotificationDto>> GetAsync(string role, int userId);
        Task<int> GetUnreadCountAsync(string role, int userId);
        Task MarkAllReadAsync(string role, int userId);
    }

    public interface IFinanceService
    {
        /// <summary>Tarih verilmezse içinde bulunulan ay.</summary>
        Task<FinanceSummaryDto> GetSummaryAsync(int businessId, DateOnly? from, DateOnly? to);
        Task<List<ExpenseDto>> GetExpensesAsync(int businessId, DateOnly? from, DateOnly? to);
        Task<ExpenseDto> AddExpenseAsync(int businessId, SaveExpenseRequest request);
        Task DeleteExpenseAsync(int businessId, int expenseId);
    }

    /// <summary>E-posta gönderimi. SMTP yapılandırılmamışsa API katmanı iletiyi yalnızca log'a yazar.</summary>
    public interface IEmailSender
    {
        Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    }

    public interface ICustomerService
    {
        Task<CustomerDto> GetCustomerByIdAsync(int id);
        Task<CustomerDto> UpdateCustomerAsync(int id, UpdateCustomerRequest request);
    }

    /// <summary>İşletmenin müşteri listesi: kendi eklediği kayıtlar ve randevu almış uygulama kullanıcıları.</summary>
    public interface IBusinessCustomerService
    {
        Task<List<BusinessCustomerDto>> GetAsync(int businessId);
        Task<BusinessCustomerDto> AddAsync(int businessId, SaveBusinessCustomerRequest request);
        Task<BusinessCustomerDto> UpdateAsync(int businessId, int recordNo, SaveBusinessCustomerRequest request);
        Task DeleteAsync(int businessId, int recordNo);

        /// <summary>Rehberden toplu ekleme. Zaten kayıtlı ve geçersiz numaralar atlanır, sayıları döner.</summary>
        Task<ImportCustomersResult> ImportAsync(int businessId, ImportCustomersRequest request);
    }

    public interface ILocationService
    {
        IReadOnlyList<CityDto> GetCities();

        /// <summary>İl ve ilçeyi listedeki yazımıyla döner; listede yoksa BusinessRuleException.</summary>
        (string? City, string? District) Resolve(string? city, string? district);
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
