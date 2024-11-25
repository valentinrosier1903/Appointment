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
    public static class BusinessMapper
    {
        public static BusinessDto ToDto(Business business)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Business, BusinessDto>();
                cfg.CreateMap<BusinessService, BusinessServiceDTO>();
                cfg.CreateMap<BusinessInfo, BusinessInfoDTO>();
                cfg.CreateMap<BusinessSector, BusinessSectorDTO>();
                cfg.CreateMap<BusinessWorkDateHour, BusinessWorkDateHourDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessDto businessDto = mapper.Map<BusinessDto>(business);
            return businessDto;
        }
        public static Business ToModel(BusinessDto business)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessDto, Business>();
                cfg.CreateMap<BusinessServiceDTO, BusinessService>();
                cfg.CreateMap<BusinessInfoDTO, BusinessInfo>();
                cfg.CreateMap<BusinessSectorDTO, BusinessSector>();
                cfg.CreateMap<BusinessWorkDateHourDTO, BusinessWorkDateHour>();
            });

            var mapper = config.CreateMapper();
            Business businessDto = mapper.Map<Business>(business);
            return businessDto;
        }
        public static List<BusinessDto> ToDtoList(List<Business> businesses)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Business, BusinessDto>();
                cfg.CreateMap<BusinessService, BusinessServiceDTO>();
                cfg.CreateMap<BusinessInfo, BusinessInfoDTO>();
                cfg.CreateMap<BusinessSector, BusinessSectorDTO>();
                cfg.CreateMap<BusinessWorkDateHour, BusinessWorkDateHourDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessDto> businessDto = mapper.Map<List<BusinessDto>>(businesses);
            return businessDto;
        }
    }

}
