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

    public record NotificationProfiles(int? BusinessId = null, int? CustomerId = null, int? EmployeeId = null);

    public interface IPushDeviceService
    {
        /// <summary>Telefonu giriş yapan hesaba bağlar; başka hesaba bağlıysa ondan alınır.</summary>
        Task RegisterAsync(string role, int userId, RegisterDeviceRequest request);
        Task RemoveAsync(string role, int userId, string token);

        /// <summary>Artık kayıtlı olmayan (uygulaması silinmiş) telefonları temizler.</summary>
        Task RemoveInvalidAsync(IReadOnlyCollection<string> tokens);
        Task<List<PushDevice>> GetForAsync(string role, IReadOnlyCollection<int> userIds);

        /// <summary>Kişinin bildirim alacağı profiller: işletme ile bağlı müşterisi birlikte; çalışan tek başına.</summary>
        Task<NotificationProfiles> GetProfilesAsync(string role, int userId);
    }

    public interface IAnnouncementService
    {
        Task<AnnouncementOverviewDto> GetAsync(int businessId);
        Task<AnnouncementDto> SendAsync(int businessId, SendAnnouncementRequest request);
    }
}
