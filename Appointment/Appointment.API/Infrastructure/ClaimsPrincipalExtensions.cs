using System.Security.Claims;

namespace Appointment.API.Infrastructure
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Token'da kullanıcı hesabının (Customer.No) tutulduğu alan.</summary>
        public const string AccountClaim = "acc";

        /// <summary>Kullanıcı hesabı; açık mod ne olursa olsun aynıdır.</summary>
        public static int GetAccountId(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(AccountClaim), out var id)
                ? id
                : throw new UnauthorizedAccessException();

        /// <summary>Açık modun kimliği: işletme No, çalışan kaydı No ya da müşteri (hesap) No.</summary>
        public static int GetUserId(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                ? id
                : throw new UnauthorizedAccessException();

        public static string GetRole(this ClaimsPrincipal user) =>
            user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }
}
