using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDTO> GetCustomerByIdAsync(int id);
        Task<List<CustomerDTO>> GetAllCustomersAsync();
        Task CreateCustomerAsync(CustomerDTO dto);
        Task UpdateCustomerAsync(int id, CustomerDTO dto);
        Task DeleteCustomerAsync(int id);
    }
}
