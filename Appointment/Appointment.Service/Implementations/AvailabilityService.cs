using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Employee;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Appointment.Service.Implementations
{
    /// <summary>
    /// Bir hizmet için belirli bir gündeki müsait saatleri hesaplar.
    /// Kurallar:
    ///  - İşletmenin o günkü çalışma saati içinde, hizmet süresi kadar boş aralık olmalı.
    ///  - İşletmenin çalışanı yoksa işletme aynı anda tek randevu alır.
    ///  - Çalışan varsa hizmeti verebilen en az bir çalışan o aralıkta boş olmalı
    ///    (çalışan seçildiyse yalnızca o çalışan kontrol edilir).
    ///  - Çalışanın izin (off) saatleriyle çakışan aralıklarda o çalışan müsait sayılmaz.
    ///  - Geçmiş tarih/saatler ve MaxAdvanceDays'ten ilerideki günler listelenmez.
    /// </summary>
    public class AvailabilityService : IAvailabilityService
    {
        private readonly IRepository<BusinessService> _serviceRepository;
        private readonly IRepository<BusinessWorkDateHour> _workHourRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<BusinessAppointment> _appointmentRepository;
        private readonly IRepository<EmployeeTimeOff> _timeOffRepository;
        private readonly IAppClock _clock;
        private readonly AppointmentOptions _options;

        public AvailabilityService(
            IRepository<BusinessService> serviceRepository,
            IRepository<BusinessWorkDateHour> workHourRepository,
            IRepository<Employee> employeeRepository,
            IRepository<BusinessAppointment> appointmentRepository,
            IRepository<EmployeeTimeOff> timeOffRepository,
            IAppClock clock,
            IOptions<AppointmentOptions> options)
        {
            _serviceRepository = serviceRepository;
            _workHourRepository = workHourRepository;
            _employeeRepository = employeeRepository;
            _appointmentRepository = appointmentRepository;
            _timeOffRepository = timeOffRepository;
            _clock = clock;
            _options = options.Value;
        }

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(int businessId, int serviceId, DateOnly date, int? employeeId)
        {
            var plan = await BuildPlanAsync(businessId, serviceId, date, employeeId);
            return plan.Slots.Select(s => new AvailableSlotDto { StartHour = s.Start, EndHour = s.End }).ToList();
        }

        /// <summary>
        /// İstenen saatin müsait olup olmadığını kontrol eder ve randevuya atanacak çalışanı döner
        /// (işletmenin çalışanı yoksa null).
        /// </summary>
        internal async Task<(BusinessService Service, int? EmployeeId)> ReserveAsync(int businessId, int serviceId, DateOnly date, TimeOnly start, int? employeeId)
        {
            // Müsaitlik listesinde zaten yoklar; burada nedenini açıkça söylemek için ayrıca kontrol edilir.
            if (date.ToDateTime(start) <= _clock.Now)
                throw new BusinessRuleException("Geçmiş bir tarih veya saate randevu alınamaz.");
            if (date > LastBookableDate)
                throw new BusinessRuleException($"En fazla {MaxAdvanceDays} gün sonrasına randevu alınabilir.");

            var plan = await BuildPlanAsync(businessId, serviceId, date, employeeId);
            var slot = plan.Slots.FirstOrDefault(s => s.Start == start);
            if (slot == default)
                throw new ConflictException("Seçilen saat artık müsait değil. Lütfen başka bir saat seçin.");
            return (plan.Service, slot.EmployeeId);
        }

        private async Task<SlotPlan> BuildPlanAsync(int businessId, int serviceId, DateOnly date, int? employeeId)
        {
            var service = await _serviceRepository.Query().AsNoTracking()
                .FirstOrDefaultAsync(s => s.No == serviceId && s.BusinessId == businessId)
                ?? throw new NotFoundException("Hizmet bulunamadı.");

            var plan = new SlotPlan(service);
            var today = _clock.Today;
            if (date < today || date > LastBookableDate) return plan;

            var workHour = await _workHourRepository.Query().AsNoTracking()
                .FirstOrDefaultAsync(w => w.BusinessId == businessId && w.DayOfWeek == date.DayOfWeek);
            if (workHour is not { IsActive: true }) return plan;

            // Hizmeti verebilecek çalışanlar. null => işletmenin hiç çalışanı yok (tek kapasite).
            var employees = await _employeeRepository.Query().AsNoTracking()
                .Include(e => e.EmployeesServices)
                .Where(e => e.BusinessId == businessId && e.Status == EmployeeStatus.Active)
                .ToListAsync();

            List<int>? candidates = null;
            if (employeeId.HasValue)
            {
                var employee = employees.FirstOrDefault(e => e.No == employeeId.Value)
                    ?? throw new NotFoundException("Çalışan bulunamadı.");
                if (!CanPerform(employee, serviceId))
                    throw new BusinessRuleException($"{employee.FullName} bu hizmeti vermiyor.");
                candidates = new List<int> { employee.No };
            }
            else if (employees.Count > 0)
            {
                candidates = employees.Where(e => CanPerform(e, serviceId)).Select(e => e.No).ToList();
                if (candidates.Count == 0) return plan;
            }

            var appointments = await _appointmentRepository.Query().AsNoTracking()
                .Where(a => a.BusinessId == businessId
                            && a.AppointmentDate == date
                            && (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved))
                .Select(a => new { a.EmployeeId, a.StartHour, a.EndHour })
                .ToListAsync();

            var timeOffs = candidates == null
                ? new List<EmployeeTimeOff>()
                : await _timeOffRepository.Query().AsNoTracking()
                    .Where(o => o.Date == date && candidates.Contains(o.EmployeeId))
                    .ToListAsync();

            var duration = TimeSpan.FromMinutes(service.Duration);
            var step = TimeSpan.FromMinutes(Math.Max(5, _options.SlotIntervalMinutes));
            var dayEnd = workHour.EndHour.ToTimeSpan();
            var nowTime = date == today ? _clock.Now.TimeOfDay : (TimeSpan?)null;

            for (var t = workHour.StartHour.ToTimeSpan(); t + duration <= dayEnd; t += step)
            {
                if (nowTime.HasValue && t <= nowTime.Value) continue;

                var start = TimeOnly.FromTimeSpan(t);
                var end = TimeOnly.FromTimeSpan(t + duration);
                bool Overlaps(TimeOnly s, TimeOnly e) => s < end && start < e;

                if (candidates == null)
                {
                    if (!appointments.Any(a => Overlaps(a.StartHour, a.EndHour)))
                        plan.Slots.Add((start, end, null));
                    continue;
                }

                // Çalışanı atanmamış eski randevular tüm çalışanları bloklamasın diye yalnızca kendi randevularına bakılır.
                var free = candidates.FirstOrDefault(id =>
                    !appointments.Any(a => a.EmployeeId == id && Overlaps(a.StartHour, a.EndHour))
                    && !timeOffs.Any(o => o.EmployeeId == id && o.Overlaps(start, end)));
                if (free != 0)
                    plan.Slots.Add((start, end, free));
            }

            return plan;
        }

        private int MaxAdvanceDays => Math.Max(1, _options.MaxAdvanceDays);
        private DateOnly LastBookableDate => _clock.Today.AddDays(MaxAdvanceDays);

        private static bool CanPerform(Employee employee, int serviceId) =>
            employee.EmployeesServices.Count == 0 || employee.EmployeesServices.Any(s => s.BusinessServiceId == serviceId);

        private sealed class SlotPlan
        {
            public SlotPlan(BusinessService service) => Service = service;
            public BusinessService Service { get; }
            public List<(TimeOnly Start, TimeOnly End, int? EmployeeId)> Slots { get; } = new();
        }
    }
}
