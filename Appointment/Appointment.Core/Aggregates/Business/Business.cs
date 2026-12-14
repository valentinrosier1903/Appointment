using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    public class Business : Entity, ISoftDeletable
    {
        public string Name { get; set; } = string.Empty;
        public int BusinessSectorId { get; set; }
        public string Mail { get; set; } = string.Empty;
        public string PhoneCountryCode { get; set; } = "+90";
        public string PhoneNumber { get; set; } = string.Empty;
        public string AuthorisedName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }

        public BusinessSector? BusinessSector { get; set; }
        public BusinessInfo? BusinessInfo { get; set; }
        public List<BusinessService> BusinessServices { get; set; } = new();
        public List<BusinessWorkDateHour> WorkHours { get; set; } = new();
        public List<Employee.Employee> Employees { get; set; } = new();
    }
}
