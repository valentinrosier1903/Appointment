using Appointment.Core.Aggregates.Customer;
using Appointment.Service.DTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Mappers
{

    public static class CustomerMapper
    {
        public static CustomerDTO ToDto(Customer customer)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Customer, CustomerDTO>();
            });

            var mapper = config.CreateMapper();
            CustomerDTO customerDTO = mapper.Map<CustomerDTO>(customer);
            return customerDTO;
        }
        public static Customer ToModel(CustomerDTO businessAppointment)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<CustomerDTO, Customer>();
            });

            var mapper = config.CreateMapper();
            Customer customermodel = mapper.Map<Customer>(businessAppointment);
            return customermodel;
        }
        public static List<CustomerDTO> ToDtoList(List<Customer> businessAppointments)
        {
            // Mapping configuration
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Customer, CustomerDTO>();
            });

            var mapper = config.CreateMapper();
            List<CustomerDTO> customerDTOs = mapper.Map<List<CustomerDTO>>(businessAppointments);
            return customerDTOs;
        }

    }
}
