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
    public class BusinessServicesService:IBusinessServicesService
    {
        private readonly IBusinessRepository<BusinessService> _businessServiceRepository;

        public BusinessServicesService(IBusinessRepository<BusinessService> businessServiceRepository)
        {
            _businessServiceRepository = businessServiceRepository;
        }
    }
}
