using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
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

    public record Envelope<T>(bool Success, string? Message, T? Data, Dictionary<string, string[]>? Errors);

    public static class HttpExtensions
    {
        public static async Task<Envelope<T>> ReadEnvelope<T>(this HttpResponseMessage response) =>
            (await response.Content.ReadFromJsonAsync<Envelope<T>>(ApiFactory.Json))!;

        public static Task<HttpResponseMessage> PostJson(this HttpClient client, string url, object body) =>
            client.PostAsJsonAsync(url, body, ApiFactory.Json);

        public static Task<HttpResponseMessage> PutJson(this HttpClient client, string url, object body) =>
            client.PutAsJsonAsync(url, body, ApiFactory.Json);

        public static HttpClient WithToken(this HttpClient client, string token)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }
    }
}
