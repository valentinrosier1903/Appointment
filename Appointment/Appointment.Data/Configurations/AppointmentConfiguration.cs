using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Appointment.Core.Aggregates.Appointment;

namespace Appointment.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<BusinessAppointment>
    {
        public void Configure(EntityTypeBuilder<BusinessAppointment> builder)
        {
            builder.HasKey(b => b.No);


            // Diğer ayarlar burada yapılabilir
        }
    }
}
