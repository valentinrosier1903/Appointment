using Appointment.Core.Aggregates.Employee;
using Appointment.Data.Repositories;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Implementations
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository<Employee> _employeeRepository;
        public EmployeeService(IEmployeeRepository<Employee> employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task CreateEmployeeAsync(EmployeeDTO dto)
        {
            var employee = EmployeeMapper.ToModel(dto);
            await _employeeRepository.AddAsync(employee);
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new NotFoundException($"Employee with ID {id} not found.");

            await _employeeRepository.DeleteAsync(employee);
        }

        public async Task<List<EmployeeDTO>> GetAllEmployeesAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();
            return EmployeeMapper.ToDtoList(employees);
        }

        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new NotFoundException($"Employee with ID {id} not found.");

            return EmployeeMapper.ToDto(employee);
        }

        public async Task UpdateEmployeeAsync(int id, EmployeeDTO dto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);
            if (employee == null)
                throw new NotFoundException($"Employee with ID {id} not found.");
            employee = EmployeeMapper.ToModel(dto);

            //business.UpdateInfo(dt.Name, dto.Sector);
            await _employeeRepository.UpdateAsync(employee);
        }
    }
}
