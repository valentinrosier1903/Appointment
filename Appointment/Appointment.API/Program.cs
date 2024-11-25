using Appointment.Data.Context;
using Appointment.Data.Repositories.Interfaces;
using Appointment.Data.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Appointment.Data.Models;
using Appointment.Service.Interfaces;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Core.Aggregates.Appointment;
using Appointment.Service.Implementations;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Appo", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Swagger");
});

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(AppConfig.SqlConnString));

//builder.Services.AddScoped<IBusinessRepository<Business>, BusinessRepository>();
//builder.Services.AddScoped<IBusinessRepository<BusinessSector>, BusinessSectorRepository>();
//builder.Services.AddScoped<IBusinessRepository<BusinessInfo>, BusinessInfoRepository>();
//builder.Services.AddScoped<IBusinessRepository<BusinessService>, BusinessServiceRepository>();
//builder.Services.AddScoped<IBusinessRepository<BusinessWorkDateHour>, BusinessWorkDateHourRepository>();
//builder.Services.AddScoped<ICustomerRepository<Customer>, CustomerRepository>();
//builder.Services.AddScoped<IEmployeeRepository<Employee>, EmployeeRepository>();
//builder.Services.AddScoped<IAppointmentRepository<BusinessAppointment>, AppointmentRepository>();
//builder.Services.AddScoped<IBusinessServices, BusinessServices>();
//builder.Services.AddScoped<ICustomerService, CustomerService>();
//builder.Services.AddScoped<IEmployeeService, EmployeeService>();
//builder.Services.AddScoped<IAppointmentService, AppointmentService>();
//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
