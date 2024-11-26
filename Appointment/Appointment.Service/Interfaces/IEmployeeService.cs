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
        Task<EmployeeDTO> CreateEmployeeAsync(EmployeeDTO dto);
        Task<EmployeeDTO> UpdateEmployeeAsync(int id, EmployeeDTO dto);
        Task DeleteEmployeeAsync(int id);
    }
}
