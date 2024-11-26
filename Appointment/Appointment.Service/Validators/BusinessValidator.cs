using Appointment.Service.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.Validators
{
    public class CreateBusinessValidator : AbstractValidator<BusinessDto>
    {
        public CreateBusinessValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
            RuleFor(x => x.BusinessSector).NotEmpty().WithMessage("Sector is required.");
        }
    }
}
