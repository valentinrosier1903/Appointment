using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Domain.Entities
{
    public class EmployeeService : Entity
    {
        public int EmployeeId { get; set; }
        public int BusinessServiceId { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public bool IsDeleted { get; set; }
    }
}
