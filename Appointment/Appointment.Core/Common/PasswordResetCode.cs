namespace Appointment.Core.Common
{
    /// <summary>"Şifremi unuttum" akışında e-postayla gönderilen tek kullanımlık kod.</summary>
    public class PasswordResetCode : Entity
    {
        /// <summary>UserRoles.Business veya UserRoles.Customer.</summary>
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
        /// <summary>Kodun kendisi saklanmaz; yalnızca hash'i tutulur.</summary>
        public string CodeHash { get; set; } = string.Empty;
        /// <summary>UTC.</summary>
        public DateTime ExpiresAt { get; set; }
        /// <summary>Yanlış kod denemesi sayısı; sınır aşılırsa kod geçersiz olur.</summary>
        public int FailedAttempts { get; set; }
    }
}
