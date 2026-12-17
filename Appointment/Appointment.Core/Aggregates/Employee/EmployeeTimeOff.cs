using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Employee
{
    /// <summary>
    /// Çalışanın belirli bir günde randevu alamayacağı saat aralığı (dışarıda işi, izni vb.).
    /// Bu aralıkta çalışana randevu atanmaz.
    /// </summary>
    public class EmployeeTimeOff : Entity
    {
        public int EmployeeId { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public string? Note { get; set; }

        public bool Overlaps(TimeOnly start, TimeOnly end) => StartHour < end && start < EndHour;
    }
}
