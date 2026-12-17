namespace Appointment.Service
{
    /// <summary>Telefonların veritabanında tek biçimde durması için ortak kurallar.</summary>
    public static class PhoneNumbers
    {
        public static string NormalizeCountryCode(string? code)
        {
            var digits = Digits(code);
            return digits.Length == 0 ? "+90" : "+" + digits;
        }

        /// <summary>"0532 111 22 33" → "5321112233"</summary>
        public static string NormalizeNumber(string? number) => Digits(number).TrimStart('0');

        public static bool IsValidNumber(string digits) => digits.Length is >= 6 and <= 15;

        private static string Digits(string? value) => new((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
    }
}
