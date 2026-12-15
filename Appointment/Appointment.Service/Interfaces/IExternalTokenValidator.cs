namespace Appointment.Service.Interfaces
{
    /// <summary>Sağlayıcının doğruladığı kimlik.</summary>
    /// <param name="ProviderKey">Sağlayıcıdaki kalıcı kullanıcı kimliği (Google: sub, Facebook: id).</param>
    /// <param name="EmailVerified">Sağlayıcı e-postanın bu kişiye ait olduğunu garanti ediyor mu?</param>
    public record ExternalIdentity(string ProviderKey, string? Email, bool EmailVerified, string? Name);

    /// <summary>
    /// Google id_token / Facebook access_token doğrulaması.
    /// Token geçersizse ya da bu uygulamaya ait değilse InvalidCredentialsException fırlatır.
    /// </summary>
    public interface IExternalTokenValidator
    {
        Task<ExternalIdentity> ValidateAsync(string provider, string token, CancellationToken cancellationToken = default);
    }
}
