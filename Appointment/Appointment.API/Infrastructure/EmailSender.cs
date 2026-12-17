using System.Net;
using System.Net.Mail;
using Appointment.Service.Interfaces;
using Microsoft.Extensions.Options;

namespace Appointment.API.Infrastructure
{
    public class EmailOptions
    {
        public const string SectionName = "Email";

        /// <summary>SMTP sunucusu. Boşsa e-posta gönderilmez, içerik log'a yazılır.</summary>
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public bool UseSsl { get; set; } = true;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string FromName { get; set; } = "Randevu";

        public bool Enabled => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(FromAddress);
    }

    /// <summary>
    /// SMTP ile e-posta gönderir. Email:Host tanımlı değilse (yerel geliştirme) iletiyi log'a yazar;
    /// böylece şifre sıfırlama kodu konsoldan okunabilir.
    /// </summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailOptions _options;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IOptions<EmailOptions> options, ILogger<SmtpEmailSender> logger)
        {
            _options = options.Value;
            _logger = logger;
        }

        public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
        {
            if (!_options.Enabled)
            {
                _logger.LogWarning("E-posta ayarları (Email:Host) tanımlı değil; ileti gönderilmedi.\nAlıcı: {To}\nKonu: {Subject}\n{Body}", to, subject, body);
                return;
            }

            try
            {
                using var message = new MailMessage(new MailAddress(_options.FromAddress, _options.FromName), new MailAddress(to))
                {
                    Subject = subject,
                    Body = body
                };
                using var client = new SmtpClient(_options.Host, _options.Port) { EnableSsl = _options.UseSsl };
                if (!string.IsNullOrEmpty(_options.UserName))
                    client.Credentials = new NetworkCredential(_options.UserName, _options.Password);
                await client.SendMailAsync(message, cancellationToken);
            }
            catch (Exception ex) when (ex is SmtpException or InvalidOperationException or FormatException)
            {
                // Çağıran uç, hesabın var olup olmadığını belli etmemek için her durumda aynı yanıtı döner;
                // bu yüzden gönderim hatası kullanıcıya yansıtılmaz, yalnızca log'lanır.
                _logger.LogError(ex, "E-posta gönderilemedi. Alıcı: {To}", to);
            }
        }
    }
}
