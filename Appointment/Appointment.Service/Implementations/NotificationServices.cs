using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Common;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Appointment.Service.Implementations
{
    public class NotificationService : INotificationService
    {
        private const int ListLimit = 50;
        private readonly IRepository<UserNotification> _notifications;
        private readonly INotificationPublisher _publisher;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IRepository<UserNotification> notifications,
            INotificationPublisher publisher,
            TimeProvider timeProvider,
            ILogger<NotificationService> logger)
        {
            _notifications = notifications;
            _publisher = publisher;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task NotifyAsync(params UserNotification[] notifications)
        {
            if (notifications.Length == 0) return;
            try
            {
                var now = _timeProvider.GetUtcNow().UtcDateTime;
                foreach (var n in notifications) n.CreatedAt = now;
                await _notifications.AddRangeAsync(notifications);
                _publisher.Publish(notifications.Select(n => new NotificationDelivery(n.UserId, ToDto(n))).ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bildirim gönderilemedi: {Type}, {Count} alıcı.", notifications[0].Type, notifications.Length);
            }
        }

        public async Task<List<NotificationDto>> GetAsync(string role, int userId)
        {
            var list = await Mine(role, userId).AsNoTracking()
                .OrderByDescending(n => n.No)
                .Take(ListLimit)
                .ToListAsync();
            return list.Select(ToDto).ToList();
        }

        public Task<int> GetUnreadCountAsync(string role, int userId) =>
            Mine(role, userId).CountAsync(n => !n.IsRead);

        public async Task MarkAllReadAsync(string role, int userId)
        {
            var unread = await Mine(role, userId).Where(n => !n.IsRead).ToListAsync();
            if (unread.Count == 0) return;
            foreach (var n in unread) n.IsRead = true;
            await _notifications.SaveChangesAsync();
        }

        private IQueryable<UserNotification> Mine(string role, int userId) =>
            _notifications.Query().Where(n => n.Role == role && n.UserId == userId);

        private static NotificationDto ToDto(UserNotification n) => new()
        {
            No = n.No,
            Role = n.Role,
            Type = n.Type,
            Title = n.Title,
            Body = n.Body,
            AppointmentId = n.AppointmentId,
            BusinessId = n.BusinessId,
            IsRead = n.IsRead,
            CreatedAt = DateTime.SpecifyKind(n.CreatedAt, DateTimeKind.Utc)
        };
    }

    public class PushDeviceService : IPushDeviceService
    {
        private readonly IRepository<PushDevice> _devices;
        private readonly IRepository<Customer> _customers;
        private readonly TimeProvider _timeProvider;

        public PushDeviceService(IRepository<PushDevice> devices, IRepository<Customer> customers, TimeProvider timeProvider)
        {
            _devices = devices;
            _customers = customers;
            _timeProvider = timeProvider;
        }

        public async Task RegisterAsync(string role, int userId, RegisterDeviceRequest request)
        {
            var existing = await _devices.Query().FirstOrDefaultAsync(d => d.Token == request.Token);
            var device = existing ?? new PushDevice { Token = request.Token };
            (device.BusinessId, device.CustomerId, device.EmployeeId) = await GetProfilesAsync(role, userId);
            device.Platform = request.Platform;
            device.LastSeenAt = _timeProvider.GetUtcNow().UtcDateTime;
            if (existing is null) await _devices.AddAsync(device);
            else await _devices.UpdateAsync(device);
        }

        public async Task RemoveAsync(string role, int userId, string token)
        {
            var device = await _devices.Query().FirstOrDefaultAsync(d => d.Token == token);
            if (device is null || device.UserIdFor(role) != userId) return;
            await _devices.DeleteAsync(device);
        }

        public async Task RemoveInvalidAsync(IReadOnlyCollection<string> tokens)
        {
            if (tokens.Count == 0) return;
            _devices.RemoveRange(await _devices.Query().Where(d => tokens.Contains(d.Token)).ToListAsync());
            await _devices.SaveChangesAsync();
        }

        public Task<List<PushDevice>> GetForAsync(string role, IReadOnlyCollection<int> userIds)
        {
            var devices = _devices.Query().AsNoTracking();
            return (role switch
            {
                UserRoles.Business => devices.Where(d => d.BusinessId != null && userIds.Contains(d.BusinessId.Value)),
                UserRoles.Employee => devices.Where(d => d.EmployeeId != null && userIds.Contains(d.EmployeeId.Value)),
                _ => devices.Where(d => d.CustomerId != null && userIds.Contains(d.CustomerId.Value))
            }).ToListAsync();
        }

        public async Task<NotificationProfiles> GetProfilesAsync(string role, int userId)
        {
            if (role == UserRoles.Employee) return new(EmployeeId: userId);
            var customers = _customers.Query().AsNoTracking();
            if (role == UserRoles.Business)
                return new(userId, await customers.Where(c => c.LinkedBusinessId == userId).Select(c => (int?)c.No).FirstOrDefaultAsync());
            return new(await customers.Where(c => c.No == userId).Select(c => c.LinkedBusinessId).FirstOrDefaultAsync(), userId);
        }
    }

    /// <summary>
    /// Toplu duyuru, yalnızca işletmeyle ilişkisi olan (randevu almış ya da favorilerine eklemiş)
    /// ve duyuruları kapatmamış müşterilere gider.
    /// </summary>
    public class AnnouncementService : IAnnouncementService
    {
        public const int DailyLimit = 3;
        private const int ListLimit = 30;
        private readonly IRepository<BusinessAnnouncement> _announcements;
        private readonly IRepository<Business> _businesses;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<BusinessAppointment> _appointments;
        private readonly IRepository<CustomerFavorite> _favorites;
        private readonly INotificationService _notifications;
        private readonly TimeProvider _timeProvider;

        public AnnouncementService(
            IRepository<BusinessAnnouncement> announcements,
            IRepository<Business> businesses,
            IRepository<Customer> customers,
            IRepository<BusinessAppointment> appointments,
            IRepository<CustomerFavorite> favorites,
            INotificationService notifications,
            TimeProvider timeProvider)
        {
            _announcements = announcements;
            _businesses = businesses;
            _customers = customers;
            _appointments = appointments;
            _favorites = favorites;
            _notifications = notifications;
            _timeProvider = timeProvider;
        }

        public async Task<AnnouncementOverviewDto> GetAsync(int businessId)
        {
            var items = await _announcements.Query().AsNoTracking()
                .Where(a => a.BusinessId == businessId)
                .OrderByDescending(a => a.No).Take(ListLimit)
                .ToListAsync();
            return new AnnouncementOverviewDto
            {
                AudienceCount = await Audience(businessId).CountAsync(),
                RemainingToday = Math.Max(0, DailyLimit - await SentInLastDayAsync(businessId)),
                Items = items.Select(ToDto).ToList()
            };
        }

        public async Task<AnnouncementDto> SendAsync(int businessId, SendAnnouncementRequest request)
        {
            var business = await _businesses.GetByIdAsync(businessId) ?? throw new NotFoundException("İşletme bulunamadı.");
            if (await SentInLastDayAsync(businessId) >= DailyLimit)
                throw new BusinessRuleException($"24 saat içinde en fazla {DailyLimit} duyuru gönderebilirsiniz.");

            var recipients = await Audience(businessId).Select(c => c.No).ToListAsync();
            if (recipients.Count == 0)
                throw new BusinessRuleException("Duyuru gönderilecek müşteri yok. Duyurular, sizden randevu almış ya da sizi favorilerine eklemiş müşterilere gider.");

            var announcement = new BusinessAnnouncement
            {
                BusinessId = businessId,
                Title = request.Title.Trim(),
                Body = request.Body.Trim(),
                RecipientCount = recipients.Count,
                CreatedAt = _timeProvider.GetUtcNow().UtcDateTime
            };
            await _announcements.AddAsync(announcement);

            var title = $"{business.Name}: {announcement.Title}";
            if (title.Length > 200) title = title[..200];
            await _notifications.NotifyAsync(recipients.Select(id => new UserNotification
            {
                Role = UserRoles.Customer,
                UserId = id,
                Type = NotificationType.Announcement,
                Title = title,
                Body = announcement.Body,
                BusinessId = businessId
            }).ToArray());
            return ToDto(announcement);
        }

        private Task<int> SentInLastDayAsync(int businessId)
        {
            var since = _timeProvider.GetUtcNow().UtcDateTime.AddDays(-1);
            return _announcements.Query().CountAsync(a => a.BusinessId == businessId && a.CreatedAt > since);
        }

        private IQueryable<Customer> Audience(int businessId)
        {
            var appointments = _appointments.Query().Where(a => a.BusinessId == businessId);
            var favorites = _favorites.Query().Where(f => f.BusinessId == businessId);
            return _customers.Query().AsNoTracking()
                .Where(c => c.AnnouncementsEnabled
                            && (c.LinkedBusinessId == null || c.LinkedBusinessId != businessId)
                            && (appointments.Any(a => a.CustomerId == c.No) || favorites.Any(f => f.CustomerId == c.No)));
        }

        private static AnnouncementDto ToDto(BusinessAnnouncement a) => new()
        {
            No = a.No,
            Title = a.Title,
            Body = a.Body,
            RecipientCount = a.RecipientCount,
            CreatedAt = DateTime.SpecifyKind(a.CreatedAt, DateTimeKind.Utc)
        };
    }
}
