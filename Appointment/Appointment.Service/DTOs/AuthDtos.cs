using System.ComponentModel.DataAnnotations;

namespace Appointment.Service.DTOs
{
    public class RegisterBusinessRequest
    {
        [Required(ErrorMessage = "İşletme adı zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Sektör seçiniz.")]
        public int BusinessSectorId { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)]
        public string Mail { get; set; } = string.Empty;

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        /// <summary>Ülke kodu hariç, yalnızca rakam.</summary>
        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yetkili adı zorunludur."), MaxLength(200)]
        public string AuthorisedName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur."), MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? City { get; set; }
    }

    public class RegisterCustomerRequest
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        /// <summary>Ülke kodu hariç, yalnızca rakam.</summary>
        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string MobileNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur."), MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; } = string.Empty;

        /// <summary>"Business", "Customer" veya "Employee".</summary>
        [Required(ErrorMessage = "Rol zorunludur.")]
        public string Role { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;
    }

    /// <summary>Çalışan, işletmesinden aldığı davet koduyla kendi giriş bilgilerini belirler.</summary>
    public class ActivateEmployeeRequest
    {
        [Required(ErrorMessage = "Davet kodu zorunludur."), MaxLength(32)]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz."), MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur."), MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string Password { get; set; } = string.Empty;
    }

    public class LinkCustomerRequest
    {
        /// <summary>Aynı e-postalı müşteri hesabının şifresi.</summary>
        [Required(ErrorMessage = "Müşteri hesabının şifresi zorunludur.")]
        public string Password { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>"Business", "Customer" veya "Employee".</summary>
        [Required(ErrorMessage = "Rol zorunludur.")]
        public string Role { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>"Business", "Customer" veya "Employee".</summary>
        [Required(ErrorMessage = "Rol zorunludur.")]
        public string Role { get; set; } = string.Empty;

        /// <summary>E-postayla gönderilen 6 haneli kod.</summary>
        [Required(ErrorMessage = "Doğrulama kodu zorunludur.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre zorunludur."), MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;
    }

    /// <summary>Kimliği doğrulanmış kullanıcı. Token API katmanında üretilir.</summary>
    public class AuthUserDto
    {
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        /// <summary>
        /// İşletme için her zaman true (müşteri moduna geçebilir);
        /// müşteri için yalnızca bir işletmeye bağlı profilse true.
        /// </summary>
        public bool CanSwitchRole { get; set; }
    }

    public class ExternalLoginRequest
    {
        /// <summary>"Google" veya "Facebook".</summary>
        [Required]
        public string Provider { get; set; } = string.Empty;

        /// <summary>Sağlayıcıdan alınan kimlik token'ı (Google: id_token, Facebook: access_token).</summary>
        [Required]
        public string Token { get; set; } = string.Empty;

        /// <summary>"Business" veya "Customer".</summary>
        [Required]
        public string Role { get; set; } = string.Empty;
    }

    public class ExternalProviderDto
    {
        public string Provider { get; set; } = string.Empty;
        /// <summary>Sunucuda anahtarları tanımlı ve kullanılabilir mi.</summary>
        public bool Enabled { get; set; }
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public AuthUserDto User { get; set; } = new();
    }
}
