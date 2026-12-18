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
    }

    /// <summary>Giriş yapmış kullanıcının hesabına işletme açması. E-posta ve yetkili adı hesaptan alınır.</summary>
    public class OpenBusinessRequest
    {
        [Required(ErrorMessage = "İşletme adı zorunludur."), MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Sektör seçiniz.")]
        public int BusinessSectorId { get; set; }

        [MaxLength(8)]
        public string PhoneCountryCode { get; set; } = "+90";

        /// <summary>Ülke kodu hariç, yalnızca rakam.</summary>
        [Required(ErrorMessage = "Telefon zorunludur."), RegularExpression(@"^\d{6,15}$", ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? City { get; set; }
    }

    public class SwitchModeRequest
    {
        /// <summary>"Business", "Customer" veya "Employee".</summary>
        [Required(ErrorMessage = "Mod zorunludur.")]
        public string Role { get; set; } = string.Empty;

        /// <summary>Çalışan modunda çalışan kaydının No'su (birden fazla işletmede çalışılıyorsa). Verilmezse o roldeki ilk mod.</summary>
        public int? Id { get; set; }
    }

    public class ChangePasswordRequest
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>E-postayla gönderilen 6 haneli kod.</summary>
        [Required(ErrorMessage = "Doğrulama kodu zorunludur.")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre zorunludur."), MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
        public string NewPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// Kimliği doğrulanmış kullanıcı ve açık olan modu. Token API katmanında üretilir.
    /// Tek hesap vardır (AccountId); Role ve Id o an kullanılan modu gösterir.
    /// </summary>
    public class AuthUserDto
    {
        /// <summary>Kullanıcı hesabı. Mod değişse de aynı kalır.</summary>
        public int AccountId { get; set; }
        /// <summary>Açık modun kimliği: işletme No, çalışan kaydı No ya da müşteri (hesap) No.</summary>
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        /// <summary>Hesabın geçebileceği tüm modlar: varsa işletmesi, çalıştığı işletmeler ve her zaman müşteri.</summary>
        public List<AuthModeDto> Modes { get; set; } = new();
    }

    public class AuthModeDto
    {
        public string Role { get; set; } = string.Empty;
        public int Id { get; set; }
        /// <summary>İşletme ve çalışan modunda işletmenin adı; müşteri modunda kullanıcının adı.</summary>
        public string Name { get; set; } = string.Empty;
    }

    public class ExternalLoginRequest
    {
        /// <summary>"Google" veya "Facebook".</summary>
        [Required]
        public string Provider { get; set; } = string.Empty;

        /// <summary>Sağlayıcıdan alınan kimlik token'ı (Google: id_token, Facebook: access_token).</summary>
        [Required]
        public string Token { get; set; } = string.Empty;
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
