using Appointment.Core.Aggregates.Appointment;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IRepository<BusinessAppointment> _appointmentRepository;
        private readonly AvailabilityService _availability;
        private readonly IAppClock _clock;

        public AppointmentService(IRepository<BusinessAppointment> appointmentRepository, AvailabilityService availability, IAppClock clock)
        {
            _appointmentRepository = appointmentRepository;
            _availability = availability;
            _clock = clock;
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(int customerId, CreateAppointmentRequest request)
        {
            var (service, employeeId) = await _availability.ReserveAsync(
                request.BusinessId, request.BusinessServiceId, request.AppointmentDate, request.StartHour, request.EmployeeId);

            var appointment = new BusinessAppointment
            {
                BusinessId = request.BusinessId,
                BusinessServiceId = service.No,
                EmployeeId = employeeId,
                CustomerId = customerId,
                AppointmentDate = request.AppointmentDate,
                StartHour = request.StartHour,
                EndHour = request.StartHour.Add(TimeSpan.FromMinutes(service.Duration)),
                Price = service.Price,
                Notes = request.Notes,
                Status = AppointmentStatus.Pending
            };
            await _appointmentRepository.AddAsync(appointment);
            return await GetAppointmentAsync(appointment.No);
        }

        public async Task<List<AppointmentDto>> GetCustomerAppointmentsAsync(int customerId)
        {
            var list = await WithDetails().AsNoTracking()
                .Where(a => a.CustomerId == customerId)
                .OrderByDescending(a => a.AppointmentDate).ThenByDescending(a => a.StartHour)
                .ToListAsync();
            return list.Select(a => a.ToDto()).ToList();
        }

        public async Task<List<AppointmentDto>> GetBusinessAppointmentsAsync(int businessId, AppointmentQuery query)
        {
            var q = WithDetails().AsNoTracking().Where(a => a.BusinessId == businessId);
            if (query.From.HasValue) q = q.Where(a => a.AppointmentDate >= query.From.Value);
            if (query.To.HasValue) q = q.Where(a => a.AppointmentDate <= query.To.Value);
            if (query.Status.HasValue) q = q.Where(a => a.Status == query.Status.Value);
            if (query.EmployeeId.HasValue) q = q.Where(a => a.EmployeeId == query.EmployeeId.Value);

            var list = await q.OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartHour).ToListAsync();
            return list.Select(a => a.ToDto()).ToList();
        }

        public async Task<AppointmentDto> GetAppointmentAsync(int id)
        {
            var appointment = await WithDetails().AsNoTracking().FirstOrDefaultAsync(a => a.No == id)
                ?? throw new NotFoundException($"Randevu bulunamadı (No: {id}).");
            return appointment.ToDto();
        }

        public async Task<AppointmentDto> CancelByCustomerAsync(int customerId, int appointmentId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId)
                ?? throw new NotFoundException($"Randevu bulunamadı (No: {appointmentId}).");
            if (appointment.CustomerId != customerId)
                throw new ForbiddenException("Bu randevu size ait değil.");
            if (!appointment.IsActive)
                throw new BusinessRuleException("Yalnızca bekleyen veya onaylanmış randevular iptal edilebilir.");
            if (appointment.AppointmentDate.ToDateTime(appointment.StartHour) <= _clock.Now)
                throw new BusinessRuleException("Geçmiş randevular iptal edilemez.");

            appointment.Status = AppointmentStatus.Cancelled;
            await _appointmentRepository.UpdateAsync(appointment);
            return await GetAppointmentAsync(appointmentId);
        }

        public async Task<AppointmentDto> ChangeStatusByBusinessAsync(int businessId, int appointmentId, AppointmentStatus newStatus)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId)
                ?? throw new NotFoundException($"Randevu bulunamadı (No: {appointmentId}).");
            if (appointment.BusinessId != businessId)
                throw new ForbiddenException("Bu randevu işletmenize ait değil.");

            var allowed = (appointment.Status, newStatus) switch
            {
                (AppointmentStatus.Pending, AppointmentStatus.Approved) => true,
                (AppointmentStatus.Pending, AppointmentStatus.Cancelled) => true,
                (AppointmentStatus.Approved, AppointmentStatus.Cancelled) => true,
                (AppointmentStatus.Pending, AppointmentStatus.Completed) => true,
                (AppointmentStatus.Approved, AppointmentStatus.Completed) => true,
                _ => false
            };
            if (!allowed)
                throw new BusinessRuleException($"Randevu durumu {appointment.Status} iken {newStatus} yapılamaz.");

            appointment.Status = newStatus;
            await _appointmentRepository.UpdateAsync(appointment);
            return await GetAppointmentAsync(appointmentId);
        }

        private IQueryable<BusinessAppointment> WithDetails() =>
            _appointmentRepository.Query()
                .IgnoreQueryFilters() // Silinmiş hizmet/çalışan olsa da geçmiş randevular görünsün.
                .Include(a => a.Business)
                .Include(a => a.Employee)
                .Include(a => a.Customer)
                .Include(a => a.BusinessService);
    }
}
