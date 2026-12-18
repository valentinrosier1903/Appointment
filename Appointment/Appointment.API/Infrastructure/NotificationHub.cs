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
            // Kişi hangi modda olursa olsun hesabının tüm modlarına (müşteri, işletmesi, çalıştığı işletmeler) gelen bildirimleri alır.
            foreach (var (role, id) in await _devices.GetProfilesAsync(Context.User!.GetAccountId()))
                await Groups.AddToGroupAsync(Context.ConnectionId, Group(role, id));
            await base.OnConnectedAsync();
        }
    }
}
