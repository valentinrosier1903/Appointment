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
        public static BusinessService ToModel(BusinessServiceDTO business)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessServiceDTO, BusinessService>();
            });

            var mapper = config.CreateMapper();
            BusinessService businessserviceDto = mapper.Map<BusinessService>(business);
            return businessserviceDto;
        }
        public static List<BusinessServiceDTO> ToDtoList(List<BusinessService> businesses)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessService, BusinessServiceDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessServiceDTO> businessserviceDto = mapper.Map<List<BusinessServiceDTO>>(businesses);
            return businessserviceDto;
        }
    }
}
