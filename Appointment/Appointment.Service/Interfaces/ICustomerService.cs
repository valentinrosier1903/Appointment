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
        Task<CustomerDTO> CreateCustomerAsync(CustomerDTO dto);
        Task<CustomerDTO> UpdateCustomerAsync(int id, CustomerDTO dto);
        Task DeleteCustomerAsync(int id);
    }
}
