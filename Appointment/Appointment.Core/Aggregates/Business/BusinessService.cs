using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Business
{
    public class BusinessService : Entity
    {
        public int BusinessId { get; set; }
        public string Name { get; set; }//Başlık
        public string Description { get; set; }//Açıklama
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public int Order { get; set; }//Randevu Sayfasında görünecek sıra
        public bool IsDeleted { get; set; }
    }
}
