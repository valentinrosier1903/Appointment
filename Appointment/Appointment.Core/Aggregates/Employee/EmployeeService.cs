using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Employee
{
    public class EmployeesService : Entity
    {
        public int EmployeeId { get; set; }
        public int BusinessServiceId { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public bool IsDeleted { get; set; }
    }
}
