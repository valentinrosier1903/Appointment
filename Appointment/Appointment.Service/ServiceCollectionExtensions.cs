using Appointment.Data.Repositories;
using Appointment.Service.Implementations;
using Appointment.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Appointment.Service
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Repository ve servis katmanı kayıtları. DbContext ayrıca kaydedilmelidir.</summary>
        public static IServiceCollection AddServiceLayer(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<IAppClock, AppClock>();
            services.AddSingleton<ILocationService, LocationService>();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBusinessServices, BusinessServices>();
            services.AddScoped<IBusinessSectorService, BusinessSectorService>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<IBusinessServicesService, BusinessServicesService>();
            services.AddScoped<IBusinessWorkDateHourService, BusinessWorkDateHourService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IEmployeeAccessService, EmployeeAccessService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IBusinessCustomerService, BusinessCustomerService>();
            services.AddScoped<AvailabilityService>();
            services.AddScoped<IAvailabilityService>(sp => sp.GetRequiredService<AvailabilityService>());
            services.AddScoped<IAppointmentService, AppointmentService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IPushDeviceService, PushDeviceService>();
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<IFinanceService, FinanceService>();
            return services;
        }
    }
}
