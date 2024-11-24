using Appointment.Core.Aggregates.Appointment;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository<BusinessAppointment> _businessAppointmentRepository;

        public AppointmentService(IAppointmentRepository<BusinessAppointment> businessappointmentRepository)
        {
            _businessAppointmentRepository = businessappointmentRepository;
        }
    }
}
