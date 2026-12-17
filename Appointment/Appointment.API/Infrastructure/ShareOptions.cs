namespace Appointment.API.Infrastructure
{
    /// <summary>İşletme sayfası paylaşımı. Değerlerde {host} yazılırsa isteğin geldiği sunucu adıyla değiştirilir.</summary>
    public class ShareOptions
    {
        public const string SectionName = "Share";

        /// <summary>Bağlantıların kök adresi, ör. "https://randevu.example.com". Boşsa isteğin geldiği adres.</summary>
        public string PublicBaseUrl { get; set; } = string.Empty;
        /// <summary>Uygulamayı açan adres öneki.</summary>
        public string AppUrl { get; set; } = "randevu://";
        /// <summary>Uygulamanın web sürümü. Boşsa yalnızca tanıtım sayfası gösterilir.</summary>
        public string WebAppUrl { get; set; } = string.Empty;
        public string AppStoreUrl { get; set; } = string.Empty;
        public string GooglePlayUrl { get; set; } = string.Empty;

        // Bağlantının tarayıcıya uğramadan uygulamada açılması için (iOS Universal Links / Android App Links)
        public string AppleTeamId { get; set; } = string.Empty;
        public string IosBundleId { get; set; } = "com.randevu.app";
        public string AndroidPackage { get; set; } = "com.randevu.app";
        public string[] AndroidCertFingerprints { get; set; } = Array.Empty<string>();

        public string BaseUrl(HttpRequest request) =>
            string.IsNullOrWhiteSpace(PublicBaseUrl) ? $"{request.Scheme}://{request.Host}" : PublicBaseUrl.TrimEnd('/');

        public string BusinessUrl(HttpRequest request, int businessId) => $"{BaseUrl(request)}/i/{businessId}";

        public static string ForHost(string url, HttpRequest request) => url.Replace("{host}", request.Host.Host);
    }
}
