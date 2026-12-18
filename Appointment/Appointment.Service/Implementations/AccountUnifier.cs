using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Common;
using Appointment.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    /// <summary>
    /// Tek hesaba geçiş: eski sürümde işletmelerin ve çalışanların ayrı girişleri vardı. Açılışta bunları
    /// kullanıcı hesabına (Customer) bağlar. Tekrar çalışması zararsızdır; taşınacak kayıt kalmayınca hiçbir şey yapmaz.
    /// </summary>
    public static class AccountUnifier
    {
        /// <returns>Değiştirilen kayıt sayısı.</returns>
        public static async Task<int> RunAsync(AppDbContext db)
        {
            var changed = 0;

            // 1) Hesabı olmayan işletmeler: aynı e-postalı hesaba bağlanır, yoksa işletmenin e-posta ve şifresiyle hesap açılır.
            var orphans = await db.Businesses
                .Where(b => !db.Customers.Any(c => c.LinkedBusinessId == b.No))
                .ToListAsync();
            foreach (var business in orphans)
            {
                var account = await db.Customers.FirstOrDefaultAsync(c => c.Email == business.Mail);
                if (account == null)
                {
                    account = new Customer
                    {
                        Name = business.AuthorisedName,
                        Email = business.Mail,
                        PhoneCountryCode = business.PhoneCountryCode,
                        MobileNo = business.PhoneNumber,
                        PasswordHash = business.PasswordHash
                    };
                    db.Customers.Add(account);
                }
                // Hesap başka bir işletmenin sahibiyse dokunulmaz (bir hesabın en fazla bir işletmesi olur).
                else if (account.LinkedBusinessId != null) continue;
                account.LinkedBusinessId = business.No;
                changed++;
            }
            await db.SaveChangesAsync();

            // 2) Davet koduyla kendi girişini açmış çalışanlar: aynı e-postalı hesaba bağlanır, yoksa o e-posta ve şifreyle hesap açılır.
            var legacy = await db.Employees
                .Where(e => e.LoginEmail != null || e.PasswordHash != null || e.InviteCodeHash != null)
                .ToListAsync();
            foreach (var employee in legacy)
            {
                if (employee is { CustomerId: null, LoginEmail: not null, PasswordHash: not null })
                {
                    var account = await db.Customers.FirstOrDefaultAsync(c => c.Email == employee.LoginEmail);
                    if (account == null)
                    {
                        account = new Customer
                        {
                            Name = employee.FullName,
                            Email = employee.LoginEmail,
                            MobileNo = employee.MobileNo ?? string.Empty,
                            PasswordHash = employee.PasswordHash
                        };
                        db.Customers.Add(account);
                        await db.SaveChangesAsync();
                    }
                    if (!await db.Employees.AnyAsync(e => e.BusinessId == employee.BusinessId && e.CustomerId == account.No))
                    {
                        employee.CustomerId = account.No;
                        employee.InviteEmail = account.Email;
                        employee.Status = EmployeeStatus.Active;
                    }
                }
                // Kullanılmamış eski davet kodları geçersizdir; işletme e-postayla yeniden davet eder.
                if (employee.CustomerId == null && employee.InviteEmail == null) employee.InviteExpiresAt = null;
                employee.LoginEmail = null;
                employee.PasswordHash = null;
                employee.InviteCodeHash = null;
                changed++;
            }
            await db.SaveChangesAsync();

            // 3) İşletme rolüyle bağlanmış Google/Facebook girişleri işletmenin sahibi olan hesaba çevrilir.
            var links = await db.ExternalLogins.Where(l => l.Role != UserRoles.Customer).ToListAsync();
            foreach (var link in links)
            {
                var accountId = link.Role == UserRoles.Business
                    ? await db.Customers.Where(c => c.LinkedBusinessId == link.UserId).Select(c => (int?)c.No).FirstOrDefaultAsync()
                    : null;
                var duplicate = await db.ExternalLogins.AnyAsync(l =>
                    l.Provider == link.Provider && l.ProviderKey == link.ProviderKey && l.Role == UserRoles.Customer);
                if (accountId == null || duplicate) db.ExternalLogins.Remove(link);
                else
                {
                    link.Role = UserRoles.Customer;
                    link.UserId = accountId.Value;
                }
                changed++;
            }

            // 4) Eski rollere ait şifre sıfırlama kodları ve hesaba bağlı olmayan telefon kayıtları artık kullanılamaz.
            var codes = await db.PasswordResetCodes.Where(c => c.Role != UserRoles.Customer).ToListAsync();
            db.PasswordResetCodes.RemoveRange(codes);
            var devices = await db.PushDevices.Where(d => d.CustomerId == null).ToListAsync();
            db.PushDevices.RemoveRange(devices);
            changed += codes.Count + devices.Count;

            await db.SaveChangesAsync();
            return changed;
        }
    }
}
