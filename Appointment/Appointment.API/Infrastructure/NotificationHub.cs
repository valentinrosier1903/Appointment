using Appointment.Core.Common;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Appointment.API.Infrastructure
{
    /// <summary>
    /// Açık uygulamalara anlık bildirim kanalı. Sunucudan istemciye tek ileti vardır: "notification" (NotificationDto).
    /// </summary>
    [Authorize]
    public class NotificationHub : Hub
    {
        public const string Path = "/hubs/notifications";
        public const string Event = "notification";

        private readonly IPushDeviceService _devices;

        public NotificationHub(IPushDeviceService devices)
        {
            _devices = devices;
        }

        public static string Group(string role, int userId) => $"{role}:{userId}";

        public override async Task OnConnectedAsync()
        {
            // İşletme sahibi müşteri modundayken işletmesinin bildirimlerini de alır (ve tersi).
            var (businessId, customerId, employeeId) = await _devices.GetProfilesAsync(Context.User!.GetRole(), Context.User!.GetUserId());
            if (businessId is { } b) await Groups.AddToGroupAsync(Context.ConnectionId, Group(UserRoles.Business, b));
            if (customerId is { } c) await Groups.AddToGroupAsync(Context.ConnectionId, Group(UserRoles.Customer, c));
            if (employeeId is { } e) await Groups.AddToGroupAsync(Context.ConnectionId, Group(UserRoles.Employee, e));
            await base.OnConnectedAsync();
        }
    }
}
