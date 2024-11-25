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
    public static class BusinessInfoMapper
    {
        public static BusinessInfoDTO ToDto(BusinessInfo businessInfo)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessInfo, BusinessInfoDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessInfoDTO businessInfoDto = mapper.Map<BusinessInfoDTO>(businessInfo);
            return businessInfoDto;
        }
        public static BusinessInfo ToModel(BusinessInfoDTO businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessInfoDTO, BusinessInfo>();
            });

            var mapper = config.CreateMapper();
            BusinessInfo businessAppointmentmodel = mapper.Map<BusinessInfo>(businessAppointment);
            return businessAppointmentmodel;
        }
        public static List<BusinessInfoDTO> ToDtoList(List<BusinessInfo> businessAppointments)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessInfo, BusinessInfoDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessInfoDTO> businessDto = mapper.Map<List<BusinessInfoDTO>>(businessAppointments);
            return businessDto;
        }
    }
}
