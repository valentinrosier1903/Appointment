using Appointment.Core.Aggregates.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Appointment.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Email).IsRequired().HasMaxLength(200);
            builder.HasIndex(b => b.Email).IsUnique();
            builder.Property(b => b.MobileNo).HasMaxLength(32);
            builder.Property(b => b.PasswordHash).IsRequired();
        }
    }
}
