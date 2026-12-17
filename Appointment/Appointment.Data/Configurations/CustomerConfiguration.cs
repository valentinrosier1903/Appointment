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

    public class BusinessCustomerConfiguration : IEntityTypeConfiguration<BusinessCustomer>
    {
        public void Configure(EntityTypeBuilder<BusinessCustomer> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
            builder.Property(b => b.PhoneCountryCode).IsRequired().HasMaxLength(8);
            builder.Property(b => b.MobileNo).IsRequired().HasMaxLength(32);
            builder.Property(b => b.Email).HasMaxLength(200);
            builder.Property(b => b.Notes).HasMaxLength(1000);
            builder.HasIndex(b => new { b.BusinessId, b.PhoneCountryCode, b.MobileNo }).IsUnique();
            builder.HasOne<Business>().WithMany().HasForeignKey(b => b.BusinessId).OnDelete(DeleteBehavior.Cascade);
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

    public class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
    {
        public void Configure(EntityTypeBuilder<UserNotification> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Role).IsRequired().HasMaxLength(32);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Body).IsRequired().HasMaxLength(1000);
            builder.HasIndex(b => new { b.Role, b.UserId, b.IsRead });
        }
    }

    public class PushDeviceConfiguration : IEntityTypeConfiguration<PushDevice>
    {
        public void Configure(EntityTypeBuilder<PushDevice> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Token).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Platform).HasMaxLength(16);
            builder.HasIndex(b => b.Token).IsUnique();
            builder.HasIndex(b => b.BusinessId);
            builder.HasIndex(b => b.CustomerId);
        }
    }

    public class BusinessAnnouncementConfiguration : IEntityTypeConfiguration<BusinessAnnouncement>
    {
        public void Configure(EntityTypeBuilder<BusinessAnnouncement> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(80);
            builder.Property(b => b.Body).IsRequired().HasMaxLength(500);
            builder.HasIndex(b => new { b.BusinessId, b.CreatedAt });
            builder.HasOne<Business>().WithMany().HasForeignKey(b => b.BusinessId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class BusinessExpenseConfiguration : IEntityTypeConfiguration<BusinessExpense>
    {
        public void Configure(EntityTypeBuilder<BusinessExpense> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Amount).HasPrecision(18, 2);
            builder.Property(b => b.Category).IsRequired().HasMaxLength(50);
            builder.Property(b => b.Description).HasMaxLength(200);
            builder.HasIndex(b => new { b.BusinessId, b.Date });
            builder.HasOne<Business>().WithMany().HasForeignKey(b => b.BusinessId).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class PasswordResetCodeConfiguration : IEntityTypeConfiguration<PasswordResetCode>
    {
        public void Configure(EntityTypeBuilder<PasswordResetCode> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Role).IsRequired().HasMaxLength(32);
            builder.Property(b => b.CodeHash).IsRequired();
            builder.HasIndex(b => new { b.Role, b.UserId });
        }
    }
}
