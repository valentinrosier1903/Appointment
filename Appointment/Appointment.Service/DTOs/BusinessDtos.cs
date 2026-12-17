using System.ComponentModel.DataAnnotations;

namespace Appointment.Service.DTOs
{
    public class BusinessSummaryDto
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BusinessSectorId { get; set; }
        public string? SectorName { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? LogoPath { get; set; }
        public int ServiceCount { get; set; }
        public decimal? MinPrice { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        /// <summary>Aramada konum verildiyse kuş uçuşu mesafe.</summary>
        public double? DistanceKm { get; set; }
        /// <summary>İstek bir müşteri token'ı ile yapıldıysa dolu.</summary>
        public bool IsFavorite { get; set; }
    }

    public class BusinessDetailDto
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BusinessSectorId { get; set; }
        public string? SectorName { get; set; }
        public string Mail { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string AuthorisedName { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
        public BusinessInfoDto Info { get; set; } = new();
        public List<BusinessServiceDto> Services { get; set; } = new();
        public List<WorkHourDto> WorkHours { get; set; } = new();
        public List<EmployeeSummaryDto> Employees { get; set; } = new();
    }

    public class BusinessShareDto
    {
        public string Url { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        /// <summary>Bağlantının önüne yazılacak hazır metin.</summary>
        public string Text { get; set; } = string.Empty;
    }

    public class UpdateBusinessRequest
    {
        [Required(ErrorMessage = "İşletme adı zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Sektör seçiniz.")]
        public int BusinessSectorId { get; set; }

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yetkili adı zorunludur."), MaxLength(200)]
        public string AuthorisedName { get; set; } = string.Empty;
    }

    public class BusinessInfoDto
    {
        [MaxLength(500)] public string? Address { get; set; }
        [MaxLength(100)] public string? City { get; set; }
        [MaxLength(100)] public string? Region { get; set; }
        [MaxLength(100)] public string? Country { get; set; }
        [MaxLength(20)] public string? PostalCode { get; set; }
        [MaxLength(1000)] public string? Notes { get; set; }
        [MaxLength(200)] public string? Company { get; set; }
        [MaxLength(32)] public string? CompanyPhone { get; set; }
        [Range(-90, 90, ErrorMessage = "Geçersiz enlem.")] public double? Latitude { get; set; }
        [Range(-180, 180, ErrorMessage = "Geçersiz boylam.")] public double? Longitude { get; set; }
        [MaxLength(500)] public string? LogoPath { get; set; }
    }

    public class BusinessSearchQuery
    {
        public string? Search { get; set; }
        public int? SectorId { get; set; }
        public string? City { get; set; }

        /// <summary>Kullanıcının konumu. Verilirse sonuçlar mesafeye göre sıralanır.</summary>
        [Range(-90, 90)] public double? Latitude { get; set; }
        [Range(-180, 180)] public double? Longitude { get; set; }
        /// <summary>Konumla birlikte verilirse yalnızca bu yarıçaptaki (km) işletmeler döner.</summary>
        [Range(0.1, 500)] public double? RadiusKm { get; set; }
        /// <summary>true ise yalnızca haritada konumu olan işletmeler.</summary>
        public bool OnlyWithLocation { get; set; }
    }

    public class BusinessSectorDto
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class BusinessServiceDto
    {
        public int No { get; set; }
        public int BusinessId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public int Order { get; set; }
    }

    public class SaveBusinessServiceRequest
    {
        [Required(ErrorMessage = "Hizmet adı zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Range(0, 1_000_000, ErrorMessage = "Geçerli bir fiyat giriniz.")]
        public decimal Price { get; set; }

        [Range(5, 600, ErrorMessage = "Süre 5 ile 600 dakika arasında olmalıdır.")]
        public int Duration { get; set; }

        public int Order { get; set; }
    }

    public class WorkHourDto
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public bool IsActive { get; set; }
    }
}
