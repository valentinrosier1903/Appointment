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
    public static class BusinessWorkDateHourMapper
    {
        public static BusinessWorkDateHourDTO ToDto(BusinessWorkDateHour businessWorkdatehour)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessWorkDateHour, BusinessWorkDateHourDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessWorkDateHourDTO businessDto = mapper.Map<BusinessWorkDateHourDTO>(businessWorkdatehour);
            return businessDto;
        }
        public static BusinessWorkDateHour ToModel(BusinessWorkDateHourDTO businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessWorkDateHourDTO, BusinessWorkDateHour>();
            });

            var mapper = config.CreateMapper();
            BusinessWorkDateHour businesssectormodel = mapper.Map<BusinessWorkDateHour>(businessAppointment);
            return businesssectormodel;
        }
        public static List<BusinessWorkDateHourDTO> ToDtoList(List<BusinessWorkDateHour> businessAppointments)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessWorkDateHour, BusinessWorkDateHourDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessWorkDateHourDTO> businesssectorDto = mapper.Map<List<BusinessWorkDateHourDTO>>(businessAppointments);
            return businesssectorDto;
        }
    }
}
