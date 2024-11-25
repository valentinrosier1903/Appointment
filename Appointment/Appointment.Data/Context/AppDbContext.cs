using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Data.Configurations;
using Appointment.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {

        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public AppDbContext CreateDbContext()
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>();
            builder.UseSqlServer(AppConfig.SqlConnString);
            return new AppDbContext(builder.Options);
        }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<BusinessAppointment> BusinessAppointment { get; set; }
        public DbSet<BusinessInfo> BusinessInfo { get; set; }
        public DbSet<BusinessSector> BusinessSectors { get; set; }
        public DbSet<BusinessService> BusinessServices { get; set; }
        public DbSet<BusinessWorkDateHour> BusinessWorkDateHours { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeService> EmployeesService { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new BusinessConfiguration());
            modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
            modelBuilder.ApplyConfiguration(new CustomerConfiguration());
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());

            modelBuilder.Entity<Business>()
          .HasOne(b => b.BusinessInfo)
          .WithOne()
          .HasForeignKey<BusinessInfo>(bi => bi.BusinessId);

            modelBuilder.Entity<Business>()
                .HasOne(b => b.BusinessWorkDateHour)
                .WithOne()
                .HasForeignKey<BusinessWorkDateHour>(bw => bw.BusinessId);

            modelBuilder.Entity<BusinessService>()
                .HasOne<Business>()
                .WithMany(b => b.BusinessServices)
                .HasForeignKey(bs => bs.BusinessId);

            modelBuilder.Entity<BusinessSector>()
                .HasMany<Business>()
                .WithOne(b => b.BusinessSectors)
                .HasForeignKey(b => b.BusinessSector);
            // Diğer konfigürasyonlar burada eklenir
        }

    }
}
