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

        /// <summary>Daveti kabul eden kullanıcı hesabı (Customer.No). Boşsa çalışan uygulamaya giremez.</summary>
        public int? CustomerId { get; set; }
        /// <summary>Invited: daveti henüz kabul etmedi; müşterilere görünmez, randevu alamaz.</summary>
        public EmployeeStatus Status { get; set; }
        /// <summary>Davet edilen e-posta; kabulden sonra bağlı hesabın e-postası olarak kalır.</summary>
        public string? InviteEmail { get; set; }
        /// <summary>Bekleyen davetin son geçerlilik anı (UTC). Kabul edilince boşalır.</summary>
        public DateTime? InviteExpiresAt { get; set; }

        // Tek hesaba geçişten önceki çalışan girişi. Yalnızca eski kayıtları taşımak için durur (AccountUnifier).
        public string? LoginEmail { get; set; }
        public string? PasswordHash { get; set; }
        public string? InviteCodeHash { get; set; }

        /// <summary>Bir kullanıcı hesabına bağlı ve ekipte.</summary>
        public bool HasAccess => CustomerId != null && Status == EmployeeStatus.Active;

        /// <summary>Yanıt bekleyen bir davet var mı (süresi dolmuş olabilir).</summary>
        public bool HasInvite => CustomerId == null && InviteEmail != null;

        /// <summary>Hesap bağını ve bekleyen daveti kaldırır.</summary>
        public void ClearAccess()
        {
            CustomerId = null;
            InviteEmail = null;
            InviteExpiresAt = null;
        }

        public EmployeePermission? EmployeePermission { get; set; }

        /// <summary>Çalışanın verebildiği hizmetler. Boşsa işletmenin tüm hizmetlerini verebilir.</summary>
        public List<EmployeesService> EmployeesServices { get; set; } = new();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public enum EmployeeStatus
    {
        Active = 0,
        /// <summary>E-postayla davet edildi, kişi henüz onaylamadı.</summary>
        Invited = 1
    }
}
