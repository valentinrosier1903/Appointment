using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Employee;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Appointment.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.LastName).HasMaxLength(100);
            builder.Ignore(b => b.FullName);

            builder.HasOne(e => e.EmployeePermission)
                   .WithOne()
                   .HasForeignKey<EmployeePermission>(p => p.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.EmployeesServices)
                   .WithOne()
                   .HasForeignKey(s => s.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }

    public class EmployeePermissionConfiguration : IEntityTypeConfiguration<EmployeePermission>
    {
        public void Configure(EntityTypeBuilder<EmployeePermission> builder)
        {
            builder.HasKey(b => b.No);
        }
    }

    public class EmployeesServiceConfiguration : IEntityTypeConfiguration<EmployeesService>
    {
        public void Configure(EntityTypeBuilder<EmployeesService> builder)
        {
            builder.HasKey(b => b.No);
            builder.HasIndex(b => new { b.EmployeeId, b.BusinessServiceId }).IsUnique();
            builder.HasOne<BusinessService>()
                   .WithMany()
                   .HasForeignKey(b => b.BusinessServiceId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
