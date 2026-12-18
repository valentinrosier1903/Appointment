using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Employee
{
    public class EmployeePermission : Entity
    {
        public int EmployeeId { get; set; }
        public int BusinessId { get; set; }
        public bool GainSee { get; set; }         // Kazanç, kasa, borç, alacak görebilir
        public bool AppointmentsSee { get; set; } // Tüm randevuları görebilir
        public bool AddedCustomer { get; set; }   // Müşteri ekleyebilir
        public bool AppointmentsManage { get; set; } // Kendi randevularını onaylayabilir, iptal edip tamamlayabilir
    }
}
