using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IBusinessServices
    {
        Task<BusinessDto> GetBusinessByIdAsync(int id);
        Task<List<BusinessDto>> GetAllBusinessesAsync();
        Task CreateBusinessAsync(CreateBusinessDto dto);
        Task UpdateBusinessAsync(int id, UpdateBusinessDto dto);
        Task DeleteBusinessAsync(int id);
    }
}
