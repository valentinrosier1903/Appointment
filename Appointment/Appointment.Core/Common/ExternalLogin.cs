namespace Appointment.Core.Common
{
    /// <summary>Google / Facebook hesabı ile uygulama hesabı arasındaki bağ.</summary>
    public class ExternalLogin : Entity
    {
        /// <summary>"Google" veya "Facebook".</summary>
        public string Provider { get; set; } = string.Empty;
        /// <summary>Sağlayıcının verdiği kalıcı kullanıcı kimliği (sub / id).</summary>
        public string ProviderKey { get; set; } = string.Empty;
        public string? Email { get; set; }
        /// <summary>UserRoles.Business veya UserRoles.Customer.</summary>
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
    }

    public static class ExternalProviders
    {
        public const string Google = "Google";
        public const string Facebook = "Facebook";
        public static readonly string[] All = { Google, Facebook };
    }
}
