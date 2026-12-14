using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<EmployeesService> _employeeServiceRepository;
        private readonly IRepository<BusinessService> _serviceRepository;

        public EmployeeService(IRepository<Employee> employeeRepository, IRepository<EmployeesService> employeeServiceRepository, IRepository<BusinessService> serviceRepository)
        {
            _employeeRepository = employeeRepository;
            _employeeServiceRepository = employeeServiceRepository;
            _serviceRepository = serviceRepository;
        }

        public async Task<List<EmployeeDto>> GetByBusinessAsync(int businessId)
        {
            var employees = await WithDetails().AsNoTracking()
                .Where(e => e.BusinessId == businessId)
                .OrderBy(e => e.FirstName).ThenBy(e => e.LastName)
                .ToListAsync();
            return employees.Select(e => e.ToDto()).ToList();
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int businessId, int employeeId) =>
            (await GetOwnedAsync(businessId, employeeId)).ToDto();

        public async Task<EmployeeDto> CreateEmployeeAsync(int businessId, SaveEmployeeRequest request)
        {
            await ValidateServiceIdsAsync(businessId, request.ServiceIds);

            var employee = new Employee { BusinessId = businessId };
            employee.Apply(request);
            employee.EmployeesServices = request.ServiceIds.Distinct()
                .Select(id => new EmployeesService { BusinessServiceId = id }).ToList();
            await _employeeRepository.AddAsync(employee);
            return employee.ToDto();
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(int businessId, int employeeId, SaveEmployeeRequest request)
        {
            await ValidateServiceIdsAsync(businessId, request.ServiceIds);

            var employee = await GetOwnedAsync(businessId, employeeId);
            employee.Apply(request);

            var wanted = request.ServiceIds.Distinct().ToHashSet();
            _employeeServiceRepository.RemoveRange(employee.EmployeesServices.Where(s => !wanted.Contains(s.BusinessServiceId)).ToList());
            employee.EmployeesServices.RemoveAll(s => !wanted.Contains(s.BusinessServiceId));
            foreach (var id in wanted.Where(id => employee.EmployeesServices.All(s => s.BusinessServiceId != id)))
                employee.EmployeesServices.Add(new EmployeesService { EmployeeId = employee.No, BusinessServiceId = id });

            await _employeeRepository.UpdateAsync(employee);
            return employee.ToDto();
        }

        public async Task DeleteEmployeeAsync(int businessId, int employeeId)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);
            await _employeeRepository.DeleteAsync(employee);
        }

        private IQueryable<Employee> WithDetails() =>
            _employeeRepository.Query()
                .Include(e => e.EmployeePermission)
                .Include(e => e.EmployeesServices);

        private async Task<Employee> GetOwnedAsync(int businessId, int employeeId)
        {
            var employee = await WithDetails().FirstOrDefaultAsync(e => e.No == employeeId)
                ?? throw new NotFoundException($"Çalışan bulunamadı (No: {employeeId}).");
            if (employee.BusinessId != businessId)
                throw new ForbiddenException("Bu çalışan işletmenize ait değil.");
            return employee;
        }

        private async Task ValidateServiceIdsAsync(int businessId, List<int> serviceIds)
        {
            if (serviceIds.Count == 0) return;
            var ids = serviceIds.Distinct().ToList();
            var ownedCount = await _serviceRepository.Query().CountAsync(s => s.BusinessId == businessId && ids.Contains(s.No));
            if (ownedCount != ids.Count)
                throw new BusinessRuleException("Seçilen hizmetlerden bazıları işletmenize ait değil.");
        }
    }

    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<BusinessAppointment> _appointmentRepository;

        public CustomerService(IRepository<Customer> customerRepository, IRepository<BusinessAppointment> appointmentRepository)
        {
            _customerRepository = customerRepository;
            _appointmentRepository = appointmentRepository;
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Müşteri bulunamadı (No: {id}).");
            return customer.ToDto();
        }

        public async Task<CustomerDto> UpdateCustomerAsync(int id, UpdateCustomerRequest request)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Müşteri bulunamadı (No: {id}).");
            customer.Apply(request);
            await _customerRepository.UpdateAsync(customer);
            return customer.ToDto();
        }

        public async Task<List<CustomerDto>> GetByBusinessAsync(int businessId)
        {
            var customerIds = _appointmentRepository.Query()
                .Where(a => a.BusinessId == businessId)
                .Select(a => a.CustomerId);
            var customers = await _customerRepository.Query().AsNoTracking()
                .Where(c => customerIds.Contains(c.No))
                .OrderBy(c => c.Name)
                .ToListAsync();
            return customers.Select(c => c.ToDto()).ToList();
        }
    }
}
