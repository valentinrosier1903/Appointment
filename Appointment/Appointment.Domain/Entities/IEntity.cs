using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Domain.Entities
{
    public interface IEntity
    {
        public int No { get; set; }
    }
    public class Entity : IEntity
    {
        public int No { get; set; }
    }
}
