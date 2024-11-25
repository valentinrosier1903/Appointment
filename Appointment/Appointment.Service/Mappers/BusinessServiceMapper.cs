using Appointment.Core.Aggregates.Business;
using Appointment.Service.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Mappers
{
    public static class BusinessServiceMapper
    {
        public static BusinessServiceDTO ToDto(BusinessService businessservice)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessService, BusinessServiceDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessServiceDTO businessServiceDto = mapper.Map<BusinessServiceDTO>(businessservice);
            return businessServiceDto;
        }
    }
}
