using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IBusinessSectorService
    {
        Task<BusinessSectorDTO> GetBusinessSectorByIdAsync(int id);
        Task<List<BusinessSectorDTO>> GetAllBusinessSectorAsync();
        Task CreateBusinessSectorAsync(BusinessSectorDTO dto);
        Task UpdateBusinessSectorAsync(int id, BusinessSectorDTO dto);
        Task DeleteBusinessSectorsync(int id);
    }
}
