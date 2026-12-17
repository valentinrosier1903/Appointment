using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    /// <summary>İşletmenin müşterilerine gönderdiği toplu duyuru.</summary>
    public class BusinessAnnouncement : Entity
    {
        public int BusinessId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int RecipientCount { get; set; }
    }
}
