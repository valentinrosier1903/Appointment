using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    /// <summary>İşletmenin haftanın bir günü için çalışma saati. Her işletmede gün başına bir kayıt bulunur.</summary>
    public class BusinessWorkDateHour : Entity
    {
        public int BusinessId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public bool IsActive { get; set; }
    }
}
