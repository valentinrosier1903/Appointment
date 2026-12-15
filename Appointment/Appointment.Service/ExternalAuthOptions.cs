namespace Appointment.Service
{
    /// <summary>
    /// appsettings "ExternalAuth" bölümü. Kimliği boş olan sağlayıcı kapalıdır
    /// (GET /api/auth/external/providers enabled=false döner).
    /// </summary>
    public class ExternalAuthOptions
    {
        public const string SectionName = "ExternalAuth";

        public GoogleOptions Google { get; set; } = new();
        public FacebookOptions Facebook { get; set; } = new();

        public class GoogleOptions
        {
            /// <summary>Google Cloud Console → Credentials → OAuth client ID (Web application).</summary>
            public string WebClientId { get; set; } = string.Empty;
            /// <summary>OAuth client ID (iOS).</summary>
            public string IosClientId { get; set; } = string.Empty;
            /// <summary>OAuth client ID (Android).</summary>
            public string AndroidClientId { get; set; } = string.Empty;

            /// <summary>Gelen id_token'ın "aud" alanı bunlardan biri olmalıdır.</summary>
            public string[] ClientIds =>
                new[] { WebClientId, IosClientId, AndroidClientId }.Where(id => !string.IsNullOrWhiteSpace(id)).ToArray();

            public bool Enabled => ClientIds.Length > 0;
        }

        public class FacebookOptions
        {
            /// <summary>Meta for Developers → App settings → Basic → App ID.</summary>
            public string AppId { get; set; } = string.Empty;
            /// <summary>App settings → Advanced → Client Token (gizli değildir, uygulamaya gömülür).</summary>
            public string ClientToken { get; set; } = string.Empty;
            /// <summary>
            /// App Secret (GİZLİ). İsteğe bağlı; verilirse Graph API çağrıları appsecret_proof ile imzalanır.
            /// Dosyaya yazmayın: ExternalAuth__Facebook__AppSecret ortam değişkeni ya da user-secrets kullanın.
            /// </summary>
            public string AppSecret { get; set; } = string.Empty;

            public bool Enabled => !string.IsNullOrWhiteSpace(AppId);
        }
    }
}
