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
        private readonly IRepository<ExternalLogin> _externalLogins;
        private readonly IRepository<PasswordResetCode> _resetCodes;
        private readonly IExternalTokenValidator _tokenValidator;
        private readonly IEmailSender _emailSender;
        private readonly TimeProvider _timeProvider;
        private readonly ExternalAuthOptions _externalAuth;

        private const int ResetCodeMinutes = 15;
        private const int ResetCodeMaxAttempts = 5;
        private static readonly TimeSpan ResetResendInterval = TimeSpan.FromSeconds(60);

        public AuthService(
            IRepository<Business> businesses,
            IRepository<BusinessSector> sectors,
            IRepository<Customer> customers,
            IRepository<ExternalLogin> externalLogins,
            IRepository<PasswordResetCode> resetCodes,
            IExternalTokenValidator tokenValidator,
            IEmailSender emailSender,
            TimeProvider timeProvider,
            IOptions<ExternalAuthOptions> externalAuth)
        {
            _externalLogins = externalLogins;
            _resetCodes = resetCodes;
            _tokenValidator = tokenValidator;
            _emailSender = emailSender;
            _timeProvider = timeProvider;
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
                await SetPasswordAsync(business, request.NewPassword);
                return;
            }

            var customer = await _customers.GetByIdAsync(userId) ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            if (!PasswordService.Verify(customer.PasswordHash, request.CurrentPassword))
                throw new BusinessRuleException("Mevcut şifre hatalı.");
            await SetPasswordAsync(customer, request.NewPassword);
        }

        public async Task RequestPasswordResetAsync(ForgotPasswordRequest request)
        {
            var role = ResolveRole(request.Role);
            var email = NormalizeEmail(request.Email);

            int? userId = role == UserRoles.Business
                ? (await _businesses.Query().AsNoTracking().FirstOrDefaultAsync(b => b.Mail == email))?.No
                : (await _customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Email == email))?.No;
            // Hesap yoksa da aynı yanıt döner; aksi hâlde kayıtlı e-postalar bu uçtan öğrenilebilirdi.
            if (userId == null) return;

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var existing = await _resetCodes.Query().Where(c => c.Role == role && c.UserId == userId).ToListAsync();
            // Art arda isteklerle e-posta kutusu doldurulmasın.
            if (existing.Any(c => c.CreatedAt > now - ResetResendInterval)) return;
            _resetCodes.RemoveRange(existing);

            var code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            await _resetCodes.AddAsync(new PasswordResetCode
            {
                Role = role,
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
            var role = ResolveRole(request.Role);
            var email = NormalizeEmail(request.Email);

            var business = role == UserRoles.Business ? await _businesses.Query().FirstOrDefaultAsync(b => b.Mail == email) : null;
            var customer = role == UserRoles.Customer ? await _customers.Query().FirstOrDefaultAsync(c => c.Email == email) : null;
            var userId = business?.No ?? customer?.No ?? throw new BusinessRuleException(invalid);

            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var entry = await _resetCodes.Query()
                .Where(c => c.Role == role && c.UserId == userId)
                .OrderByDescending(c => c.No)
                .FirstOrDefaultAsync();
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
            if (business != null)
            {
                await SetPasswordAsync(business, request.NewPassword);
                return ToUser(business);
            }
            await SetPasswordAsync(customer!, request.NewPassword);
            return ToUser(customer!);
        }

        /// <summary>İşletme şifresini ve varsa bağlı müşteri profilinin şifresini birlikte değiştirir.</summary>
        private async Task SetPasswordAsync(Business business, string newPassword)
        {
            business.PasswordHash = PasswordService.Hash(newPassword);
            await _businesses.UpdateAsync(business);
            var profile = await _customers.Query().FirstOrDefaultAsync(c => c.LinkedBusinessId == business.No);
            if (profile != null)
            {
                profile.PasswordHash = business.PasswordHash;
                await _customers.UpdateAsync(profile);
            }
        }

        /// <summary>Müşteri şifresini ve bir işletmenin müşteri profiliyse o işletmenin şifresini birlikte değiştirir.</summary>
        private async Task SetPasswordAsync(Customer customer, string newPassword)
        {
            customer.PasswordHash = PasswordService.Hash(newPassword);
            await _customers.UpdateAsync(customer);
            if (customer.LinkedBusinessId == null) return;
            var linked = await _businesses.GetByIdAsync(customer.LinkedBusinessId.Value);
            if (linked != null)
            {
                linked.PasswordHash = customer.PasswordHash;
                await _businesses.UpdateAsync(linked);
            }
        }

        private static string ResolveRole(string role) =>
            string.Equals(role, UserRoles.Business, StringComparison.OrdinalIgnoreCase) ? UserRoles.Business
            : string.Equals(role, UserRoles.Customer, StringComparison.OrdinalIgnoreCase) ? UserRoles.Customer
            : throw new BusinessRuleException("Rol 'Business' veya 'Customer' olmalıdır.");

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

            var isBusiness = string.Equals(request.Role, UserRoles.Business, StringComparison.OrdinalIgnoreCase);
            var role = isBusiness ? UserRoles.Business : UserRoles.Customer;

            var identity = await _tokenValidator.ValidateAsync(provider, request.Token);

            // 1) Bu sosyal hesap daha önce bağlandıysa doğrudan o kullanıcıyla giriş.
            var link = await _externalLogins.Query()
                .FirstOrDefaultAsync(l => l.Provider == provider && l.ProviderKey == identity.ProviderKey && l.Role == role);
            if (link != null)
            {
                if (isBusiness)
                {
                    var linkedBusiness = await _businesses.GetByIdAsync(link.UserId);
                    if (linkedBusiness != null) return ToUser(linkedBusiness);
                }
                else
                {
                    var linkedCustomer = await _customers.GetByIdAsync(link.UserId);
                    if (linkedCustomer != null) return ToUser(linkedCustomer);
                }
                // Hesap silinmiş: eski bağı kaldırıp aşağıda yeniden değerlendir.
                await _externalLogins.DeleteAsync(link);
            }

            if (string.IsNullOrWhiteSpace(identity.Email))
                throw new BusinessRuleException($"{provider} hesabınızda e-posta adresi paylaşılmadı. E-posta ve şifreyle kayıt olabilirsiniz.");
            var email = NormalizeEmail(identity.Email);

            // 2) Aynı e-postayla kayıtlı hesap varsa yalnızca sağlayıcı e-postayı doğruladıysa bağlanır;
            //    aksi hâlde başkasının e-postasını taşıyan bir sosyal hesap o hesaba girebilirdi.
            const string existsMessage = "Bu e-posta ile kayıtlı bir hesap var. Lütfen e-posta ve şifrenizle giriş yapın.";
            if (isBusiness)
            {
                var business = await _businesses.Query().FirstOrDefaultAsync(b => b.Mail == email);
                if (business == null)
                    throw new BusinessRuleException("Bu hesapla kayıtlı bir işletme bulunamadı. Önce işletme kaydı oluşturun; ardından aynı e-postalı sosyal hesabınızla giriş yapabilirsiniz.");
                if (!identity.EmailVerified) throw new ConflictException(existsMessage);
                await AddLinkAsync(provider, identity, role, business.No, email);
                return ToUser(business);
            }

            var customer = await _customers.Query().FirstOrDefaultAsync(c => c.Email == email);
            if (customer != null)
            {
                if (!identity.EmailVerified) throw new ConflictException(existsMessage);
            }
            else
            {
                // 3) İlk giriş: müşteri hesabı oluşturulur. Telefon profil ekranından eklenir.
                customer = new Customer
                {
                    Name = string.IsNullOrWhiteSpace(identity.Name) ? email.Split('@')[0] : identity.Name.Trim(),
                    Email = email,
                    PhoneCountryCode = "+90",
                    MobileNo = string.Empty,
                    // Tahmin edilemeyen rastgele şifre: bu hesaba yalnızca sosyal girişle girilir.
                    PasswordHash = PasswordService.Hash(Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)))
                };
                await _customers.AddAsync(customer);
            }
            await AddLinkAsync(provider, identity, role, customer.No, email);
            return ToUser(customer);
        }

        private Task AddLinkAsync(string provider, ExternalIdentity identity, string role, int userId, string email) =>
            _externalLogins.AddAsync(new ExternalLogin { Provider = provider, ProviderKey = identity.ProviderKey, Role = role, UserId = userId, Email = email });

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
