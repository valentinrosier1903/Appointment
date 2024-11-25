using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IBusinessServicesService
    {
        Task<BusinessServiceDTO> GetBusinessServiceByIdAsync(int id);
        Task<List<BusinessServiceDTO>> GetAllBusinessServicesAsync();
        Task CreateBusinessServiceAsync(BusinessServiceDTO dto);
        Task UpdateBusinessServiceAsync(int id, BusinessServiceDTO dto);
        Task DeleteBusinessServiceAsync(int id);
    }
}
