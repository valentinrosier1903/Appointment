using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IAppointmentService
    {
        Task<BusinessAppointmentDTO> GetAppointmentByIdAsync(int id);
        Task<List<BusinessAppointmentDTO>> GetAllAppointmentAsync();
        Task CreateAppointmentAsync(BusinessAppointmentDTO dto);
        Task UpdateAppointmentAsync(int id, BusinessAppointmentDTO dto);
        Task DeleteAppointmentsync(int id);
    }
}
