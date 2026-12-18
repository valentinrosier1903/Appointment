using Appointment.Core.Aggregates.Appointment;
using Appointment.Service.DTOs;

namespace Appointment.Service.Interfaces
{
    public interface IAuthService
    {
        /// <summary>Kullanıcı hesabı ile işletmesini birlikte oluşturur; işletme modunda döner.</summary>
        Task<AuthUserDto> RegisterBusinessAsync(RegisterBusinessRequest request);
        Task<AuthUserDto> RegisterCustomerAsync(RegisterCustomerRequest request);

        /// <summary>Tek giriş. Açılan mod: işletmesi varsa işletme, yoksa çalıştığı ilk işletme, yoksa müşteri.</summary>
        Task<AuthUserDto> LoginAsync(LoginRequest request);
        Task ChangePasswordAsync(int accountId, ChangePasswordRequest request);

        /// <summary>İşletmesi olmayan kullanıcının hesabına işletme açar; işletme modunda döner.</summary>
        Task<AuthUserDto> OpenBusinessAsync(int accountId, OpenBusinessRequest request);

        /// <summary>Hesabın modlarından birine geçer. id verilmezse o roldeki ilk mod.</summary>
        Task<AuthUserDto> SwitchModeAsync(int accountId, string role, int? id);

        /// <summary>Hesabı istenen modda döner; mod verilmezse ya da hesaba ait değilse varsayılan modda.</summary>
        Task<AuthUserDto> GetUserAsync(int accountId, string? role = null, int? id = null);

        /// <summary>Token'daki mod hâlâ bu hesaba ait mi (işletme silinmiş, çalışan ekipten çıkarılmış olabilir). Her istekte sorulur.</summary>
        Task<bool> IsModeValidAsync(int accountId, string role, int id);

        /// <summary>
        /// Hesap varsa e-postasına tek kullanımlık şifre sıfırlama kodu gönderir.
        /// Hesabın var olup olmadığı belli olmasın diye her durumda sessizce döner.
        /// </summary>
        Task RequestPasswordResetAsync(ForgotPasswordRequest request);

        /// <summary>Kodu doğrular, şifreyi değiştirir ve kullanıcıyı döner (doğrudan giriş için).</summary>
        Task<AuthUserDto> ResetPasswordAsync(ResetPasswordRequest request);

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

    public interface IEmployeeAccessService
    {
        /// <summary>
        /// Çalışan kaydını e-postayla davet eder (7 gün geçerli; öncekinin yerine geçer). O e-postayla hesap varsa
        /// bildirim gider, yoksa kişi kayıt olduğunda gider; yanıt iki durumda aynıdır. İşletme sahibinin kendi
        /// e-postası onay beklemeden bağlanır.
        /// </summary>
        Task InviteAsync(int businessId, int employeeId, string email);

        /// <summary>E-posta bu işletmenin başka bir çalışan kaydında (bağlı ya da davetli) varsa ConflictException.</summary>
        Task EnsureCanInviteAsync(int businessId, string email, int? employeeId = null);

        /// <summary>Bekleyen daveti iptal eder ya da hesap bağını kaldırır. Daveti hiç kabul etmemiş kayıt silinir.</summary>
        Task RevokeAsync(int businessId, int employeeId);

        /// <summary>Hesabın e-postasına gelmiş, süresi dolmamış davetler.</summary>
        Task<List<EmployeeInvitationDto>> GetInvitesAsync(int accountId);

        /// <summary>Daveti kabul eder; kişi işletmenin çalışanı olur. Çalışan kaydının No'sunu döner.</summary>
        Task<int> AcceptInviteAsync(int accountId, int employeeId);
        Task DeclineInviteAsync(int accountId, int employeeId);

        /// <summary>Çalışan işletmeden ayrılır; kaydı ekipten çıkar, işletmeye bildirilir.</summary>
        Task LeaveAsync(int employeeId);

        /// <summary>Yeni kayıt olan hesabın e-postasına daha önce gelmiş davetleri bildirim olarak iletir.</summary>
        Task NotifyPendingInvitesAsync(int accountId);
        Task<EmployeeProfileDto> GetProfileAsync(int employeeId);

        /// <summary>Yetki yoksa ForbiddenException; varsa çalışanın işletmesini döner.</summary>
        Task<int> RequireAsync(int employeeId, Func<EmployeePermissionDto, bool> permission);

        /// <summary>Görebileceği randevular: EmployeeId null ise işletmenin tümü, değilse yalnızca kendisininkiler.</summary>
        Task<(int BusinessId, int? EmployeeId)> GetScopeAsync(int employeeId);

        /// <summary>Randevu çalışanın kendisine aitse ve yönetme yetkisi varsa işletmesini döner.</summary>
        Task<int> RequireOwnAppointmentAsync(int employeeId, int appointmentId);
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
        Task<CustomerDto> SetAnnouncementsEnabledAsync(int id, bool enabled);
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
        Task<AppointmentDto> ChangeStatusByBusinessAsync(int businessId, int appointmentId, AppointmentStatus newStatus, bool byEmployee = false);
    }

    /// <summary>Uygulamanın yapılandırılmış saat dilimine göre "şu an".</summary>
    public interface IAppClock
    {
        DateTime Now { get; }
        DateOnly Today { get; }
    }
}
