namespace Appointment.Service
{
    public class AppointmentOptions
    {
        public const string SectionName = "Appointment";

        /// <summary>Müsait saatler hesaplanırken kullanılan aralık (dakika).</summary>
        public int SlotIntervalMinutes { get; set; } = 30;

        /// <summary>"Bugün" ve "şu an" bu saat dilimine göre hesaplanır.</summary>
        public string TimeZoneId { get; set; } = "Europe/Istanbul";
    }
}
