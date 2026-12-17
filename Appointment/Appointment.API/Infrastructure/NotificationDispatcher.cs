using System.Collections.Concurrent;
using System.Threading.Channels;
using Appointment.Core.Common;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace Appointment.API.Infrastructure
{
    /// <summary>
    /// Bildirimleri arka planda hemen iletir: önce açık uygulamalara (SignalR), sonra telefonlara (push).
    /// İstek sahibi beklemez. Birkaç gönderim aynı anda yürür; büyük bir duyuru randevu bildirimlerini geciktirmez.
    /// </summary>
    public class NotificationDispatcher : BackgroundService, INotificationPublisher
    {
        private const int Parallelism = 4;
        private static readonly TimeSpan ReceiptDelay = TimeSpan.FromMinutes(15);

        private readonly Channel<IReadOnlyList<NotificationDelivery>> _queue = Channel.CreateUnbounded<IReadOnlyList<NotificationDelivery>>();
        private readonly ConcurrentQueue<(DateTime Due, List<PushTicket> Tickets)> _receipts = new();
        private readonly IHubContext<NotificationHub> _hub;
        private readonly IPushSender _push;
        private readonly IServiceScopeFactory _scopes;
        private readonly ILogger<NotificationDispatcher> _logger;

        public NotificationDispatcher(IHubContext<NotificationHub> hub, IPushSender push, IServiceScopeFactory scopes, ILogger<NotificationDispatcher> logger)
        {
            _hub = hub;
            _push = push;
            _scopes = scopes;
            _logger = logger;
        }

        public void Publish(IReadOnlyList<NotificationDelivery> deliveries) => _queue.Writer.TryWrite(deliveries);

        protected override Task ExecuteAsync(CancellationToken stoppingToken) => Task.WhenAll(
            Parallel.ForEachAsync(
                _queue.Reader.ReadAllAsync(stoppingToken),
                new ParallelOptions { MaxDegreeOfParallelism = Parallelism, CancellationToken = stoppingToken },
                async (deliveries, ct) => await DispatchAsync(deliveries, ct)),
            CheckReceiptsAsync(stoppingToken));

        private async Task DispatchAsync(IReadOnlyList<NotificationDelivery> deliveries, CancellationToken ct)
        {
            try
            {
                foreach (var d in deliveries)
                    await _hub.Clients.Group(NotificationHub.Group(d.Notification.Role, d.UserId)).SendAsync(NotificationHub.Event, d.Notification, ct);
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "Anlık bildirim açık uygulamalara iletilemedi.");
            }

            try
            {
                using var scope = _scopes.CreateScope();
                var devices = scope.ServiceProvider.GetRequiredService<IPushDeviceService>();
                var messages = new List<PushMessage>();
                foreach (var role in deliveries.GroupBy(d => d.Notification.Role))
                    foreach (var part in role.Chunk(500))
                        messages.AddRange(await ToMessagesAsync(devices, role.Key, part));
                if (messages.Count == 0) return;

                var result = await _push.SendAsync(messages, ct);
                await devices.RemoveInvalidAsync(result.InvalidTokens);
                if (result.Tickets.Count > 0) _receipts.Enqueue((DateTime.UtcNow + ReceiptDelay, result.Tickets));
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                _logger.LogError(ex, "Push bildirimi gönderilemedi.");
            }
        }

        private static async Task<List<PushMessage>> ToMessagesAsync(IPushDeviceService devices, string role, NotificationDelivery[] deliveries)
        {
            var byUser = deliveries.ToLookup(d => d.UserId, d => d.Notification);
            var messages = new List<PushMessage>();
            foreach (var device in await devices.GetForAsync(role, byUser.Select(g => g.Key).ToList()))
            {
                var userId = role == UserRoles.Business ? device.BusinessId!.Value : device.CustomerId!.Value;
                messages.AddRange(byUser[userId].Select(n => new PushMessage(device.Token, n.Title, n.Body,
                    new { no = n.No, role = n.Role, type = n.Type.ToString(), appointmentId = n.AppointmentId, businessId = n.BusinessId })));
            }
            return messages;
        }

        private async Task CheckReceiptsAsync(CancellationToken ct)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));
            while (await timer.WaitForNextTickAsync(ct))
            {
                while (_receipts.TryPeek(out var next) && next.Due <= DateTime.UtcNow && _receipts.TryDequeue(out next))
                {
                    try
                    {
                        var invalid = await _push.CheckReceiptsAsync(next.Tickets, ct);
                        using var scope = _scopes.CreateScope();
                        await scope.ServiceProvider.GetRequiredService<IPushDeviceService>().RemoveInvalidAsync(invalid);
                    }
                    catch (Exception ex) when (!ct.IsCancellationRequested)
                    {
                        _logger.LogError(ex, "Push teslim sonuçları alınamadı.");
                    }
                }
            }
        }
    }
}
