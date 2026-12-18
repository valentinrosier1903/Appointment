using System.ComponentModel.DataAnnotations;
using Appointment.Core.Common;

namespace Appointment.Service.DTOs
{
    public class NotificationDto
    {
        public int No { get; set; }
        /// <summary>Alıcının rolü. İşletme sahibi müşteri modundayken işletme bildirimi de alabilir.</summary>
        public string Role { get; set; } = string.Empty;
        /// <summary>Alıcı modun kimliği (işletme No, çalışan kaydı No ya da hesap No); uygulama dokununca o moda geçer.</summary>
        public int UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int? AppointmentId { get; set; }
        /// <summary>Müşteri bildirimlerinde ilgili işletme.</summary>
        public int? BusinessId { get; set; }
        public bool IsRead { get; set; }
        /// <summary>UTC.</summary>
        public DateTime CreatedAt { get; set; }
    }

    public class RegisterDeviceRequest
    {
        [Required(ErrorMessage = "Cihaz kimliği zorunludur."), MaxLength(200)]
        [RegularExpression(@"^Expo(nent)?PushToken\[[^\]]+\]$", ErrorMessage = "Cihaz kimliği geçersiz.")]
        public string Token { get; set; } = string.Empty;

        [MaxLength(16)]
        public string? Platform { get; set; }
    }

    public class SendAnnouncementRequest
    {
        [Required(ErrorMessage = "Başlık zorunludur."), MaxLength(80, ErrorMessage = "Başlık en fazla 80 karakter olabilir.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj zorunludur."), MaxLength(500, ErrorMessage = "Mesaj en fazla 500 karakter olabilir.")]
        public string Body { get; set; } = string.Empty;
    }

    public class AnnouncementDto
    {
        public int No { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int RecipientCount { get; set; }
        /// <summary>UTC.</summary>
        public DateTime CreatedAt { get; set; }
    }

    public class AnnouncementOverviewDto
    {
        /// <summary>Şu an duyuru gönderilse kaç müşteriye ulaşır.</summary>
        public int AudienceCount { get; set; }
        /// <summary>Son 24 saatteki sınırdan kalan gönderim hakkı.</summary>
        public int RemainingToday { get; set; }
        public List<AnnouncementDto> Items { get; set; } = new();
    }
}
