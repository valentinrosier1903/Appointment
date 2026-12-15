namespace Appointment.Service.Exceptions
{
    /// <summary>İş kuralı ihlali (HTTP 400).</summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message) { }
    }

    /// <summary>Kaynak çakışması, örn. dolu saat veya kayıtlı e-posta (HTTP 409).</summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    /// <summary>Kullanıcının bu kayda erişim yetkisi yok (HTTP 403).</summary>
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message) { }
    }

    /// <summary>Özellik sunucuda henüz yapılandırılmamış (HTTP 501).</summary>
    public class NotConfiguredException : Exception
    {
        public NotConfiguredException(string message) : base(message) { }
    }

    /// <summary>Hatalı giriş bilgisi (HTTP 401).</summary>
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException() : base("E-posta veya şifre hatalı.") { }
        public InvalidCredentialsException(string message) : base(message) { }
    }
}
