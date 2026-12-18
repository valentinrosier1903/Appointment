namespace Appointment.Core.Common
{
    /// <summary>
    /// Uygulama kapalıyken bildirim gönderilecek telefon. Bir telefon yalnızca son giriş yapılan hesaba bağlıdır.
    /// İşletme sahibi müşteri modundayken de işletmesinin bildirimlerini alsın diye bağlı iki profil birlikte tutulur.
    /// </summary>
    public class PushDevice : Entity
    {
        /// <summary>Expo push token'ı: ExponentPushToken[...].</summary>
        public string Token { get; set; } = string.Empty;
        public string? Platform { get; set; }
        public int? BusinessId { get; set; }
        public int? CustomerId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime LastSeenAt { get; set; }

        /// <summary>Telefonun bu roldeki hesabı; o rolde bağlı değilse null.</summary>
        public int? UserIdFor(string role) => role switch
        {
            UserRoles.Business => BusinessId,
            UserRoles.Employee => EmployeeId,
            _ => CustomerId
        };
    }
}
