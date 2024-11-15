using Appointment.Data.Entities;
using Appointment.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Repositories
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

    }
}
