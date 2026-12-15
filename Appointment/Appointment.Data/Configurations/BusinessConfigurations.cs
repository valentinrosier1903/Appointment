using Appointment.Core.Aggregates.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Appointment.Data.Configurations
{
    public class BusinessConfiguration : IEntityTypeConfiguration<Business>
    {
        public void Configure(EntityTypeBuilder<Business> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Mail).IsRequired().HasMaxLength(200);
            builder.HasIndex(b => b.Mail).IsUnique();
            builder.Property(b => b.PhoneCountryCode).HasMaxLength(8);
            builder.Property(b => b.PhoneNumber).HasMaxLength(32);
            builder.Property(b => b.AuthorisedName).HasMaxLength(200);
            builder.Property(b => b.PasswordHash).IsRequired();

            builder.HasOne(b => b.BusinessSector)
                   .WithMany()
                   .HasForeignKey(b => b.BusinessSectorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.BusinessInfo)
                   .WithOne()
                   .HasForeignKey<BusinessInfo>(i => i.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.BusinessServices)
                   .WithOne()
                   .HasForeignKey(s => s.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.WorkHours)
                   .WithOne()
                   .HasForeignKey(w => w.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.Employees)
                   .WithOne()
                   .HasForeignKey(e => e.BusinessId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }

    public class BusinessInfoConfiguration : IEntityTypeConfiguration<BusinessInfo>
    {
        public void Configure(EntityTypeBuilder<BusinessInfo> builder)
        {
            builder.HasKey(b => b.No);
            builder.HasIndex(b => b.BusinessId).IsUnique();
            builder.Property(b => b.City).HasMaxLength(100);
            builder.HasIndex(b => new { b.Latitude, b.Longitude });
        }
    }

    public class BusinessSectorConfiguration : IEntityTypeConfiguration<BusinessSector>
    {
        public void Configure(EntityTypeBuilder<BusinessSector> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.HasQueryFilter(b => !b.IsDeleted);

            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            builder.HasData(
                new BusinessSector { No = 1, Name = "Kuaför", Description = "Kadın kuaförü", CreatedAt = seedDate },
                new BusinessSector { No = 2, Name = "Berber", Description = "Erkek berberi", CreatedAt = seedDate },
                new BusinessSector { No = 3, Name = "Güzellik Merkezi", Description = "Cilt bakımı, epilasyon, manikür", CreatedAt = seedDate },
                new BusinessSector { No = 4, Name = "Diş Kliniği", Description = "Ağız ve diş sağlığı", CreatedAt = seedDate },
                new BusinessSector { No = 5, Name = "Veteriner", Description = "Evcil hayvan sağlığı", CreatedAt = seedDate },
                new BusinessSector { No = 6, Name = "Spor & Fitness", Description = "Kişisel antrenman, pilates, yoga", CreatedAt = seedDate },
                new BusinessSector { No = 7, Name = "Danışmanlık", Description = "Psikolog, diyetisyen, avukat vb.", CreatedAt = seedDate },
                new BusinessSector { No = 8, Name = "Diğer", Description = null, CreatedAt = seedDate });
        }
    }

    public class BusinessServiceConfiguration : IEntityTypeConfiguration<BusinessService>
    {
        public void Configure(EntityTypeBuilder<BusinessService> builder)
        {
            builder.HasKey(b => b.No);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
            builder.Property(b => b.Price).HasPrecision(18, 2);
            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }

    public class BusinessWorkDateHourConfiguration : IEntityTypeConfiguration<BusinessWorkDateHour>
    {
        public void Configure(EntityTypeBuilder<BusinessWorkDateHour> builder)
        {
            builder.HasKey(b => b.No);
            builder.HasIndex(b => new { b.BusinessId, b.DayOfWeek }).IsUnique();
        }
    }
}
