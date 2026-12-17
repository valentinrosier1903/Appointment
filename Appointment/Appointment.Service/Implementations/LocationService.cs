using System.Globalization;
using System.Text;
using System.Text.Json;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;

namespace Appointment.Service.Implementations
{
    /// <summary>İl ve ilçeler, derlemeye gömülü Data/cities.json dosyasından okunur.</summary>
    public class LocationService : ILocationService
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private readonly List<CityDto> _cities;

        public LocationService()
        {
            var assembly = typeof(LocationService).Assembly;
            using var stream = assembly.GetManifestResourceStream("Appointment.Service.Data.cities.json")
                ?? throw new InvalidOperationException("İl/ilçe listesi bulunamadı.");
            _cities = JsonSerializer.Deserialize<List<CityDto>>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
        }

        public IReadOnlyList<CityDto> GetCities() => _cities;

        public (string? City, string? District) Resolve(string? city, string? district)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                if (!string.IsNullOrWhiteSpace(district)) throw new BusinessRuleException("İlçe için önce il seçiniz.");
                return (null, null);
            }

            var match = _cities.FirstOrDefault(c => Fold(c.Name) == Fold(city))
                ?? throw new BusinessRuleException($"'{city.Trim()}' geçerli bir il değil. Listeden seçiniz.");
            if (string.IsNullOrWhiteSpace(district)) return (match.Name, null);

            var matchedDistrict = match.Districts.FirstOrDefault(d => Fold(d) == Fold(district))
                ?? throw new BusinessRuleException($"'{district.Trim()}', {match.Name} iline bağlı bir ilçe değil. Listeden seçiniz.");
            return (match.Name, matchedDistrict);
        }

        /// <summary>Büyük/küçük harf ve Türkçe karakter farkını yok sayar: "ISTANBUL" = "İstanbul", "Hakkari" = "Hakkâri".</summary>
        private static string Fold(string value)
        {
            var decomposed = value.Trim().ToLower(Turkish).Replace('ı', 'i').Normalize(NormalizationForm.FormD);
            return string.Concat(decomposed.Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark));
        }
    }
}
