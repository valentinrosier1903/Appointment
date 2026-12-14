using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    public class BusinessSector : Entity, ISoftDeletable
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDeleted { get; set; }
    }
}
