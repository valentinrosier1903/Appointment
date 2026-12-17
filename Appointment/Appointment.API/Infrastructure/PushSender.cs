using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Appointment.API.Infrastructure
{
    public class PushOptions
    {
        public const string SectionName = "Push";

        /// <summary>Kapalıysa yalnızca açık uygulamalara anlık iletim yapılır.</summary>
        public bool Enabled { get; set; } = true;
        public string BaseUrl { get; set; } = "https://exp.host/--/api/v2/push/";
        /// <summary>Expo projesinde "enhanced push security" açıksa gerekir (ortam değişkeni: Push__AccessToken).</summary>
        public string AccessToken { get; set; } = string.Empty;
    }

    public record PushMessage(string To, string Title, string Body, object Data);
    public record PushTicket(string Id, string Token);
    public record PushResult(List<PushTicket> Tickets, List<string> InvalidTokens);

    /// <summary>Telefonlara (uygulama kapalıyken de) bildirim gönderir.</summary>
    public interface IPushSender
    {
        Task<PushResult> SendAsync(IReadOnlyList<PushMessage> messages, CancellationToken cancellationToken);

        /// <summary>Gönderimden sonra teslim sonuçlarına bakar; artık kayıtlı olmayan telefonları döner.</summary>
        Task<List<string>> CheckReceiptsAsync(IReadOnlyList<PushTicket> tickets, CancellationToken cancellationToken);
    }

    /// <summary>Expo Push Service: iletiyi iOS'ta APNs'e, Android'de FCM'e aktarır.</summary>
    public class ExpoPushSender : IPushSender
    {
        /// <summary>Uygulamanın Android'de açtığı bildirim kanalı (mobile/src/notifications/push.ts).</summary>
        public const string AndroidChannel = "randevu";
        private const int BatchSize = 100;
        private const int MaxAttempts = 4;
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly PushOptions _options;
        private readonly ILogger<ExpoPushSender> _logger;

        public ExpoPushSender(IHttpClientFactory httpClientFactory, IOptions<PushOptions> options, ILogger<ExpoPushSender> logger)
        {
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<PushResult> SendAsync(IReadOnlyList<PushMessage> messages, CancellationToken cancellationToken)
        {
            var result = new PushResult(new(), new());
            if (!_options.Enabled) return result;

            foreach (var batch in messages.Chunk(BatchSize))
            {
                var body = batch.Select(m => new { to = m.To, title = m.Title, body = m.Body, data = m.Data, sound = "default", priority = "high", channelId = AndroidChannel });
                using var response = await PostAsync("send", body, cancellationToken);
                if (response is null || !response.RootElement.TryGetProperty("data", out var tickets) || tickets.ValueKind != JsonValueKind.Array) continue;

                foreach (var (ticket, message) in tickets.EnumerateArray().Zip(batch))
                {
                    if (ticket.TryGetProperty("id", out var id)) result.Tickets.Add(new(id.GetString()!, message.To));
                    else if (IsUnregistered(ticket)) result.InvalidTokens.Add(message.To);
                    else _logger.LogWarning("Push bildirimi kabul edilmedi: {Error}", ticket.GetRawText());
                }
            }
            return result;
        }

        public async Task<List<string>> CheckReceiptsAsync(IReadOnlyList<PushTicket> tickets, CancellationToken cancellationToken)
        {
            var invalid = new List<string>();
            foreach (var batch in tickets.Chunk(BatchSize))
            {
                using var response = await PostAsync("getReceipts", new { ids = batch.Select(t => t.Id) }, cancellationToken);
                if (response is null || !response.RootElement.TryGetProperty("data", out var receipts) || receipts.ValueKind != JsonValueKind.Object) continue;
                foreach (var ticket in batch)
                {
                    if (!receipts.TryGetProperty(ticket.Id, out var receipt) || receipt.GetProperty("status").GetString() == "ok") continue;
                    if (IsUnregistered(receipt)) invalid.Add(ticket.Token);
                    else _logger.LogWarning("Push bildirimi telefona ulaştırılamadı: {Error}", receipt.GetRawText());
                }
            }
            return invalid;
        }

        private static bool IsUnregistered(JsonElement item) =>
            item.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object
            && details.TryGetProperty("error", out var error) && error.GetString() == "DeviceNotRegistered";

        /// <summary>Geçici hatalarda (ağ, 429, 5xx) artan beklemeyle yeniden dener; olmuyorsa log'a yazıp null döner.</summary>
        private async Task<JsonDocument?> PostAsync(string path, object body, CancellationToken cancellationToken)
        {
            for (var attempt = 1; ; attempt++)
            {
                string error;
                try
                {
                    using var client = _httpClientFactory.CreateClient();
                    client.Timeout = TimeSpan.FromSeconds(15);
                    using var request = new HttpRequestMessage(HttpMethod.Post, _options.BaseUrl.TrimEnd('/') + "/" + path)
                    {
                        Content = JsonContent.Create(body, options: Json)
                    };
                    if (_options.AccessToken.Length > 0)
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.AccessToken);
                    using var response = await client.SendAsync(request, cancellationToken);
                    var text = await response.Content.ReadAsStringAsync(cancellationToken);
                    if (response.IsSuccessStatusCode) return JsonDocument.Parse(text);

                    error = $"{(int)response.StatusCode} {text}";
                    if (response.StatusCode != HttpStatusCode.TooManyRequests && (int)response.StatusCode < 500) attempt = MaxAttempts;
                }
                catch (Exception ex) when (ex is HttpRequestException or JsonException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
                {
                    error = ex.Message;
                }

                if (attempt >= MaxAttempts)
                {
                    _logger.LogError("Expo push servisi isteği başarısız ({Path}): {Error}", path, error);
                    return null;
                }
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), cancellationToken);
            }
        }
    }
}
