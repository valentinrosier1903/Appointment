using System.ComponentModel.DataAnnotations;

namespace Appointment.Service.DTOs
{
    public class NotificationDto
    {
        public int No { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        public bool IsRead { get; set; }
        /// <summary>UTC.</summary>
        public DateTime CreatedAt { get; set; }
    }

    public class ExpenseDto
    {
        public int No { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class SaveExpenseRequest
    {
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Kategori zorunludur."), MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }
    }

    /// <summary>Bir çalışanın dönem içinde tamamladığı randevular ve hak ettiği komisyon.</summary>
    public class EmployeeEarningDto
    {
        /// <summary>null: çalışana atanmamış randevular.</summary>
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int CompletedCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal Commission { get; set; }
    }

    /// <summary>Dönem özeti. Net = Gelir − Gider − Komisyon.</summary>
    public class FinanceSummaryDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }
        /// <summary>Tamamlanan randevuların toplamı.</summary>
        public decimal Income { get; set; }
        public int CompletedCount { get; set; }
        /// <summary>Bekleyen ve onaylanmış (henüz tamamlanmamış) randevuların toplamı.</summary>
        public decimal ExpectedIncome { get; set; }
        public int ExpectedCount { get; set; }
        public decimal Expenses { get; set; }
        /// <summary>Çalışanlara ödenecek toplam komisyon.</summary>
        public decimal Commissions { get; set; }
        public decimal Net { get; set; }
        public List<EmployeeEarningDto> Employees { get; set; } = new();
    }
}
