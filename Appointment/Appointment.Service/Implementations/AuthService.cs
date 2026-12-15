using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Appointment.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<BusinessSector> _sectors;
        private readonly IRepository<Customer> _customers;
        private readonly ExternalAuthOptions _externalAuth;

        public AuthService(IRepository<Business> businesses, IRepository<BusinessSector> sectors, IRepository<Customer> customers, IOptions<ExternalAuthOptions> externalAuth)
        {
            _businesses = businesses;
            _sectors = sectors;
            _customers = customers;
            _externalAuth = externalAuth.Value;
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
                PhoneCountryCode = NormalizeCountryCode(request.PhoneCountryCode),
                PhoneNumber = request.PhoneNumber.Trim(),
                AuthorisedName = request.AuthorisedName.Trim(),
                PasswordHash = PasswordService.Hash(request.Password),
                BusinessInfo = new BusinessInfo { City = request.City },
                WorkHours = DefaultWorkHours()
            };
            await _businesses.AddAsync(business);

            return ToUser(business);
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
                PhoneCountryCode = NormalizeCountryCode(request.PhoneCountryCode),
                MobileNo = request.MobileNo.Trim(),
                PasswordHash = PasswordService.Hash(request.Password)
            };
            await _customers.AddAsync(customer);

            return ToUser(customer);
        }

        public async Task<AuthUserDto> LoginAsync(LoginRequest request)
        {
            var email = NormalizeEmail(request.Email);

            if (string.Equals(request.Role, UserRoles.Business, StringComparison.OrdinalIgnoreCase))
            {
                var business = await _businesses.Query().FirstOrDefaultAsync(b => b.Mail == email);
                if (business == null || !PasswordService.Verify(business.PasswordHash, request.Password))
                    throw new InvalidCredentialsException();
                return ToUser(business);
            }

            if (string.Equals(request.Role, UserRoles.Customer, StringComparison.OrdinalIgnoreCase))
            {
                var customer = await _customers.Query().FirstOrDefaultAsync(c => c.Email == email);
                if (customer == null || !PasswordService.Verify(customer.PasswordHash, request.Password))
                    throw new InvalidCredentialsException();
                return ToUser(customer);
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
                var profile = await _customers.Query().FirstOrDefaultAsync(c => c.LinkedBusinessId == business.No);
                if (profile != null)
                {
                    profile.PasswordHash = business.PasswordHash;
                    await _customers.UpdateAsync(profile);
                }
                return;
            }

            var customer = await _customers.GetByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            if (!PasswordService.Verify(customer.PasswordHash, request.CurrentPassword))
                throw new BusinessRuleException("Mevcut şifre hatalı.");
            customer.PasswordHash = PasswordService.Hash(request.NewPassword);
            await _customers.UpdateAsync(customer);
            if (customer.LinkedBusinessId != null)
            {
                var linked = await _businesses.GetByIdAsync(customer.LinkedBusinessId.Value);
                if (linked != null)
                {
                    linked.PasswordHash = customer.PasswordHash;
                    await _businesses.UpdateAsync(linked);
                }
            }
        }

        public async Task<AuthUserDto> SwitchRoleAsync(string currentRole, int userId)
        {
            if (currentRole == UserRoles.Business)
            {
                var business = await _businesses.GetByIdAsync(userId) ?? throw new NotFoundException("İşletme bulunamadı.");
                var profile = await _customers.Query().FirstOrDefaultAsync(c => c.LinkedBusinessId == business.No);
                if (profile == null)
                {
                    // E-postalar doğrulanmadığı için aynı e-postalı bağımsız bir müşteri hesabı otomatik bağlanmaz.
                    if (await _customers.AnyAsync(c => c.Email == business.Mail))
                        throw new ConflictException("Bu e-posta ile ayrı bir müşteri hesabı zaten var. Müşteri olarak o hesapla giriş yapabilirsiniz.");

                    profile = new Customer
                    {
                        Name = business.AuthorisedName,
                        Email = business.Mail,
                        PhoneCountryCode = business.PhoneCountryCode,
                        MobileNo = business.PhoneNumber,
                        // İşletme şifresiyle aynı hash: müşteri girişinden de aynı şifreyle girilebilir.
                        PasswordHash = business.PasswordHash,
                        LinkedBusinessId = business.No
                    };
                    await _customers.AddAsync(profile);
                }
                return ToUser(profile);
            }

            var customer = await _customers.GetByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            if (customer.LinkedBusinessId == null)
                throw new BusinessRuleException("Bu hesaba bağlı bir işletme yok.");
            var linked = await _businesses.GetByIdAsync(customer.LinkedBusinessId.Value)
                ?? throw new NotFoundException("Bağlı işletme bulunamadı.");
            return ToUser(linked);
        }

        public List<ExternalProviderDto> GetExternalProviders() => new()
        {
            new() { Provider = ExternalProviders.Google, Enabled = false },
            new() { Provider = ExternalProviders.Facebook, Enabled = false },
            new() { Provider = ExternalProviders.Apple, Enabled = false }
        };

        public Task<AuthUserDto> ExternalLoginAsync(ExternalLoginRequest request)
        {
            var provider = ExternalProviders.All.FirstOrDefault(p => p.Equals(request.Provider, StringComparison.OrdinalIgnoreCase))
                ?? throw new BusinessRuleException("Sağlayıcı 'Google', 'Facebook' veya 'Apple' olmalıdır.");

            var options = provider switch
            {
                ExternalProviders.Google => _externalAuth.Google,
                ExternalProviders.Facebook => _externalAuth.Facebook,
                _ => _externalAuth.Apple
            };
            if (string.IsNullOrWhiteSpace(options.ClientId))
                throw new NotConfiguredException($"{provider} ile giriş henüz etkin değil.");

            // TODO: Anahtarlar tanımlandığında burada sağlayıcının token'ı doğrulanacak
            // (Google/Apple: id_token imza + aud kontrolü, Facebook: debug_token),
            // ardından ExternalLogin kaydı üzerinden kullanıcı bulunacak / oluşturulacak.
            throw new NotConfiguredException($"{provider} ile giriş henüz etkin değil.");
        }

        private static AuthUserDto ToUser(Business b) =>
            new() { Id = b.No, Role = UserRoles.Business, Name = b.Name, Email = b.Mail, CanSwitchRole = true };

        private static AuthUserDto ToUser(Customer c) =>
            new() { Id = c.No, Role = UserRoles.Customer, Name = c.Name, Email = c.Email, CanSwitchRole = c.LinkedBusinessId != null };

        private static string NormalizeCountryCode(string? code)
        {
            var digits = new string((code ?? string.Empty).Where(char.IsDigit).ToArray());
            return digits.Length == 0 ? "+90" : "+" + digits;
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
