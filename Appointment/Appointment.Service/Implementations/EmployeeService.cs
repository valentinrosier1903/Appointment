using Appointment.Core.Aggregates.Employee;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.Interfaces;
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
    }
}
