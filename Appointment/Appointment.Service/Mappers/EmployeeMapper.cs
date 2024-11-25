using Appointment.Core.Aggregates.Employee;
using Appointment.Service.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Mappers
{

    public static class EmployeeMapper
    {
        public static EmployeeDTO ToDto(Employee employee)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Employee, BusinessAppointmentDTO>();
            });

            var mapper = config.CreateMapper();
            EmployeeDTO employeeDTO = mapper.Map<EmployeeDTO>(employee);
            return employeeDTO;
        }
        public static Employee ToModel(EmployeeDTO employeeDTO)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<EmployeeDTO, Employee>();
            });

            var mapper = config.CreateMapper();
            Employee employeemodel = mapper.Map<Employee>(employeeDTO);
            return employeemodel;
        }
        public static List<EmployeeDTO> ToDtoList(List<Employee> employees)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Employee, EmployeeDTO>();
            });

            var mapper = config.CreateMapper();
            List<EmployeeDTO> employeeDTOs = mapper.Map<List<EmployeeDTO>>(employees);
            return employeeDTOs;
        }

    }
}
