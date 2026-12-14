namespace Appointment.API.Infrastructure
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "Appointment.API";
        public string Audience { get; set; } = "Appointment.Mobile";
        /// <summary>En az 32 karakter. Production'da ortam değişkeni (Jwt__Key) ile verilmeli.</summary>
        public string Key { get; set; } = string.Empty;
        public int ExpiresInDays { get; set; } = 30;
    }
}
