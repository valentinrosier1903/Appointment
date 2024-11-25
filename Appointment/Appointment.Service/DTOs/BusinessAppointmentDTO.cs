using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.DTOs
{
    public class BusinessAppointmentDTO
    {
        public int BusinessId { get; set; }
        public int EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public int BusinessServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartHour { get; set; }
        public TimeSpan EndHour { get; set; }
        public string Notes { get; set; }
    }
}
