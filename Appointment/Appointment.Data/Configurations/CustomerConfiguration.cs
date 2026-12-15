using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Common;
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
            builder.Property(b => b.PhoneCountryCode).HasMaxLength(8);
            builder.Property(b => b.PasswordHash).IsRequired();
            builder.HasIndex(b => b.LinkedBusinessId).IsUnique();
            builder.HasOne<Business>()
                   .WithMany()
                   .HasForeignKey(b => b.LinkedBusinessId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class CustomerFavoriteConfiguration : IEntityTypeConfiguration<CustomerFavorite>
    {
        public void Configure(EntityTypeBuilder<CustomerFavorite> builder)
        {
            builder.HasKey(b => b.No);
            builder.HasIndex(b => new { b.CustomerId, b.BusinessId }).IsUnique();
            builder.HasOne<Customer>().WithMany().HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(b => b.Business).WithMany().HasForeignKey(b => b.BusinessId).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
    {
        public void Configure(EntityTypeBuilder<ExternalLogin> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Provider).IsRequired().HasMaxLength(32);
            builder.Property(b => b.ProviderKey).IsRequired().HasMaxLength(256);
            builder.Property(b => b.Role).IsRequired().HasMaxLength(32);
            builder.Property(b => b.Email).HasMaxLength(200);
            builder.HasIndex(b => new { b.Provider, b.ProviderKey, b.Role }).IsUnique();
        }
    }
}
