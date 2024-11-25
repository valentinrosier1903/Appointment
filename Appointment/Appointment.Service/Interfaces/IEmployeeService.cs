using Appointment.Service.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeDTO> GetEmployeeByIdAsync(int id);
        Task<List<EmployeeDTO>> GetAllEmployeesAsync();
        Task CreateEmployeeAsync(EmployeeDTO dto);
        Task UpdateEmployeeAsync(int id, EmployeeDTO dto);
        Task DeleteEmployeeAsync(int id);
    }
}
