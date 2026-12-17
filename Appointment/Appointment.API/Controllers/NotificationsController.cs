using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Core.Common;
using Appointment.Service.DTOs;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointment.API.Controllers
{
    /// <summary>Giriş yapmış kullanıcının (işletme ya da müşteri) bildirimleri. Anlık iletim: /hubs/notifications.</summary>
    [ApiController]
    [Authorize]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IPushDeviceService _deviceService;

        public NotificationsController(INotificationService notificationService, IPushDeviceService deviceService)
        {
            _notificationService = notificationService;
            _deviceService = deviceService;
        }

        /// <summary>Son 50 bildirim, yeniden eskiye.</summary>
        [HttpGet]
        public async Task<ServiceResponse<List<NotificationDto>>> Get() =>
            ServiceResponse<List<NotificationDto>>.Ok(await _notificationService.GetAsync(User.GetRole(), User.GetUserId()));

        [HttpGet("unread-count")]
        public async Task<ServiceResponse<int>> UnreadCount() =>
            ServiceResponse<int>.Ok(await _notificationService.GetUnreadCountAsync(User.GetRole(), User.GetUserId()));

        [HttpPost("read-all")]
        public async Task<ServiceResponse<bool>> ReadAll()
        {
            await _notificationService.MarkAllReadAsync(User.GetRole(), User.GetUserId());
            return ServiceResponse<bool>.Ok(true);
        }

        /// <summary>Uygulama kapalıyken bildirim alacak telefonu hesaba bağlar.</summary>
        [HttpPost("devices")]
        public async Task<ServiceResponse<bool>> RegisterDevice(RegisterDeviceRequest request)
        {
            await _deviceService.RegisterAsync(User.GetRole(), User.GetUserId(), request);
            return ServiceResponse<bool>.Ok(true);
        }

        /// <summary>Çıkış yapılırken telefonun hesapla bağını kaldırır.</summary>
        [HttpDelete("devices")]
        public async Task<ServiceResponse<bool>> RemoveDevice([FromQuery] string token)
        {
            await _deviceService.RemoveAsync(User.GetRole(), User.GetUserId(), token);
            return ServiceResponse<bool>.Ok(true);
        }
    }

    /// <summary>İşletmenin müşterilerine toplu duyuruları.</summary>
    [ApiController]
    [Authorize(Roles = UserRoles.Business)]
    [Route("api/my-business/announcements")]
    public class AnnouncementsController : ControllerBase
    {
        private readonly IAnnouncementService _announcementService;

        public AnnouncementsController(IAnnouncementService announcementService)
        {
            _announcementService = announcementService;
        }

        /// <summary>Gönderilmiş duyurular, ulaşılacak müşteri sayısı ve kalan gönderim hakkı.</summary>
        [HttpGet]
        public async Task<ServiceResponse<AnnouncementOverviewDto>> Get() =>
            ServiceResponse<AnnouncementOverviewDto>.Ok(await _announcementService.GetAsync(User.GetUserId()));

        [HttpPost]
        public async Task<ServiceResponse<AnnouncementDto>> Send(SendAnnouncementRequest request) =>
            ServiceResponse<AnnouncementDto>.Ok(await _announcementService.SendAsync(User.GetUserId(), request), "Duyuru gönderildi.");
    }
}
