using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Business
{
    public class BusinessService : Entity, ISoftDeletable
    {
        public int BusinessId { get; set; }
        public string Name { get; set; } = string.Empty; // Başlık
        public string? Description { get; set; }          // Açıklama
        public decimal Price { get; set; }
        public int Duration { get; set; }                 // Dakika
        public int Order { get; set; }                    // Randevu sayfasında görünecek sıra
        public bool IsDeleted { get; set; }
    }
}
