using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Appointment.API.Infrastructure;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace Appointment.Tests
{
    /// <summary>Her test sınıfı için ayrı SQLite dosyası ve sabit saatle API.</summary>
    public class ApiFactory : WebApplicationFactory<Program>
    {
        // İstanbul saatiyle 7 Ocak 2030 Pazartesi 09:00.
        public static readonly DateTimeOffset Now = new(2030, 1, 7, 6, 0, 0, TimeSpan.Zero);
        public FakeTimeProvider Clock { get; } = new(Now);
        public FakeEmailSender Emails { get; } = new();
        public FakePushSender Push { get; } = new();
        private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"appointment-test-{Guid.NewGuid():N}.db");

        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Database:Provider", "Sqlite");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
            builder.UseSetting("Database:MigrateOnStartup", "true");
            builder.UseSetting("Jwt:Key", "test-key-0123456789abcdef0123456789abcdef");
            builder.UseSetting("Appointment:TimeZoneId", "Europe/Istanbul");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(Clock);
                // Testler Google/Facebook'a gitmez: "ok|kimlik|e-posta|doğrulandı|ad" biçimindeki token geçerli sayılır.
                services.RemoveAll<IExternalTokenValidator>();
                services.AddSingleton<IExternalTokenValidator, FakeExternalTokenValidator>();
                services.RemoveAll<IEmailSender>();
                services.AddSingleton<IEmailSender>(Emails);
                services.RemoveAll<IPushSender>();
                services.AddSingleton<IPushSender>(Push);
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            try { File.Delete(_dbPath); } catch (IOException) { }
        }
    }

    public class FakeExternalTokenValidator : IExternalTokenValidator
    {
        public static string Token(string key, string? email, bool verified = true, string name = "Sosyal Kullanıcı") =>
            $"ok|{key}|{email}|{verified}|{name}";

        public Task<ExternalIdentity> ValidateAsync(string provider, string token, CancellationToken cancellationToken = default)
        {
            var parts = token.Split('|');
            if (parts.Length != 5 || parts[0] != "ok") throw new InvalidCredentialsException("Sosyal hesap doğrulanamadı.");
            return Task.FromResult(new ExternalIdentity(parts[1], parts[2].Length == 0 ? null : parts[2], bool.Parse(parts[3]), parts[4]));
        }
    }

    /// <summary>Gönderilen e-postaları bellekte tutar; testler kodu buradan okur.</summary>
    public class FakeEmailSender : IEmailSender
    {
        public List<(string To, string Subject, string Body)> Sent { get; } = new();

        public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
        {
            lock (Sent) Sent.Add((to, subject, body));
            return Task.CompletedTask;
        }

        /// <summary>Adrese gönderilen son e-postadaki 6 haneli kod.</summary>
        public string LastCodeFor(string email)
        {
            lock (Sent)
            {
                var body = Sent.Last(m => string.Equals(m.To, email, StringComparison.OrdinalIgnoreCase)).Body;
                return System.Text.RegularExpressions.Regex.Match(body, @"\b\d{6}\b").Value;
            }
        }
    }

    /// <summary>Telefonlara gidecek bildirimleri bellekte tutar; "gone" içeren token'lar silinmiş uygulama sayılır.</summary>
    public class FakePushSender : IPushSender
    {
        public System.Collections.Concurrent.ConcurrentQueue<PushMessage> Sent { get; } = new();

        public Task<PushResult> SendAsync(IReadOnlyList<PushMessage> messages, CancellationToken cancellationToken)
        {
            foreach (var m in messages) Sent.Enqueue(m);
            return Task.FromResult(new PushResult(new(), messages.Select(m => m.To).Where(t => t.Contains("gone")).ToList()));
        }

        public Task<List<string>> CheckReceiptsAsync(IReadOnlyList<PushTicket> tickets, CancellationToken cancellationToken) =>
            Task.FromResult(new List<string>());
    }

    public record Envelope<T>(bool Success, string? Message, T? Data, Dictionary<string, string[]>? Errors);

    public static class HttpExtensions
    {
        public static async Task<Envelope<T>> ReadEnvelope<T>(this HttpResponseMessage response) =>
            (await response.Content.ReadFromJsonAsync<Envelope<T>>(ApiFactory.Json))!;

        public static Task<HttpResponseMessage> PostJson(this HttpClient client, string url, object body) =>
            client.PostAsJsonAsync(url, body, ApiFactory.Json);

        public static Task<HttpResponseMessage> PutJson(this HttpClient client, string url, object body) =>
            client.PutAsJsonAsync(url, body, ApiFactory.Json);

        /// <summary>
        /// Ekibe çalışan ekler. Ekibe onaysız kimse giremediği için: işletme rastgele bir e-postayı davet eder,
        /// o e-postayla bir kullanıcı kayıt olur ve daveti kabul eder. Çalışanın son hâlini (GET yanıtı) döner.
        /// </summary>
        public static async Task<HttpResponseMessage> PostEmployee(this HttpClient business, ApiFactory factory, object body)
        {
            var node = JsonSerializer.SerializeToNode(body, ApiFactory.Json)!.AsObject();
            var email = $"emp-{Guid.NewGuid():N}@test.com";
            node["email"] = email;
            var res = await business.PostJson("/api/my-business/employees", node);
            if (!res.IsSuccessStatusCode) return res;

            var id = (await res.ReadEnvelope<Appointment.Service.DTOs.EmployeeDto>()).Data!.No;
            var register = await factory.CreateClient().PostJson("/api/auth/register/customer",
                new { name = "Çalışan Kişi", email, mobileNo = "5550001122", password = "calisan123" });
            var token = (await register.ReadEnvelope<Appointment.Service.DTOs.AuthResponse>()).Data!.Token;
            (await factory.CreateClient().WithToken(token).PostAsync($"/api/account/invites/{id}/accept", null)).EnsureSuccessStatusCode();
            return await business.GetAsync($"/api/my-business/employees/{id}");
        }

        public static HttpClient WithToken(this HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }
    }
}
