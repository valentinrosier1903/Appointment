using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    public class BusinessInfo : Entity
    {
        public int BusinessId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? Notes { get; set; }
        public string? Company { get; set; }
        public string? CompanyPhone { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? LogoPath { get; set; }
    }
}
