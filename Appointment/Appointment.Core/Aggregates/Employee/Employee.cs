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

        public EmployeePermission? EmployeePermission { get; set; }

        /// <summary>Çalışanın verebildiği hizmetler. Boşsa işletmenin tüm hizmetlerini verebilir.</summary>
        public List<EmployeesService> EmployeesServices { get; set; } = new();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
