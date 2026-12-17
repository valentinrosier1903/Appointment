using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    /// <summary>İşletmenin elle girdiği gider kaydı (kira, malzeme, fatura vb.).</summary>
    public class BusinessExpense : Entity
    {
        public int BusinessId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
