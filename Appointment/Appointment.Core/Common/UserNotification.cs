namespace Appointment.Core.Common
{
    /// <summary>Kullanıcıya gönderilen bildirim (ör. yeni randevu talebi, onay, iptal, duyuru).</summary>
    public class UserNotification : Entity
    {
        /// <summary>Alıcının rolü: UserRoles.Business veya UserRoles.Customer.</summary>
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        /// <summary>Bildirim bir randevuyla ilgiliyse.</summary>
        public int? AppointmentId { get; set; }
        /// <summary>Müşteri bildirimlerinde ilgili işletme.</summary>
        public int? BusinessId { get; set; }
        public bool IsRead { get; set; }
    }
}
