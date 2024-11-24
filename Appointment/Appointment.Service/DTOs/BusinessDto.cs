using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.DTOs
{
    public class BusinessDto
    {
        public string Name { get; set; }
        public int BusinessSector { get; set; }
        public string Mail { get; set; }
        public string PhoneCountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string AuthorisedName { get; set; }
        public string Password { get; set; }
    }
    public class CreateBusinessDto
    {
        public string Name { get; set; }
        public string Sector { get; set; }
    }
    public class UpdateBusinessDto
    {
        public string Name { get; set; }
        public string Sector { get; set; }
    }
}
