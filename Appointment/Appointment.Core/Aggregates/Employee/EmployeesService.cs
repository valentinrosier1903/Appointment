using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Employee
{
    /// <summary>Çalışan ile işletme hizmeti arasındaki ilişki.</summary>
    public class EmployeesService : Entity
    {
        public int EmployeeId { get; set; }
        public int BusinessServiceId { get; set; }
    }
}
