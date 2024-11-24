using Appointment.Core.Aggregates.Business;
using Appointment.Service.DTOs;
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
            return new BusinessDto
            {
                Name = business.Name,
                 AuthorisedName = business.AuthorisedName,
                BusinessSector = business.BusinessSector,
                Mail = business.Mail,
                Password = business.Password,
                PhoneNumber = business.PhoneNumber,
                PhoneCountryCode = business.PhoneCountryCode,
                 
            };
        }
    }

}
