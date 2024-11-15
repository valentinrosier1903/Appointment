using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Domain.Entities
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
    }
}
