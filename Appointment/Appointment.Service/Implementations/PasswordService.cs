using Microsoft.AspNetCore.Identity;

namespace Appointment.Service.Implementations
{
    /// <summary>ASP.NET Core Identity'nin PBKDF2 tabanlı şifre hash'leyicisi.</summary>
    public static class PasswordService
    {
        private static readonly PasswordHasher<object> Hasher = new();
        private static readonly object User = new();

        public static string Hash(string password) => Hasher.HashPassword(User, password);

        public static bool Verify(string hash, string password) =>
            !string.IsNullOrEmpty(hash) &&
            Hasher.VerifyHashedPassword(User, hash, password) != PasswordVerificationResult.Failed;
    }
}
