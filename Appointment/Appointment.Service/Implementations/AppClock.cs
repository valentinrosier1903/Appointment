using Appointment.Service.Interfaces;
using Microsoft.Extensions.Options;

namespace Appointment.Service.Implementations
{
    public class AppClock : IAppClock
    {
        private readonly TimeProvider _timeProvider;
        private readonly TimeZoneInfo _timeZone;

        public AppClock(TimeProvider timeProvider, IOptions<AppointmentOptions> options)
        {
            _timeProvider = timeProvider;
            _timeZone = ResolveTimeZone(options.Value.TimeZoneId);
        }

        public DateTime Now => TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), _timeZone).DateTime;
        public DateOnly Today => DateOnly.FromDateTime(Now);

        private static TimeZoneInfo ResolveTimeZone(string id)
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { return TimeZoneInfo.Local; }
        }
    }
}
