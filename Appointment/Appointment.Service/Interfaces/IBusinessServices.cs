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
        Task CreateBusinessAsync(BusinessDto dto);
        Task UpdateBusinessAsync(int id, BusinessDto dto);
        Task DeleteBusinessAsync(int id);
    }
}
