using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Employee
{
    public class Employee : Entity, ISoftDeletable
    {
        public int BusinessId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MobileNo { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Notes { get; set; }
        public string? ProfileImagePath { get; set; }
        /// <summary>Tamamladığı randevuların ücretinden aldığı komisyon yüzdesi (0–100).</summary>
        public decimal CommissionRate { get; set; }
        public bool IsDeleted { get; set; }

        /// <summary>Uygulamaya giriş e-postası; çalışan daveti kabul ederken kendisi belirler. İletişim e-postasından (Email) ayrıdır.</summary>
        public string? LoginEmail { get; set; }
        /// <summary>Doluysa çalışan uygulamaya girebilir.</summary>
        public string? PasswordHash { get; set; }
        /// <summary>Kullanılmamış davet kodunun hash'i.</summary>
        public string? InviteCodeHash { get; set; }
        /// <summary>UTC.</summary>
        public DateTime? InviteExpiresAt { get; set; }

        public bool HasAccess => PasswordHash != null;

        /// <summary>Girişi ve bekleyen daveti kaldırır.</summary>
        public void ClearAccess()
        {
            LoginEmail = null;
            PasswordHash = null;
            InviteCodeHash = null;
            InviteExpiresAt = null;
        }

        public EmployeePermission? EmployeePermission { get; set; }

        /// <summary>Çalışanın verebildiği hizmetler. Boşsa işletmenin tüm hizmetlerini verebilir.</summary>
        public List<EmployeesService> EmployeesServices { get; set; } = new();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
