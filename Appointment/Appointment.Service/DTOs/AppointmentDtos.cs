using System.ComponentModel.DataAnnotations;
using Appointment.Core.Aggregates.Appointment;

namespace Appointment.Service.DTOs
{
    public class AppointmentDto
    {
        public int No { get; set; }
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerMobileNo { get; set; }
        public int BusinessServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
        public string? Notes { get; set; }
        public AppointmentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAppointmentRequest
    {
        [Range(1, int.MaxValue)]
        public int BusinessId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Hizmet seçiniz.")]
        public int BusinessServiceId { get; set; }

        /// <summary>Boş bırakılırsa müsait bir çalışan otomatik atanır.</summary>
        public int? EmployeeId { get; set; }

        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartHour { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }

    public class AppointmentQuery
    {
        public DateOnly? From { get; set; }
        public DateOnly? To { get; set; }
        public AppointmentStatus? Status { get; set; }
        public int? EmployeeId { get; set; }
    }

    public class AvailableSlotDto
    {
        public TimeOnly StartHour { get; set; }
        public TimeOnly EndHour { get; set; }
    }
}
