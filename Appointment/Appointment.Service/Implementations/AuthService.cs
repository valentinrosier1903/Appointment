using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Appointment.Service.Implementations
{
    /// <summary>
    /// Tek hesap, tek giriş. Herkes önce kullanıcıdır (Customer); işletme sahipliği ve çalışanlık
    /// bu hesabın "modlarıdır". Giriş bilgileri yalnızca hesapta tutulur.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<BusinessSector> _sectors;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<Employee> _employees;
        private readonly IRepository<ExternalLogin> _externalLogins;
        private readonly IRepository<PasswordResetCode> _resetCodes;
        private readonly IExternalTokenValidator _tokenValidator;
        private readonly IEmailSender _emailSender;
        private readonly ILocationService _locations;
        private readonly TimeProvider _timeProvider;
        private readonly ExternalAuthOptions _externalAuth;

        private const int ResetCodeMinutes = 15;
        private const int ResetCodeMaxAttempts = 5;
        private static readonly TimeSpan ResetResendInterval = TimeSpan.FromSeconds(60);

        public AuthService(
            IRepository<Business> businesses,
            IRepository<BusinessSector> sectors,
            IRepository<Customer> customers,
            IRepository<Employee> employees,
            IRepository<ExternalLogin> externalLogins,
            IRepository<PasswordResetCode> resetCodes,
            IExternalTokenValidator tokenValidator,
            IEmailSender emailSender,
            ILocationService locations,
            TimeProvider timeProvider,
            IOptions<ExternalAuthOptions> externalAuth)
        {
            _employees = employees;
            _externalLogins = externalLogins;
            _resetCodes = resetCodes;
            _tokenValidator = tokenValidator;
            _emailSender = emailSender;
            _locations = locations;
            _timeProvider = timeProvider;
            _businesses = businesses;
            _sectors = sectors;
            _customers = customers;
            _externalAuth = externalAuth.Value;
        }

        public async Task<AuthUserDto> RegisterBusinessAsync(RegisterBusinessRequest request)
        {
            var mail = NormalizeEmail(request.Mail);
            if (await _customers.AnyAsync(c => c.Email == mail))
                throw new ConflictException("Bu e-posta ile kayıtlı bir hesap zaten var. Giriş yapıp profilinizden işletme hesabı açabilirsiniz.");
            await EnsureBusinessMailFreeAsync(mail);
            await EnsureSectorAsync(request.BusinessSectorId);
            var (city, _) = _locations.Resolve(request.City, null);

            var account = new Customer
            {
                Name = request.AuthorisedName.Trim(),
                Email = mail,
                PhoneCountryCode = PhoneNumbers.NormalizeCountryCode(request.PhoneCountryCode),
                MobileNo = request.PhoneNumber.Trim(),
                PasswordHash = PasswordService.Hash(request.Password)
            };
            await _customers.AddAsync(account);
            await AddBusinessAsync(account, request.Name, request.BusinessSectorId, account.PhoneCountryCode, account.MobileNo, city);
            return await GetUserAsync(account.No);
        }

        public async Task<AuthUserDto> OpenBusinessAsync(int accountId, OpenBusinessRequest request)
        {
            var account = await GetAccountAsync(accountId);
            if (account.LinkedBusinessId != null && await _businesses.AnyAsync(b => b.No == account.LinkedBusinessId))
                throw new ConflictException("Hesabınıza bağlı bir işletme zaten var.");
            await EnsureBusinessMailFreeAsync(account.Email);
            await EnsureSectorAsync(request.BusinessSectorId);
            var (city, _) = _locations.Resolve(request.City, null);

            await AddBusinessAsync(account, request.Name, request.BusinessSectorId,
                PhoneNumbers.NormalizeCountryCode(request.PhoneCountryCode), request.PhoneNumber.Trim(), city);
            return await GetUserAsync(account.No, UserRoles.Business);
        }

        private async Task AddBusinessAsync(Customer account, string name, int sectorId, string countryCode, string phone, string? city)
        {
            var business = new Business
            {
                Name = name.Trim(),
                BusinessSectorId = sectorId,
                Mail = account.Email,
                PhoneCountryCode = countryCode,
                PhoneNumber = phone,
                AuthorisedName = account.Name,
                // İşletmenin ayrı şifresi yoktur; sütun eski veritabanlarında zorunlu olduğu için hesabın hash'i yazılır.
                PasswordHash = account.PasswordHash,
                BusinessInfo = new BusinessInfo { City = city },
                WorkHours = DefaultWorkHours()
            };
            await _businesses.AddAsync(business);
            account.LinkedBusinessId = business.No;
            await _customers.UpdateAsync(account);
        }

        private async Task EnsureBusinessMailFreeAsync(string mail)
        {
            // Silinmiş işletmeler de sayılır: e-posta sütunu onlar dahil tekildir.
            if (await _businesses.Query().IgnoreQueryFilters().AnyAsync(b => b.Mail == mail))
                throw new ConflictException("Bu e-posta ile kayıtlı bir işletme zaten var.");
        }

        private async Task EnsureSectorAsync(int sectorId)
        {
            if (!await _sectors.AnyAsync(s => s.No == sectorId))
                throw new BusinessRuleException("Geçersiz sektör.");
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
                PhoneCountryCode = PhoneNumbers.NormalizeCountryCode(request.PhoneCountryCode),
                MobileNo = request.MobileNo.Trim(),
                PasswordHash = PasswordService.Hash(request.Password)
            };
            await _customers.AddAsync(customer);
            return await GetUserAsync(customer.No);
        }

        public async Task<AuthUserDto> LoginAsync(LoginRequest request)
        {
            var email = NormalizeEmail(request.Email);
            var account = await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Email == email);
            if (account == null || !PasswordService.Verify(account.PasswordHash, request.Password))
                throw new InvalidCredentialsException();
            return await GetUserAsync(account.No);
        }

        public async Task<AuthUserDto> SwitchModeAsync(int accountId, string role, int? id)
        {
            var user = await GetUserAsync(accountId, role, id);
            if (!string.Equals(user.Role, role, StringComparison.OrdinalIgnoreCase) || (id != null && user.Id != id))
                throw new BusinessRuleException("Bu mod hesabınızda yok.");
            return user;
        }

        public async Task<AuthUserDto> GetUserAsync(int accountId, string? role = null, int? id = null)
        {
            var account = await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.No == accountId)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.");

            // Sıra varsayılan modu da belirler: işletmesi → çalıştığı işletmeler → müşteri.
            var modes = new List<AuthModeDto>();
            if (account.LinkedBusinessId != null)
            {
                var business = await _businesses.Query().AsNoTracking()
                    .Where(b => b.No == account.LinkedBusinessId).Select(b => new { b.No, b.Name }).FirstOrDefaultAsync();
                if (business != null) modes.Add(new AuthModeDto { Role = UserRoles.Business, Id = business.No, Name = business.Name });
            }
            var memberships = await (
                from e in _employees.Query().AsNoTracking()
                join b in _businesses.Query() on e.BusinessId equals b.No
                where e.CustomerId == accountId && e.Status == EmployeeStatus.Active
                orderby e.No
                select new { e.No, b.Name }).ToListAsync();
            modes.AddRange(memberships.Select(m => new AuthModeDto { Role = UserRoles.Employee, Id = m.No, Name = m.Name }));
            modes.Add(new AuthModeDto { Role = UserRoles.Customer, Id = account.No, Name = account.Name });

            var mode = (role == null ? null : modes.FirstOrDefault(m =>
                           string.Equals(m.Role, role, StringComparison.OrdinalIgnoreCase) && (id == null || m.Id == id)))
                       ?? modes[0];
            return new AuthUserDto
            {
                AccountId = account.No,
                Id = mode.Id,
                Role = mode.Role,
                // İşletme modunda işletmenin, diğerlerinde kişinin adı.
                Name = mode.Role == UserRoles.Business ? mode.Name : account.Name,
                Email = account.Email,
                Modes = modes
            };
        }

        public async Task<bool> IsModeValidAsync(int accountId, string role, int id) => role switch
        {
            UserRoles.Customer => id == accountId && await _customers.AnyAsync(c => c.No == accountId),
            UserRoles.Business => await _customers.AnyAsync(c => c.No == accountId && c.LinkedBusinessId == id)
                                  && await _businesses.AnyAsync(b => b.No == id),
            UserRoles.Employee => await _employees.Query().AnyAsync(e =>
                e.No == id && e.CustomerId == accountId && e.Status == EmployeeStatus.Active
                && _businesses.Query().Any(b => b.No == e.BusinessId)),
            _ => false
        };

        public async Task ChangePasswordAsync(int accountId, ChangePasswordRequest request)
        {
            var account = await GetAccountAsync(accountId);
            if (!PasswordService.Verify(account.PasswordHash, request.CurrentPassword))
                throw new BusinessRuleException("Mevcut şifre hatalı.");
            account.PasswordHash = PasswordService.Hash(request.NewPassword);
            await _customers.UpdateAsync(account);
        }

        public async Task RequestPasswordResetAsync(ForgotPasswordRequest request)
        {
            var email = NormalizeEmail(request.Email);
            var userId = (await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Email == email))?.No;
            // Hesap yoksa da aynı yanıt döner; aksi hâlde kayıtlı e-postalar bu uçtan öğrenilebilirdi.
            if (userId == null) return;

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var existing = await ResetCodes(userId.Value).ToListAsync();
            // Art arda isteklerle e-posta kutusu doldurulmasın.
            if (existing.Any(c => c.CreatedAt > now - ResetResendInterval)) return;
            _resetCodes.RemoveRange(existing);

            var code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            await _resetCodes.AddAsync(new PasswordResetCode
            {
                Role = UserRoles.Customer,
                UserId = userId.Value,
                CodeHash = PasswordService.Hash(code),
                CreatedAt = now,
                ExpiresAt = now.AddMinutes(ResetCodeMinutes)
            });

            await _emailSender.SendAsync(email, "Randevu şifre sıfırlama kodunuz",
                $"Şifrenizi sıfırlamak için doğrulama kodunuz: {code}\n\n" +
                $"Kod {ResetCodeMinutes} dakika geçerlidir. Bu isteği siz yapmadıysanız bu e-postayı yok sayabilirsiniz.");
        }

        public async Task<AuthUserDto> ResetPasswordAsync(ResetPasswordRequest request)
        {
            // Hesap yok / kod yok / kod yanlış ayrımı yapılmaz: tek mesaj.
            const string invalid = "Kod hatalı veya süresi dolmuş. Lütfen yeni bir kod isteyin.";
            var email = NormalizeEmail(request.Email);
            var account = await _customers.Query().FirstOrDefaultAsync(c => c.Email == email)
                ?? throw new BusinessRuleException(invalid);

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var entry = await ResetCodes(account.No).OrderByDescending(c => c.No).FirstOrDefaultAsync();
            if (entry == null || entry.ExpiresAt <= now || entry.FailedAttempts >= ResetCodeMaxAttempts)
                throw new BusinessRuleException(invalid);

            if (!PasswordService.Verify(entry.CodeHash, request.Code.Trim()))
            {
                // 6 haneli kod deneme-yanılmayla bulunamasın.
                entry.FailedAttempts++;
                await _resetCodes.UpdateAsync(entry);
                throw new BusinessRuleException(invalid);
            }

            await _resetCodes.DeleteAsync(entry);
            account.PasswordHash = PasswordService.Hash(request.NewPassword);
            await _customers.UpdateAsync(account);
            return await GetUserAsync(account.No);
        }

        private IQueryable<PasswordResetCode> ResetCodes(int accountId) =>
            _resetCodes.Query().Where(c => c.Role == UserRoles.Customer && c.UserId == accountId);

        public List<ExternalProviderDto> GetExternalProviders() => new()
        {
            new() { Provider = ExternalProviders.Google, Enabled = _externalAuth.Google.Enabled },
            new() { Provider = ExternalProviders.Facebook, Enabled = _externalAuth.Facebook.Enabled }
        };

        public async Task<AuthUserDto> ExternalLoginAsync(ExternalLoginRequest request)
        {
            var provider = ExternalProviders.All.FirstOrDefault(p => p.Equals(request.Provider, StringComparison.OrdinalIgnoreCase))
                ?? throw new BusinessRuleException("Sağlayıcı 'Google' veya 'Facebook' olmalıdır.");
            var enabled = provider == ExternalProviders.Google ? _externalAuth.Google.Enabled : _externalAuth.Facebook.Enabled;
            if (!enabled)
                throw new NotConfiguredException($"{provider} ile giriş henüz etkin değil.");

            var identity = await _tokenValidator.ValidateAsync(provider, request.Token);

            // 1) Bu sosyal hesap daha önce bağlandıysa doğrudan o kullanıcıyla giriş.
            var link = await _externalLogins.Query()
                .FirstOrDefaultAsync(l => l.Provider == provider && l.ProviderKey == identity.ProviderKey && l.Role == UserRoles.Customer);
            if (link != null)
            {
                if (await _customers.AnyAsync(c => c.No == link.UserId)) return await GetUserAsync(link.UserId);
                // Hesap silinmiş: eski bağı kaldırıp aşağıda yeniden değerlendir.
                await _externalLogins.DeleteAsync(link);
            }

            if (string.IsNullOrWhiteSpace(identity.Email))
                throw new BusinessRuleException($"{provider} hesabınızda e-posta adresi paylaşılmadı. E-posta ve şifreyle kayıt olabilirsiniz.");
            var email = NormalizeEmail(identity.Email);

            var account = await _customers.Query().FirstOrDefaultAsync(c => c.Email == email);
            if (account != null)
            {
                // 2) Aynı e-postayla kayıtlı hesap yalnızca sağlayıcı e-postayı doğruladıysa bağlanır;
                //    aksi hâlde başkasının e-postasını taşıyan bir sosyal hesap o hesaba girebilirdi.
                if (!identity.EmailVerified)
                    throw new ConflictException("Bu e-posta ile kayıtlı bir hesap var. Lütfen e-posta ve şifrenizle giriş yapın.");
            }
            else
            {
                // 3) İlk giriş: hesap oluşturulur. Telefon profil ekranından eklenir.
                account = new Customer
                {
                    Name = string.IsNullOrWhiteSpace(identity.Name) ? email.Split('@')[0] : identity.Name.Trim(),
                    Email = email,
                    PhoneCountryCode = "+90",
                    MobileNo = string.Empty,
                    // Tahmin edilemeyen rastgele şifre: bu hesaba yalnızca sosyal girişle girilir.
                    PasswordHash = PasswordService.Hash(Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)))
                };
                await _customers.AddAsync(account);
            }
            await _externalLogins.AddAsync(new ExternalLogin
            {
                Provider = provider, ProviderKey = identity.ProviderKey, Role = UserRoles.Customer, UserId = account.No, Email = email
            });
            return await GetUserAsync(account.No);
        }

        private async Task<Customer> GetAccountAsync(int accountId) =>
            await _customers.GetByIdAsync(accountId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");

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
