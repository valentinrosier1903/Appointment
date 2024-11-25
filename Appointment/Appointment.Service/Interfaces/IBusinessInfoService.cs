using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IBusinessInfoService
    {
        Task<BusinessInfoDTO> GetBusinessInfoByIdAsync(int id);
        Task<List<BusinessInfoDTO>> GetAllBusinessInfoAsync();
        Task CreateBusinessInfoAsync(BusinessInfoDTO dto);
        Task UpdateBusinessInfoAsync(int id, BusinessInfoDTO dto);
        Task DeleteBusinessInfosync(int id);
    }
}
