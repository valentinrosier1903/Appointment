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
            builder.Property(b => b.CommissionRate).HasPrecision(5, 2);
            builder.Ignore(b => b.FullName);
            builder.Ignore(b => b.HasAccess);
            builder.Ignore(b => b.HasInvite);
            builder.Property(b => b.InviteEmail).HasMaxLength(200);
            builder.HasIndex(b => b.InviteEmail);
            // Aynı hesap bir işletmede yalnızca bir kez çalışan olabilir.
            builder.HasIndex(b => new { b.BusinessId, b.CustomerId }).IsUnique();
            builder.HasOne<Appointment.Core.Aggregates.Customer.Customer>()
                   .WithMany()
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.NoAction);
            builder.Property(b => b.LoginEmail).HasMaxLength(200);
            builder.HasIndex(b => b.LoginEmail).IsUnique();
            builder.Property(b => b.InviteCodeHash).HasMaxLength(64);
            builder.HasIndex(b => b.InviteCodeHash).IsUnique();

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

    public class EmployeeTimeOffConfiguration : IEntityTypeConfiguration<EmployeeTimeOff>
    {
        public void Configure(EntityTypeBuilder<EmployeeTimeOff> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Note).HasMaxLength(200);
            builder.HasIndex(b => new { b.EmployeeId, b.Date });
            builder.HasOne<Employee>()
                   .WithMany()
                   .HasForeignKey(b => b.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
