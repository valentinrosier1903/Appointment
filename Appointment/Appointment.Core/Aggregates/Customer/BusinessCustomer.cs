using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Customer
{
    /// <summary>
    /// İşletmenin kendi müşteri defterindeki kayıt (elle ya da telefon rehberinden eklenir).
    /// Uygulama hesabı değildir: giriş yapılamaz ve yalnızca ekleyen işletme görür.
    /// </summary>
    public class BusinessCustomer : Entity
    {
        public int BusinessId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = "+90";
        /// <summary>Ülke kodu ve baştaki 0 hariç, yalnızca rakam.</summary>
        public string MobileNo { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Notes { get; set; }
    }
}
