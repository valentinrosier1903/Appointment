using Appointment.Core.Common;

namespace Appointment.Core.Aggregates.Customer
{
    /// <summary>Müşterinin favorilerine eklediği işletme.</summary>
    public class CustomerFavorite : Entity
    {
        public int CustomerId { get; set; }
        public int BusinessId { get; set; }

        public Business.Business? Business { get; set; }
    }
}
