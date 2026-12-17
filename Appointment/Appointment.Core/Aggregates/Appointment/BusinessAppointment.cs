using Appointment.Core.Aggregates.Business;
using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Appointment
{
    public class BusinessAppointment : Entity
    {
        public int BusinessId { get; set; }
        public int? EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public int BusinessServiceId { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public string? Notes { get; set; }
        public decimal Price { get; set; }
        /// <summary>
        /// Randevu tamamlandığında çalışanın o andaki oranıyla hesaplanan komisyon.
        /// Oran sonradan değişse de geçmiş kayıtlar değişmez.
        /// </summary>
        public decimal CommissionAmount { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public Business.Business? Business { get; set; }
        public Employee.Employee? Employee { get; set; }
        public Customer.Customer? Customer { get; set; }
        public BusinessService? BusinessService { get; set; }

        public bool IsActive => Status is AppointmentStatus.Pending or AppointmentStatus.Approved;

        public bool Overlaps(TimeOnly start, TimeOnly end) => StartHour < end && start < EndHour;
    }
}
