using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.DTOs
{
    public class CustomerDTO
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string City { get; set; }
        public string Region { get; set; }

        public string Country { get; set; }
        public string PostalCode { get; set; }
        public string Notes { get; set; }
        public string Company { get; set; }
        public string CompanyPhone { get; set; }
    }
}
