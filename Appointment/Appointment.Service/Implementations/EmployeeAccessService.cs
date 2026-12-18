using System.Security.Cryptography;
using System.Text;
using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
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
    /// Çalışanın uygulamaya girişi. İşletme bir davet kodu üretir; çalışan kodla kendi e-posta ve şifresini belirler.
    /// Kod e-postaya bağlı değildir, işletme istediği yoldan (ör. WhatsApp) iletir.
    /// </summary>
    public class EmployeeAccessService : IEmployeeAccessService
    {
        public const int InviteDays = 7;
        private const int CodeLength = 8;
        // Karıştırılan karakterler (0/O, 1/I/L) yok. 31^8 olasılık: kod deneme-yanılmayla bulunamaz.
        private const string CodeAlphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

        private readonly IRepository<Employee> _employees;
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<BusinessAppointment> _appointments;
        private readonly IRepository<PushDevice> _devices;
        private readonly TimeProvider _timeProvider;

        public EmployeeAccessService(
            IRepository<Employee> employees,
            IRepository<Business> businesses,
            IRepository<BusinessAppointment> appointments,
            IRepository<PushDevice> devices,
            TimeProvider timeProvider)
        {
            _employees = employees;
            _businesses = businesses;
            _appointments = appointments;
            _devices = devices;
            _timeProvider = timeProvider;
        }

        public async Task<EmployeeInviteDto> InviteAsync(int businessId, int employeeId)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);
            if (employee.HasAccess)
                throw new ConflictException("Bu çalışan zaten uygulamaya giriyor. Yeniden davet etmek için önce erişimini kapatın.");

            var code = RandomNumberGenerator.GetString(CodeAlphabet, CodeLength);
            employee.InviteCodeHash = HashCode(code);
            employee.InviteExpiresAt = _timeProvider.GetUtcNow().UtcDateTime.AddDays(InviteDays);
            await _employees.UpdateAsync(employee);
            return new EmployeeInviteDto
            {
                Code = $"{code[..4]}-{code[4..]}",
                ExpiresAt = DateTime.SpecifyKind(employee.InviteExpiresAt.Value, DateTimeKind.Utc)
            };
        }

        public async Task RevokeAsync(int businessId, int employeeId)
        {
            var employee = await GetOwnedAsync(businessId, employeeId);
            employee.ClearAccess();
            await _employees.UpdateAsync(employee);
            _devices.RemoveRange(await _devices.Query().Where(d => d.EmployeeId == employeeId).ToListAsync());
            await _devices.SaveChangesAsync();
        }

        public async Task<AuthUserDto> ActivateAsync(ActivateEmployeeRequest request)
        {
            var hash = HashCode(request.Code);
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var employee = await _employees.Query().FirstOrDefaultAsync(e => e.InviteCodeHash == hash);
            if (employee == null || employee.InviteExpiresAt <= now || !await _businesses.AnyAsync(b => b.No == employee.BusinessId))
                throw new BusinessRuleException("Davet kodu hatalı veya süresi dolmuş. İşletmenizden yeni bir kod isteyin.");

            var email = request.Email.Trim().ToLowerInvariant();
            if (await _employees.AnyAsync(e => e.LoginEmail == email))
                throw new ConflictException("Bu e-posta başka bir çalışan hesabında kullanılıyor. Başka bir e-posta yazın.");

            employee.ClearAccess();
            employee.LoginEmail = email;
            employee.PasswordHash = PasswordService.Hash(request.Password);
            await _employees.UpdateAsync(employee);
            return ToUser(employee);
        }

        public async Task<bool> IsActiveAsync(int employeeId) =>
            await _employees.Query().AnyAsync(e => e.No == employeeId && e.PasswordHash != null && _businesses.Query().Any(b => b.No == e.BusinessId));

        public async Task<EmployeeProfileDto> GetProfileAsync(int employeeId)
        {
            var employee = await GetAsync(employeeId);
            var business = await _businesses.GetByIdAsync(employee.BusinessId) ?? throw new NotFoundException("İşletme bulunamadı.");
            return new EmployeeProfileDto
            {
                No = employee.No,
                FullName = employee.FullName,
                Email = employee.LoginEmail ?? string.Empty,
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

        internal static AuthUserDto ToUser(Employee e) =>
            new() { Id = e.No, Role = UserRoles.Employee, Name = e.FullName, Email = e.LoginEmail ?? string.Empty, CanSwitchRole = false };

        private async Task<Employee> GetAsync(int employeeId) =>
            await _employees.Query().AsNoTracking().Include(e => e.EmployeePermission).FirstOrDefaultAsync(e => e.No == employeeId)
            ?? throw new NotFoundException("Çalışan bulunamadı.");

        private async Task<Employee> GetOwnedAsync(int businessId, int employeeId) =>
            await _employees.Query().FirstOrDefaultAsync(e => e.No == employeeId && e.BusinessId == businessId)
            ?? throw new NotFoundException("Çalışan bulunamadı.");

        /// <summary>Büyük/küçük harf, boşluk ve tire fark etmez.</summary>
        private static string HashCode(string code)
        {
            var normalized = new string(code.ToUpperInvariant().Where(char.IsAsciiLetterOrDigit).ToArray());
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
        }
    }
}
