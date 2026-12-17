using System.Globalization;
using System.Net;
using Appointment.Service.DTOs;

namespace Appointment.API.Infrastructure
{
    /// <summary>Paylaşılan işletme bağlantısının tarayıcıdaki sayfası. Renkler mobile/src/theme/tokens.ts ile aynıdır.</summary>
    public static class SharePage
    {
        public static string Render(BusinessDetailDto b, ShareOptions options, HttpRequest request)
        {
            var url = options.BusinessUrl(request, b.No);
            var path = $"i/{b.No}";
            var appUrl = ShareOptions.ForHost(options.AppUrl, request) + path;
            var webUrl = string.IsNullOrWhiteSpace(options.WebAppUrl) ? "" : $"{ShareOptions.ForHost(options.WebAppUrl, request).TrimEnd('/')}/{path}";
            var place = string.Join(" / ", new[] { b.Info.Region, b.Info.City }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var subtitle = string.Join(" · ", new[] { b.SectorName, place }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var description = string.IsNullOrEmpty(subtitle) ? "Online randevu alın." : $"{subtitle} · Online randevu alın.";

            var turkish = CultureInfo.GetCultureInfo("tr-TR");
            var services = string.Concat(b.Services.Take(8).Select(s =>
                $"<li><span>{E(s.Name)}<small>{s.Duration} dk</small></span><b>{E(s.Price.ToString("#,##0.##", turkish))} ₺</b></li>"));
            if (services.Length > 0) services = $"<h2>Hizmetler</h2><ul>{services}</ul>";

            var links = string.Concat(
                Link(webUrl, "Web'de devam et", "button secondary"),
                Link(options.AppStoreUrl, "App Store'dan indir", "button secondary"),
                Link(options.GooglePlayUrl, "Google Play'den indir", "button secondary"));

            return Page(b.Name, $$"""
                <meta name="description" content="{{E(description)}}">
                <meta property="og:type" content="website">
                <meta property="og:title" content="{{E(b.Name)}}">
                <meta property="og:description" content="{{E(description)}}">
                <meta property="og:url" content="{{E(url)}}">
                """, $$"""
                <div class="avatar">{{E(Initials(b.Name))}}</div>
                <h1>{{E(b.Name)}}</h1>
                <p>{{E(subtitle)}}</p>
                <a id="open" class="button" href="{{E(appUrl)}}" data-ios="{{E(options.AppStoreUrl)}}" data-android="{{E(options.GooglePlayUrl)}}">Uygulamada aç</a>
                {{links}}
                {{services}}
                <script>
                  (function () {
                    var open = document.getElementById('open');
                    var ua = navigator.userAgent;
                    var store = /Android/i.test(ua) ? open.dataset.android : /iPhone|iPad|iPod/i.test(ua) ? open.dataset.ios : '';
                    // Uygulama açılırsa sayfa arka plana geçer; hâlâ görünüyorsa uygulama yüklü değildir.
                    function toStore() {
                      if (store) setTimeout(function () { if (!document.hidden) location.href = store; }, 1500);
                    }
                    open.addEventListener('click', toStore);
                    // Mağazadan geri dönünce yeniden yönlendirmemek için oturumda bir kez.
                    if (store && !sessionStorage.getItem(open.href)) {
                      sessionStorage.setItem(open.href, '1');
                      toStore();
                      location.href = open.href;
                    }
                  })();
                </script>
                """);
        }

        public static string RenderNotFound() => Page("İşletme bulunamadı", "<meta name=\"robots\" content=\"noindex\">",
            "<h1>İşletme bulunamadı</h1><p>Bağlantı hatalı ya da işletme artık Randevu'da değil.</p>");

        private static string Link(string url, string text, string css) =>
            string.IsNullOrWhiteSpace(url) ? "" : $"<a class=\"{css}\" href=\"{E(url)}\">{E(text)}</a>";

        private static string Initials(string name) =>
            string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => StringInfo.GetNextTextElement(p)))
                .ToUpper(CultureInfo.GetCultureInfo("tr-TR"));

        private static string E(string? value) => WebUtility.HtmlEncode(value ?? string.Empty);

        private static string Page(string title, string head, string body) => $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{{E(title)}} · Randevu</title>
            {{head}}
            <style>
              :root { --bg: #F5F3EE; --surface: #FFFFFF; --border: #E3DFD6; --text: #16181D; --muted: #5B5F66; --accent: #1F6F5C; --on: #FFFFFF; }
              @media (prefers-color-scheme: dark) {
                :root { --bg: #111316; --surface: #1A1D21; --border: #2C3036; --text: #F2F1EC; --muted: #A9ADB4; --accent: #4CC29A; --on: #0B2A20; }
              }
              * { box-sizing: border-box; }
              body { margin: 0; padding: 32px 20px; background: var(--bg); color: var(--text); font: 500 16px/1.5 system-ui, sans-serif; }
              main { max-width: 440px; margin: 0 auto; }
              .avatar { width: 72px; height: 72px; border-radius: 20px; background: var(--accent); color: var(--on); display: grid; place-items: center; font-size: 24px; font-weight: 800; }
              h1 { font-size: 28px; line-height: 1.2; font-weight: 800; margin: 16px 0 4px; overflow-wrap: anywhere; }
              h2 { font-size: 17px; margin: 32px 0 12px; }
              p { margin: 0 0 24px; color: var(--muted); }
              .button { display: flex; align-items: center; justify-content: center; min-height: 54px; margin-top: 12px; border-radius: 14px; border: 1px solid transparent; background: var(--accent); color: var(--on); font-weight: 700; text-decoration: none; }
              .secondary { background: var(--surface); color: var(--text); border-color: var(--border); }
              ul { list-style: none; margin: 0; padding: 0 16px; background: var(--surface); border: 1px solid var(--border); border-radius: 20px; }
              li { display: flex; justify-content: space-between; gap: 16px; padding: 12px 0; }
              li + li { border-top: 1px solid var(--border); }
              li span { overflow-wrap: anywhere; min-width: 0; }
              li b { white-space: nowrap; }
              small { display: block; color: var(--muted); }
            </style>
            </head>
            <body><main>
            {{body}}
            </main></body>
            </html>
            """;
    }
}
