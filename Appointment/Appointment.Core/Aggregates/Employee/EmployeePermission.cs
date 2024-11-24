using Appointment.Core.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Core.Aggregates.Employee
{
    public class EmployeePermission:Entity
    {
        public int EmployeeId { get; set; }
        public int BusinessId { get; set; }
        public bool GainSee { get; set; }//Kazanç , Kasa ,Borç, Alacak Görebilir
        public bool AppointmentsSee { get; set; }//Tüm Randevuları Görebilir
        public bool AddedCustomer { get; set; }// Müşteri Ekleyebilir
    }
}
