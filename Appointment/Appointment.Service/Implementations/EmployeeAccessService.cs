using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    /// <summary>
    /// Ekibe katılma: işletme kişiyi e-postasıyla davet eder, kişi kendi hesabıyla uygulamada onaylar.
    /// Onaydan sonra çalışan kaydı o hesaba bağlanır ve hesap "çalışan modu"na geçebilir. Ayrı çalışan hesabı yoktur.
    /// </summary>
    public class EmployeeAccessService : IEmployeeAccessService
    {
        public const int InviteDays = 7;
        private const string InviteNotFound = "Davet bulunamadı ya da süresi dolmuş. İşletmeden yeniden davet göndermesini isteyin.";

        private readonly IRepository<Employee> _employees;
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<BusinessAppointment> _appointments;
        private readonly INotificationService _notifications;
        private readonly TimeProvider _timeProvider;

        public EmployeeAccessService(
            IRepository<Employee> employees,
            IRepository<Business> businesses,
            IRepository<Customer> customers,
            IRepository<BusinessAppointment> appointments,
            INotificationService notifications,
            TimeProvider timeProvider)
        {
            _employees = employees;
            _businesses = businesses;
            _customers = customers;
            _appointments = appointments;
            _notifications = notifications;
            _timeProvider = timeProvider;
        }

        private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

        public async Task EnsureCanInviteAsync(int businessId, string email, int? employeeId = null)
        {
            email = Normalize(email);
            if (await _employees.AnyAsync(e => e.BusinessId == businessId && e.No != employeeId && e.InviteEmail == email))
                throw new ConflictException("Bu e-posta ekibinizde zaten var ya da davet edilmiş.");
        }

        public async Task InviteAsync(int businessId, int employeeId, string email)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);
            if (employee.CustomerId != null)
                throw new ConflictException("Bu çalışan zaten bir hesaba bağlı.");
            email = Normalize(email);
            await EnsureCanInviteAsync(businessId, email, employeeId);

            var business = await _businesses.GetByIdAsync(businessId) ?? throw new NotFoundException("İşletme bulunamadı.");
            var account = await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Email == email);
            employee.InviteEmail = email;

            // İşletme sahibi kendini ekibe eklerken onay beklenmez.
            if (account?.LinkedBusinessId == businessId)
            {
                employee.CustomerId = account.No;
                employee.Status = EmployeeStatus.Active;
                employee.InviteExpiresAt = null;
                await _employees.UpdateAsync(employee);
                return;
            }

            employee.InviteExpiresAt = UtcNow.AddDays(InviteDays);
            await _employees.UpdateAsync(employee);
            // Hesap yoksa kişi bu e-postayla kayıt olduğunda bildirilir (NotifyPendingInvitesAsync).
            if (account != null) await _notifications.NotifyAsync(InviteNotification(account.No, business));
        }

        public async Task RevokeAsync(int businessId, int employeeId)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);
            employee.ClearAccess();
            // Daveti hiç kabul etmemiş kayıt ekipte değildir; davet iptal edilince kayıt da kalkar.
            if (employee.Status == EmployeeStatus.Invited) await _employees.DeleteAsync(employee);
            else await _employees.UpdateAsync(employee);
        }

        public async Task<List<EmployeeInvitationDto>> GetInvitesAsync(int accountId)
        {
            var email = await EmailOfAsync(accountId);
            var now = UtcNow;
            var invites = await (
                from e in _employees.Query().AsNoTracking()
                join b in _businesses.Query() on e.BusinessId equals b.No
                where e.CustomerId == null && e.InviteEmail == email && e.InviteExpiresAt > now
                orderby e.No descending
                select new { e.No, e.FirstName, e.LastName, e.InviteExpiresAt, BusinessId = b.No, BusinessName = b.Name }).ToListAsync();
            return invites.Select(i => new EmployeeInvitationDto
            {
                Id = i.No,
                BusinessId = i.BusinessId,
                BusinessName = i.BusinessName,
                FullName = $"{i.FirstName} {i.LastName}".Trim(),
                ExpiresAt = DateTime.SpecifyKind(i.InviteExpiresAt!.Value, DateTimeKind.Utc)
            }).ToList();
        }

        public async Task<int> AcceptInviteAsync(int accountId, int employeeId)
        {
            var (employee, account) = await GetInviteAsync(accountId, employeeId);
            if (await _employees.AnyAsync(e => e.BusinessId == employee.BusinessId && e.CustomerId == accountId))
                throw new ConflictException("Bu işletmenin ekibinde zaten varsınız.");

            employee.CustomerId = accountId;
            employee.Status = EmployeeStatus.Active;
            employee.InviteExpiresAt = null;
            await _employees.UpdateAsync(employee);
            await NotifyBusinessAsync(employee.BusinessId, "Davet kabul edildi", $"{account.Name} ({account.Email}) ekibinize katıldı.");
            return employee.No;
        }

        public async Task DeclineInviteAsync(int accountId, int employeeId)
        {
            var (employee, account) = await GetInviteAsync(accountId, employeeId);
            employee.ClearAccess();
            if (employee.Status == EmployeeStatus.Invited) await _employees.DeleteAsync(employee);
            else await _employees.UpdateAsync(employee);
            await NotifyBusinessAsync(employee.BusinessId, "Davet reddedildi", $"{account.Name} ({account.Email}) ekip davetinizi reddetti.");
        }

        public async Task LeaveAsync(int employeeId)
        {
            var employee = await _employees.Query().FirstOrDefaultAsync(e => e.No == employeeId)
                ?? throw new NotFoundException("Çalışan bulunamadı.");
            employee.ClearAccess();
            await _employees.DeleteAsync(employee);
            await NotifyBusinessAsync(employee.BusinessId, "Çalışan ayrıldı", $"{employee.FullName} işletmenizden ayrıldı ve ekip listenizden çıkarıldı.");
        }

        public async Task NotifyPendingInvitesAsync(int accountId)
        {
            var email = await EmailOfAsync(accountId);
            var now = UtcNow;
            var businesses = await (
                from e in _employees.Query().AsNoTracking()
                join b in _businesses.Query().AsNoTracking() on e.BusinessId equals b.No
                where e.CustomerId == null && e.InviteEmail == email && e.InviteExpiresAt > now
                select b).ToListAsync();
            await _notifications.NotifyAsync(businesses.Select(b => InviteNotification(accountId, b)).ToArray());
        }

        public async Task<EmployeeProfileDto> GetProfileAsync(int employeeId)
        {
            var employee = await GetAsync(employeeId);
            var business = await _businesses.GetByIdAsync(employee.BusinessId) ?? throw new NotFoundException("İşletme bulunamadı.");
            return new EmployeeProfileDto
            {
                No = employee.No,
                FullName = employee.FullName,
                Email = employee.InviteEmail ?? string.Empty,
                MobileNo = employee.MobileNo,
                BusinessId = business.No,
                BusinessName = business.Name,
                Permission = employee.ToDto().Permission
            };
        }

        public async Task<int> RequireAsync(int employeeId, Func<EmployeePermissionDto, bool> permission)
        {
            var employee = await GetAsync(employeeId);
            if (!permission(employee.ToDto().Permission))
                throw new ForbiddenException("Bunun için yetkiniz yok. İşletmenizden yetki isteyebilirsiniz.");
            return employee.BusinessId;
        }

        public async Task<(int BusinessId, int? EmployeeId)> GetScopeAsync(int employeeId)
        {
            var employee = await GetAsync(employeeId);
            return (employee.BusinessId, employee.EmployeePermission?.AppointmentsSee == true ? null : employeeId);
        }

        public async Task<int> RequireOwnAppointmentAsync(int employeeId, int appointmentId)
        {
            var businessId = await RequireAsync(employeeId, p => p.AppointmentsManage);
            if (!await _appointments.AnyAsync(a => a.No == appointmentId && a.BusinessId == businessId && a.EmployeeId == employeeId))
                throw new ForbiddenException("Yalnızca kendi randevularınızda işlem yapabilirsiniz.");
            return businessId;
        }

        private async Task<Employee> GetAsync(int employeeId) =>
            await _employees.Query().AsNoTracking().Include(e => e.EmployeePermission).FirstOrDefaultAsync(e => e.No == employeeId)
            ?? throw new NotFoundException("Çalışan bulunamadı.");

        private async Task<Employee> GetOwnedAsync(int businessId, int employeeId) =>
            await _employees.Query().FirstOrDefaultAsync(e => e.No == employeeId && e.BusinessId == businessId)
            ?? throw new NotFoundException("Çalışan bulunamadı.");

        /// <summary>Bu hesabın e-postasına gelmiş, süresi dolmamış davet.</summary>
        private async Task<(Employee Employee, Customer Account)> GetInviteAsync(int accountId, int employeeId)
        {
            var account = await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.No == accountId)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            var now = UtcNow;
            var employee = await _employees.Query().FirstOrDefaultAsync(e =>
                e.No == employeeId && e.CustomerId == null && e.InviteEmail == account.Email && e.InviteExpiresAt > now
                && _businesses.Query().Any(b => b.No == e.BusinessId))
                ?? throw new BusinessRuleException(InviteNotFound);
            return (employee, account);
        }

        private async Task<string> EmailOfAsync(int accountId) =>
            await _customers.Query().Where(c => c.No == accountId).Select(c => c.Email).FirstOrDefaultAsync()
            ?? throw new NotFoundException("Kullanıcı bulunamadı.");

        private static UserNotification InviteNotification(int accountId, Business business) => new()
        {
            Role = UserRoles.Customer,
            UserId = accountId,
            Type = NotificationType.EmployeeInvite,
            Title = "Ekip daveti",
            Body = $"{business.Name} sizi ekibine davet ediyor. Kabul etmek ya da reddetmek için dokunun.",
            BusinessId = business.No
        };

        private Task NotifyBusinessAsync(int businessId, string title, string body) =>
            _notifications.NotifyAsync(new UserNotification
            {
                Role = UserRoles.Business, UserId = businessId, Type = NotificationType.General, Title = title, Body = body
            });

        private static string Normalize(string email) => email.Trim().ToLowerInvariant();
    }
}
