using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<BusinessSector> _sectors;
        private readonly IRepository<Customer> _customers;

        public AuthService(IRepository<Business> businesses, IRepository<BusinessSector> sectors, IRepository<Customer> customers)
        {
            _businesses = businesses;
            _sectors = sectors;
            _customers = customers;
        }

        public async Task<AuthUserDto> RegisterBusinessAsync(RegisterBusinessRequest request)
        {
            var mail = NormalizeEmail(request.Mail);
            if (await _businesses.Query().IgnoreQueryFilters().AnyAsync(b => b.Mail == mail))
                throw new ConflictException("Bu e-posta ile kayıtlı bir işletme zaten var.");
            if (!await _sectors.AnyAsync(s => s.No == request.BusinessSectorId))
                throw new BusinessRuleException("Geçersiz sektör.");

            var business = new Business
            {
                Name = request.Name.Trim(),
                BusinessSectorId = request.BusinessSectorId,
                Mail = mail,
                PhoneCountryCode = string.IsNullOrWhiteSpace(request.PhoneCountryCode) ? "+90" : request.PhoneCountryCode,
                PhoneNumber = request.PhoneNumber.Trim(),
                AuthorisedName = request.AuthorisedName.Trim(),
                PasswordHash = PasswordService.Hash(request.Password),
                BusinessInfo = new BusinessInfo { City = request.City },
                WorkHours = DefaultWorkHours()
            };
            await _businesses.AddAsync(business);

            return new AuthUserDto { Id = business.No, Role = UserRoles.Business, Name = business.Name, Email = business.Mail };
        }

        public async Task<AuthUserDto> RegisterCustomerAsync(RegisterCustomerRequest request)
        {
            var email = NormalizeEmail(request.Email);
            if (await _customers.AnyAsync(c => c.Email == email))
                throw new ConflictException("Bu e-posta ile kayıtlı bir kullanıcı zaten var.");

            var customer = new Customer
            {
                Name = request.Name.Trim(),
                Email = email,
                MobileNo = request.MobileNo.Trim(),
                PasswordHash = PasswordService.Hash(request.Password)
            };
            await _customers.AddAsync(customer);

            return new AuthUserDto { Id = customer.No, Role = UserRoles.Customer, Name = customer.Name, Email = customer.Email };
        }

        public async Task<AuthUserDto> LoginAsync(LoginRequest request)
        {
            var email = NormalizeEmail(request.Email);

            if (string.Equals(request.Role, UserRoles.Business, StringComparison.OrdinalIgnoreCase))
            {
                var business = await _businesses.Query().FirstOrDefaultAsync(b => b.Mail == email);
                if (business == null || !PasswordService.Verify(business.PasswordHash, request.Password))
                    throw new InvalidCredentialsException();
                return new AuthUserDto { Id = business.No, Role = UserRoles.Business, Name = business.Name, Email = business.Mail };
            }

            if (string.Equals(request.Role, UserRoles.Customer, StringComparison.OrdinalIgnoreCase))
            {
                var customer = await _customers.Query().FirstOrDefaultAsync(c => c.Email == email);
                if (customer == null || !PasswordService.Verify(customer.PasswordHash, request.Password))
                    throw new InvalidCredentialsException();
                return new AuthUserDto { Id = customer.No, Role = UserRoles.Customer, Name = customer.Name, Email = customer.Email };
            }

            throw new BusinessRuleException("Rol 'Business' veya 'Customer' olmalıdır.");
        }

        public async Task ChangePasswordAsync(string role, int userId, ChangePasswordRequest request)
        {
            if (role == UserRoles.Business)
            {
                var business = await _businesses.GetByIdAsync(userId) ?? throw new NotFoundException("İşletme bulunamadı.");
                if (!PasswordService.Verify(business.PasswordHash, request.CurrentPassword))
                    throw new BusinessRuleException("Mevcut şifre hatalı.");
                business.PasswordHash = PasswordService.Hash(request.NewPassword);
                await _businesses.UpdateAsync(business);
                return;
            }

            var customer = await _customers.GetByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            if (!PasswordService.Verify(customer.PasswordHash, request.CurrentPassword))
                throw new BusinessRuleException("Mevcut şifre hatalı.");
            customer.PasswordHash = PasswordService.Hash(request.NewPassword);
            await _customers.UpdateAsync(customer);
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        /// <summary>Pazartesi–Cumartesi 09:00–18:00 açık, Pazar kapalı.</summary>
        public static List<BusinessWorkDateHour> DefaultWorkHours() =>
            Enum.GetValues<DayOfWeek>().Select(day => new BusinessWorkDateHour
            {
                DayOfWeek = day,
                StartHour = new TimeOnly(9, 0),
                EndHour = new TimeOnly(18, 0),
                IsActive = day != DayOfWeek.Sunday
            }).ToList();
    }
}
