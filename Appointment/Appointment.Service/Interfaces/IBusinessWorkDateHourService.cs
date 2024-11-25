using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IBusinessWorkDateHourService
    {
        Task<BusinessWorkDateHourDTO> GetBusinessWorkDateByIdAsync(int id);
        Task<List<BusinessWorkDateHourDTO>> GetAllBusinessWorkDateAsync();
        Task CreateBusinessWorkDateAsync(BusinessWorkDateHourDTO dto);
        Task UpdateBusinessWorkDateAsync(int id, BusinessWorkDateHourDTO dto);
        Task DeleteBusinessWorkDateAsync(int id);
    }
}
