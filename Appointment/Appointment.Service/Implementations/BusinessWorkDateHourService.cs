using Appointment.Core.Aggregates.Business;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Implementations
{
    public class BusinessWorkDateHourService: IBusinessWorkDateHourService
    {
        private readonly IBusinessRepository<BusinessWorkDateHour> _businessWorkDateHourRepository;

        public BusinessWorkDateHourService(IBusinessRepository<BusinessWorkDateHour> businessWorkDateHourRepository)
        {
            _businessWorkDateHourRepository = businessWorkDateHourRepository;
        }
    }
}
