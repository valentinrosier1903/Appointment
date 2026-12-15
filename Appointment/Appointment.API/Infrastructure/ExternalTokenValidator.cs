using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Appointment.Core.Common;
using Appointment.Service;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Appointment.API.Infrastructure
{
    public class ExternalTokenValidator : IExternalTokenValidator
    {
        private const string InvalidMessage = "Sosyal hesap doğrulanamadı. Lütfen tekrar deneyin.";

        // Google'ın imza anahtarları; ConfigurationManager önbelleğe alır ve süresi dolunca yeniler.
        private static readonly ConfigurationManager<OpenIdConnectConfiguration> GoogleConfiguration = new(
            "https://accounts.google.com/.well-known/openid-configuration",
            new OpenIdConnectConfigurationRetriever());

        private readonly ExternalAuthOptions _options;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ExternalTokenValidator> _logger;

        public ExternalTokenValidator(IOptions<ExternalAuthOptions> options, IHttpClientFactory httpClientFactory, ILogger<ExternalTokenValidator> logger)
        {
            _options = options.Value;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public Task<ExternalIdentity> ValidateAsync(string provider, string token, CancellationToken cancellationToken = default) =>
            provider switch
            {
                ExternalProviders.Google => ValidateGoogleAsync(token, cancellationToken),
                ExternalProviders.Facebook => ValidateFacebookAsync(token, cancellationToken),
                _ => throw new InvalidCredentialsException(InvalidMessage)
            };

        /// <summary>id_token: Google'ın imzası, issuer, süre ve "aud" (bizim client id'lerimizden biri) kontrol edilir.</summary>
        private async Task<ExternalIdentity> ValidateGoogleAsync(string idToken, CancellationToken cancellationToken)
        {
            OpenIdConnectConfiguration configuration;
            try
            {
                configuration = await GoogleConfiguration.GetConfigurationAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Google imza anahtarları alınamadı.");
                throw new BusinessRuleException("Google'a ulaşılamadı. Lütfen daha sonra tekrar deneyin.");
            }

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, new TokenValidationParameters
            {
                ValidIssuers = new[] { "https://accounts.google.com", "accounts.google.com" },
                ValidAudiences = _options.Google.ClientIds,
                IssuerSigningKeys = configuration.SigningKeys,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(2)
            });
            if (!result.IsValid)
            {
                _logger.LogWarning(result.Exception, "Google id_token reddedildi.");
                throw new InvalidCredentialsException(InvalidMessage);
            }

            string? Claim(string name) => result.Claims.TryGetValue(name, out var value) ? value?.ToString() : null;

            var subject = Claim("sub");
            if (string.IsNullOrEmpty(subject)) throw new InvalidCredentialsException(InvalidMessage);
            var verified = string.Equals(Claim("email_verified"), "true", StringComparison.OrdinalIgnoreCase);
            return new ExternalIdentity(subject, Claim("email"), verified, Claim("name"));
        }

        /// <summary>
        /// access_token: önce /app ile token'ın BİZİM Facebook uygulamamız için üretildiği doğrulanır
        /// (başka bir uygulamadan alınmış token ile giriş yapılamasın), sonra /me ile kimlik okunur.
        /// </summary>
        private async Task<ExternalIdentity> ValidateFacebookAsync(string accessToken, CancellationToken cancellationToken)
        {
            var http = _httpClientFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(10);
            var query = $"access_token={Uri.EscapeDataString(accessToken)}";
            if (!string.IsNullOrWhiteSpace(_options.Facebook.AppSecret))
            {
                var proof = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_options.Facebook.AppSecret), Encoding.UTF8.GetBytes(accessToken));
                query += $"&appsecret_proof={Convert.ToHexString(proof).ToLowerInvariant()}";
            }

            FacebookApp? app;
            FacebookUser? user;
            try
            {
                using var appResponse = await http.GetAsync($"https://graph.facebook.com/app?fields=id&{query}", cancellationToken);
                if (!appResponse.IsSuccessStatusCode) throw new InvalidCredentialsException(InvalidMessage);
                app = await appResponse.Content.ReadFromJsonAsync<FacebookApp>(cancellationToken);
                if (app?.Id != _options.Facebook.AppId)
                {
                    _logger.LogWarning("Facebook token'ı başka bir uygulamaya ait: {AppId}", app?.Id);
                    throw new InvalidCredentialsException(InvalidMessage);
                }

                using var meResponse = await http.GetAsync($"https://graph.facebook.com/me?fields=id,name,email&{query}", cancellationToken);
                if (!meResponse.IsSuccessStatusCode) throw new InvalidCredentialsException(InvalidMessage);
                user = await meResponse.Content.ReadFromJsonAsync<FacebookUser>(cancellationToken);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "Facebook Graph API'ye ulaşılamadı.");
                throw new BusinessRuleException("Facebook'a ulaşılamadı. Lütfen daha sonra tekrar deneyin.");
            }

            if (string.IsNullOrEmpty(user?.Id)) throw new InvalidCredentialsException(InvalidMessage);
            // Facebook e-posta için "doğrulanmış" garantisi vermez; mevcut hesaplara otomatik bağlanmaz.
            return new ExternalIdentity(user.Id, user.Email, EmailVerified: false, user.Name);
        }

        private sealed record FacebookApp([property: JsonPropertyName("id")] string? Id);

        private sealed record FacebookUser(
            [property: JsonPropertyName("id")] string? Id,
            [property: JsonPropertyName("name")] string? Name,
            [property: JsonPropertyName("email")] string? Email);
    }
}
