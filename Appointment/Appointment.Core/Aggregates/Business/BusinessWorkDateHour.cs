using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Business
{
    public class BusinessWorkDateHour: Entity
    {
        public int BusinessId { get; set; }
        public string Monday { get; set; }
        public TimeSpan MondayStartHour { get; set; }
        public TimeSpan MondayEndHour { get; set; }
        public bool MondayActive { get; set; }
        public string Tuesday { get; set; }
        public TimeSpan TuesdayStartHour { get; set; }
        public TimeSpan TuesdayEndHour { get; set; }
        public bool TuesdayActive { get; set; }
        public string Wednesday { get; set; }
        public TimeSpan WednesdayStartHour { get; set; }
        public TimeSpan WednesdayEndHour { get; set; }
        public bool WednesdayActive { get; set; }
        public string Thursday { get; set; }
        public TimeSpan ThursdayStartHour { get; set; }
        public TimeSpan ThursdayEndHour { get; set; }
        public bool ThursdayActive { get; set; }
        public string Friday { get; set; }
        public TimeSpan FridayStartHour { get; set; }
        public TimeSpan FridayEndHour { get; set; }
        public bool FridayActive { get; set; }
        public string Saturday { get; set; }
        public TimeSpan SaturdayStartHour { get; set; }
        public TimeSpan SaturdayEndHour { get; set; }
        public bool SaturdayActive { get; set; }
        public string Sunday { get; set; }
        public TimeSpan SundayStartHour { get; set; }
        public TimeSpan SundayEndHour { get; set; }
        public bool SundayActive { get; set; }
    }
}
