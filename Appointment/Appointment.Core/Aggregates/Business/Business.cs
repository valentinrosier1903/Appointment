using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Business
{
    public class Business : Entity
    {
        public string Name { get; set; }
        public int BusinessSector { get; set; }
        public string Mail { get; set; }
        public string PhoneCountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string AuthorisedName { get; set; }
        public string Password { get; set; }
        public List<BusinessService> BusinessServices { get; set; }
        public BusinessInfo BusinessInfo { get; set; }
        public BusinessSector BusinessSectors { get; set; }
        public BusinessWorkDateHour BusinessWorkDateHour { get; set; }
        public void AddService(BusinessService service)
        {
            BusinessServices.Add(service);
        }
    }
}
