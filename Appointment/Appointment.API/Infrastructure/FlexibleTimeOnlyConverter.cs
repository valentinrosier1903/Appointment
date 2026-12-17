using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Appointment.API.Infrastructure
{
    /// <summary>
    /// Saatleri hem "09:30" hem "09:30:00" biçiminde kabul eder; yanıtta her zaman "09:30:00" yazar.
    /// </summary>
    public class FlexibleTimeOnlyConverter : JsonConverter<TimeOnly>
    {
        private static readonly string[] Formats = { "HH:mm:ss", "HH:mm", "H:mm", "HH:mm:ss.FFFFFFF" };

        public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String &&
                TimeOnly.TryParseExact(reader.GetString(), Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
                return value;
            throw new JsonException("Saat SS:dd biçiminde olmalıdır (örn. 09:30).");
        }

        public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options) =>
            writer.WriteStringValue(value.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
    }
}
