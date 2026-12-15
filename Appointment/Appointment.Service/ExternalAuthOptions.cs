namespace Appointment.Service
{
    /// <summary>
    /// appsettings "ExternalAuth" bölümü. Bir sağlayıcının ClientId'si boşsa o sağlayıcı kapalıdır.
    /// </summary>
    public class ExternalAuthOptions
    {
        public const string SectionName = "ExternalAuth";

        public ProviderOptions Google { get; set; } = new();
        public ProviderOptions Facebook { get; set; } = new();
        public ProviderOptions Apple { get; set; } = new();

        public class ProviderOptions
        {
            /// <summary>Google: OAuth client id'leri, Facebook: App ID, Apple: Services ID / Bundle ID.</summary>
            public string ClientId { get; set; } = string.Empty;
            /// <summary>Yalnızca Facebook (App Secret).</summary>
            public string ClientSecret { get; set; } = string.Empty;
        }
    }
}
