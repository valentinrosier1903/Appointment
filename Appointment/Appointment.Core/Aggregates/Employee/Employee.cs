using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Employee
{
    public class Employee:Entity
    {
        public int BusinessId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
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
        public string ProfileImagePath { get; set; }
        public EmployeePermission EmployeePermission { get; set; }
        public EmployeesService EmployeesService { get; set; }
    }
}
