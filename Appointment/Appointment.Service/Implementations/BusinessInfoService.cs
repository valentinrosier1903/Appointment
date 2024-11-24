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
    public class BusinessInfoService : IBusinessInfoService
    {
        private readonly IBusinessRepository<BusinessInfo> _businessInfoRepository;

        public BusinessInfoService(IBusinessRepository<BusinessInfo> businessInfoRepository)
        {
            _businessInfoRepository = businessInfoRepository;
        }
    }
}
