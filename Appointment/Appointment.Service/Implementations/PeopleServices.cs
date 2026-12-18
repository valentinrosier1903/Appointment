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
        private readonly IRepository<EmployeeTimeOff> _timeOffRepository;
        private readonly IRepository<BusinessAppointment> _appointmentRepository;
        private readonly IAppClock _clock;
        private readonly IEmployeeAccessService _access;

        public EmployeeService(
            IRepository<Employee> employeeRepository,
            IRepository<EmployeesService> employeeServiceRepository,
            IRepository<BusinessService> serviceRepository,
            IRepository<EmployeeTimeOff> timeOffRepository,
            IRepository<BusinessAppointment> appointmentRepository,
            IAppClock clock,
            IEmployeeAccessService access)
        {
            _access = access;
            _employeeRepository = employeeRepository;
            _employeeServiceRepository = employeeServiceRepository;
            _serviceRepository = serviceRepository;
            _timeOffRepository = timeOffRepository;
            _appointmentRepository = appointmentRepository;
            _clock = clock;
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
            // Ekibe onaysız kimse eklenmez: kayıt davetli olarak açılır, kişi kendi hesabıyla onaylayınca ekibe girer.
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new BusinessRuleException("Çalışanı davet etmek için e-postası zorunludur.");
            await ValidateServiceIdsAsync(businessId, request.ServiceIds);
            await _access.EnsureCanInviteAsync(businessId, request.Email);

            var employee = new Employee { BusinessId = businessId, Status = EmployeeStatus.Invited };
            employee.Apply(request);
            employee.EmployeesServices = request.ServiceIds.Distinct()
                .Select(id => new EmployeesService { BusinessServiceId = id }).ToList();
            await _employeeRepository.AddAsync(employee);
            await _access.InviteAsync(businessId, employee.No, request.Email);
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
            // Hesap bağı kalkar: kişinin çalışan modu hemen kapanır, aynı e-posta yeniden davet edilebilir.
            employee.ClearAccess();
            await _employeeRepository.DeleteAsync(employee);
        }

        public async Task<List<EmployeeTimeOffDto>> GetTimeOffsAsync(int businessId, int employeeId, DateOnly? from = null)
        {
            await GetOwnedAsync(businessId, employeeId);
            var start = from ?? _clock.Today;
            var list = await _timeOffRepository.Query().AsNoTracking()
                .Where(o => o.EmployeeId == employeeId && o.Date >= start)
                .ToListAsync();
            // TimeOnly sıralaması her sağlayıcıda SQL'e çevrilmediği için bellekte sıralanır.
            return list.OrderBy(o => o.Date).ThenBy(o => o.StartHour).Select(o => o.ToDto()).ToList();
        }

        public async Task<EmployeeTimeOffDto> AddTimeOffAsync(int businessId, int employeeId, SaveEmployeeTimeOffRequest request)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);

            if (request.StartHour >= request.EndHour)
                throw new BusinessRuleException("Başlangıç saati bitiş saatinden önce olmalıdır.");
            if (request.Date.ToDateTime(request.EndHour) <= _clock.Now)
                throw new BusinessRuleException("Geçmiş bir zaman için izin eklenemez.");

            var sameDay = await _timeOffRepository.Query().AsNoTracking()
                .Where(o => o.EmployeeId == employeeId && o.Date == request.Date)
                .ToListAsync();
            if (sameDay.Any(o => o.Overlaps(request.StartHour, request.EndHour)))
                throw new ConflictException("Bu aralıkla çakışan bir izin zaten var.");

            // Verilmiş randevular sessizce karşılıksız kalmasın: önce onlar çözülmeli.
            var appointments = await _appointmentRepository.Query().AsNoTracking()
                .Where(a => a.EmployeeId == employeeId
                            && a.AppointmentDate == request.Date
                            && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved))
                .ToListAsync();
            var clashing = appointments.Count(a => a.Overlaps(request.StartHour, request.EndHour));
            if (clashing > 0)
                throw new ConflictException(
                    $"{employee.FullName} için bu aralıkta {clashing} randevu var. Önce bu randevuları iptal edin ya da başka bir saat aralığı seçin.");

            var timeOff = new EmployeeTimeOff
            {
                EmployeeId = employeeId,
                Date = request.Date,
                StartHour = request.StartHour,
                EndHour = request.EndHour,
                Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
            };
            await _timeOffRepository.AddAsync(timeOff);
            return timeOff.ToDto();
        }

        public async Task DeleteTimeOffAsync(int businessId, int employeeId, int timeOffId)
        {
            await GetOwnedAsync(businessId, employeeId);
            var timeOff = await _timeOffRepository.Query().FirstOrDefaultAsync(o => o.No == timeOffId && o.EmployeeId == employeeId)
                ?? throw new NotFoundException("İzin kaydı bulunamadı.");
            await _timeOffRepository.DeleteAsync(timeOff);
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

        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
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

        public async Task<CustomerDto> SetAnnouncementsEnabledAsync(int id, bool enabled)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Müşteri bulunamadı (No: {id}).");
            customer.AnnouncementsEnabled = enabled;
            await _customerRepository.UpdateAsync(customer);
            return customer.ToDto();
        }
    }
}
