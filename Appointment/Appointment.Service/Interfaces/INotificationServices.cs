using Appointment.Core.Common;
using Appointment.Service.DTOs;

namespace Appointment.Service.Interfaces
{
    public interface INotificationService
    {
        /// <summary>
        /// Bildirimleri kaydeder ve alıcılara anında iletir. Bildirim hatası asıl işlemi (ör. randevu) bozmaz, log'a yazılır.
        /// </summary>
        Task NotifyAsync(params UserNotification[] notifications);
        Task<List<NotificationDto>> GetAsync(string role, int userId);
        Task<int> GetUnreadCountAsync(string role, int userId);
        Task MarkAllReadAsync(string role, int userId);
    }

    /// <summary>Kaydedilmiş bildirimi açık uygulamalara ve telefonlara iletir. Çağıranı bekletmez.</summary>
    public interface INotificationPublisher
    {
        void Publish(IReadOnlyList<NotificationDelivery> deliveries);
    }

    public record NotificationDelivery(int UserId, NotificationDto Notification);

    /// <summary>Bildirimin gideceği telefon ve alıcı modun kimliği.</summary>
    public record PushTarget(string Token, int UserId);

    public interface IPushDeviceService
    {
        /// <summary>Telefonu giriş yapan hesaba bağlar; başka hesaba bağlıysa ondan alınır.</summary>
        Task RegisterAsync(int accountId, RegisterDeviceRequest request);
        Task RemoveAsync(int accountId, string token);

        /// <summary>Artık kayıtlı olmayan (uygulaması silinmiş) telefonları temizler.</summary>
        Task RemoveInvalidAsync(IReadOnlyCollection<string> tokens);
        /// <summary>Verilen roldeki alıcıların (işletme, çalışan kaydı ya da hesap No) hesaplarına bağlı telefonlar.</summary>
        Task<List<PushTarget>> GetForAsync(string role, IReadOnlyCollection<int> userIds);

        /// <summary>Hesabın bildirim alacağı tüm modlar: müşteri, varsa işletmesi ve çalıştığı işletmeler. Hangi modda olursa olsun hepsini alır.</summary>
        Task<List<(string Role, int Id)>> GetProfilesAsync(int accountId);
    }

    public interface IAnnouncementService
    {
        Task<AnnouncementOverviewDto> GetAsync(int businessId);
        Task<AnnouncementDto> SendAsync(int businessId, SendAnnouncementRequest request);
    }
}
