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
    public static class BusinessSectorMapper
    {
        public static BusinessSectorDTO ToDto(BusinessSector businesssector)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessSector, BusinessSectorDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessSectorDTO businesssectorDto = mapper.Map<BusinessSectorDTO>(businesssector);
            return businesssectorDto;
        }
        public static BusinessSector ToModel(BusinessSectorDTO businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessSectorDTO, BusinessSector>();
            });

            var mapper = config.CreateMapper();
            BusinessSector businesssectormodel = mapper.Map<BusinessSector>(businessAppointment);
            return businesssectormodel;
        }
        public static List<BusinessSectorDTO> ToDtoList(List<BusinessSector> businessAppointments)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessSector, BusinessSectorDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessSectorDTO> businesssectorDto = mapper.Map<List<BusinessSectorDTO>>(businessAppointments);
            return businesssectorDto;
        }
    }
}
