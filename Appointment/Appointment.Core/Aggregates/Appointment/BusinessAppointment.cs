using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Appointment
{
    public class BusinessAppointment : Entity
    {
        public int BusinessId { get; set; }
        public int EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public int BusinessServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartHour { get; set; }
        public TimeSpan EndHour { get; set; }
        public string Notes { get; set; }
        public bool IfApproval { get; set; }
        public bool IsDeleted { get; set; }
    }
}
