using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Customer
{
    public class Customer : Entity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = "+90";
        public string MobileNo { get; set; } = string.Empty;

        /// <summary>
        /// Doluysa bu profil bir işletme hesabının "müşteri modu"dur; işletme sahibi
        /// tek hesapla başka işletmelerden randevu alabilir.
        /// </summary>
        public int? LinkedBusinessId { get; set; }
        /// <summary>İşletmelerin toplu duyurularını almak istiyor mu. Randevu bildirimlerini etkilemez.</summary>
        public bool AnnouncementsEnabled { get; set; } = true;
        public string PasswordHash { get; set; } = string.Empty;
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
}
