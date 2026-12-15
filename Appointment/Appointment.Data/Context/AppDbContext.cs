using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Common;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Business> Businesses => Set<Business>();
        public DbSet<BusinessInfo> BusinessInfos => Set<BusinessInfo>();
        public DbSet<BusinessSector> BusinessSectors => Set<BusinessSector>();
        public DbSet<BusinessService> BusinessServices => Set<BusinessService>();
        public DbSet<BusinessWorkDateHour> BusinessWorkDateHours => Set<BusinessWorkDateHour>();
        public DbSet<BusinessAppointment> BusinessAppointments => Set<BusinessAppointment>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<CustomerFavorite> CustomerFavorites => Set<CustomerFavorite>();
        public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<EmployeePermission> EmployeePermissions => Set<EmployeePermission>();
        public DbSet<EmployeesService> EmployeesServices => Set<EmployeesService>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
