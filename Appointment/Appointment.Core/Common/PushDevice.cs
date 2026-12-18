namespace Appointment.Core.Common
{
    /// <summary>
    /// Uygulama kapalıyken bildirim gönderilecek telefon. Bir telefon yalnızca son giriş yapılan hesaba (CustomerId) bağlıdır;
    /// hesabın işletmesine ve çalıştığı işletmelere gelen bildirimler de bu telefona gider.
    /// </summary>
    public class PushDevice : Entity
    {
        /// <summary>Expo push token'ı: ExponentPushToken[...].</summary>
        public string Token { get; set; } = string.Empty;
        public string? Platform { get; set; }
        /// <summary>Kullanıcı hesabı.</summary>
        public int? CustomerId { get; set; }
        // Tek hesaba geçişten önce kullanılırdı; sütunlar eski veritabanları için durur.
        public int? BusinessId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime LastSeenAt { get; set; }
    }
}
