using Appointment.Core.Aggregates.Appointment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Appointment.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<BusinessAppointment>
    {
        public void Configure(EntityTypeBuilder<BusinessAppointment> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Price).HasPrecision(18, 2);
            builder.Property(b => b.CommissionAmount).HasPrecision(18, 2);
            builder.Property(b => b.Notes).HasMaxLength(1000);
            builder.Ignore(b => b.IsActive);

            builder.HasIndex(b => new { b.BusinessId, b.AppointmentDate });
            builder.HasIndex(b => b.CustomerId);

            // SQL Server birden fazla cascade yolu kabul etmediğinden ilişkiler NoAction.
            builder.HasOne(b => b.Business).WithMany().HasForeignKey(b => b.BusinessId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(b => b.Employee).WithMany().HasForeignKey(b => b.EmployeeId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(b => b.Customer).WithMany().HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(b => b.BusinessService).WithMany().HasForeignKey(b => b.BusinessServiceId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
