using System.ComponentModel.DataAnnotations;

namespace Appointment.Service.DTOs
{
    public class EmployeePermissionDto
    {
        public bool GainSee { get; set; }
        public bool AppointmentsSee { get; set; }
        public bool AddedCustomer { get; set; }
        /// <summary>Kendi randevularını onaylayabilir, iptal edip tamamlayabilir.</summary>
        public bool AppointmentsManage { get; set; }
    }

    /// <summary>Çalışan kaydının bir kullanıcı hesabıyla bağı.</summary>
    public enum EmployeeAccess
    {
        /// <summary>Hesaba bağlı değil (tek hesaba geçişten önce eklenmiş kayıt ya da bağı kaldırılmış).</summary>
        None,
        /// <summary>E-postayla davet edildi, yanıt bekleniyor (süresi dolmuş olabilir).</summary>
        Invited,
        /// <summary>Kişi daveti kabul etti; kendi hesabıyla çalışan moduna girebilir.</summary>
        Active
    }

    public class InviteEmployeeRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)]
        public string Email { get; set; } = string.Empty;
    }

    /// <summary>Kullanıcıya gelen, yanıt bekleyen ekip daveti.</summary>
    public class EmployeeInvitationDto
    {
        /// <summary>Davet edilen çalışan kaydının No'su; kabul/ret bu kimlikle yapılır.</summary>
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        /// <summary>İşletmenin kayda yazdığı ad.</summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>UTC.</summary>
        public DateTime ExpiresAt { get; set; }
    }

    /// <summary>Giriş yapmış çalışanın kendi görünümü.</summary>
    public class EmployeeProfileDto
    {
        public int No { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? MobileNo { get; set; }
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public EmployeePermissionDto Permission { get; set; } = new();
    }

    public class EmployeeSummaryDto
    {
        public int No { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImagePath { get; set; }
        /// <summary>Boşsa tüm hizmetleri verebilir.</summary>
        public List<int> ServiceIds { get; set; } = new();
    }

    public class EmployeeDto
    {
        public int No { get; set; }
        public int BusinessId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Notes { get; set; }
        public string? ProfileImagePath { get; set; }
        /// <summary>Tamamladığı randevulardan aldığı komisyon yüzdesi (0–100).</summary>
        public decimal CommissionRate { get; set; }
        public List<int> ServiceIds { get; set; } = new();
        public EmployeePermissionDto Permission { get; set; } = new();
        public EmployeeAccess Access { get; set; }
        /// <summary>false ise kişi daveti henüz kabul etmedi: müşterilere görünmez, randevu alamaz.</summary>
        public bool IsInTeam { get; set; }
        /// <summary>Bağlı hesabın ya da davet edilen kişinin e-postası.</summary>
        public string? LoginEmail { get; set; }
        /// <summary>UTC.</summary>
        public DateTime? InviteExpiresAt { get; set; }
    }

    public class SaveEmployeeRequest
    {
        [Required(ErrorMessage = "Ad zorunludur."), MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)] public string LastName { get; set; } = string.Empty;
        [MaxLength(32)] public string? MobileNo { get; set; }
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)] public string? Email { get; set; }
        [MaxLength(32)] public string? Phone { get; set; }
        [MaxLength(500)] public string? Address { get; set; }
        [MaxLength(100)] public string? City { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }
        [MaxLength(500)] public string? ProfileImagePath { get; set; }
        [Range(0, 100, ErrorMessage = "Komisyon oranı 0 ile 100 arasında olmalıdır.")] public decimal CommissionRate { get; set; }
        public List<int> ServiceIds { get; set; } = new();
        public EmployeePermissionDto Permission { get; set; } = new();
    }

    /// <summary>Çalışanın randevu alamayacağı saat aralığı.</summary>
    public class EmployeeTimeOffDto
    {
        public int No { get; set; }
        public int EmployeeId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public string? Note { get; set; }
    }

    public class SaveEmployeeTimeOffRequest
    {
        public DateOnly Date { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }

        [MaxLength(200)]
        public string? Note { get; set; }
    }

    public class CustomerDto
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = "+90";
        public string MobileNo { get; set; } = string.Empty;
        public int? LinkedBusinessId { get; set; }
        /// <summary>İşletme duyurularını alıyor mu.</summary>
        public bool AnnouncementsEnabled { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Notes { get; set; }
        public string? Company { get; set; }
        public string? CompanyPhone { get; set; }
    }

    /// <summary>İşletmenin müşteri listesindeki satır.</summary>
    public class BusinessCustomerDto
    {
        /// <summary>İşletmenin kendi kaydının No'su; yalnızca dolu olanlar düzenlenip silinebilir.</summary>
        public int? RecordNo { get; set; }
        /// <summary>Randevu almış uygulama kullanıcısıysa müşteri No'su.</summary>
        public int? CustomerNo { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = "+90";
        public string MobileNo { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Notes { get; set; }
        public int AppointmentCount { get; set; }
    }

    public class SaveBusinessCustomerRequest
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string MobileNo { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)] public string? Email { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }
    }

    public class ImportCustomersRequest
    {
        [Required, MinLength(1, ErrorMessage = "En az bir kişi seçiniz."), MaxLength(2000, ErrorMessage = "Tek seferde en fazla 2000 kişi eklenebilir.")]
        public List<ImportCustomerItem> Customers { get; set; } = new();
    }

    /// <summary>Tek bir bozuk satır tüm aktarımı durdurmasın diye burada doğrulama yoktur; servis atlar ve sayar.</summary>
    public class ImportCustomerItem
    {
        public string? Name { get; set; }
        public string? PhoneCountryCode { get; set; }
        public string? MobileNo { get; set; }
    }

    public class ImportCustomersResult
    {
        public int Added { get; set; }
        public int AlreadyRegistered { get; set; }
        public int Invalid { get; set; }
    }

    public class AnnouncementPreferenceRequest
    {
        public bool Enabled { get; set; }
    }

    public class UpdateCustomerRequest
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string MobileNo { get; set; } = string.Empty;

        [MaxLength(500)] public string? Address { get; set; }
        [MaxLength(32)] public string? Phone { get; set; }
        [MaxLength(100)] public string? City { get; set; }
        [MaxLength(100)] public string? Region { get; set; }
        [MaxLength(100)] public string? Country { get; set; }
        [MaxLength(20)] public string? PostalCode { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }
        [MaxLength(200)] public string? Company { get; set; }
        [MaxLength(32)] public string? CompanyPhone { get; set; }
    }
}
