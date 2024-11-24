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
    public class BusinessSectorService: IBusinessSectorService
    {
        private readonly IBusinessRepository<BusinessSector> _businessSectorRepository;

        public BusinessSectorService(IBusinessRepository<BusinessSector> businessSectorRepository)
        {
            _businessSectorRepository = businessSectorRepository;
        }
    }
}
