using Appointment.Core.Aggregates.Appointment;
using Appointment.Service.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Mappers
{
    public static class BusinessAppointmentMapper
    {
        public static BusinessAppointmentDTO ToDto(BusinessAppointment businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessAppointment, BusinessAppointmentDTO>();
            });

            var mapper = config.CreateMapper();
            BusinessAppointmentDTO businessAppointmentDto = mapper.Map<BusinessAppointmentDTO>(businessAppointment);
            return businessAppointmentDto;
        }
        public static BusinessAppointment ToModel(BusinessAppointmentDTO businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessAppointmentDTO, BusinessAppointment>();
            });

            var mapper = config.CreateMapper();
            BusinessAppointment businessAppointmentmodel = mapper.Map<BusinessAppointment>(businessAppointment);
            return businessAppointmentmodel;
        }
        public static List<BusinessAppointmentDTO> ToDtoList(List<BusinessAppointment> businessAppointments)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<BusinessAppointment, BusinessAppointmentDTO>();
            });

            var mapper = config.CreateMapper();
            List<BusinessAppointmentDTO> businessDto = mapper.Map<List<BusinessAppointmentDTO>>(businessAppointments);
            return businessDto;
        }
    }
}
