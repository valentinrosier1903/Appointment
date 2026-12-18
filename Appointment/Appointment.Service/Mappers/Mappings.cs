using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
using Appointment.Core.Aggregates.Employee;
using Appointment.Service.DTOs;

namespace Appointment.Service.Mappers
{
    /// <summary>Entity ↔ DTO dönüşümleri.</summary>
    public static class Mappings
    {
        public static BusinessSectorDto ToDto(this BusinessSector s) => new()
        {
            No = s.No,
            Name = s.Name,
            Description = s.Description
        };

        public static BusinessServiceDto ToDto(this BusinessService s) => new()
        {
            No = s.No,
            BusinessId = s.BusinessId,
            Name = s.Name,
            Description = s.Description,
            Price = s.Price,
            Duration = s.Duration,
            Order = s.Order
        };

        public static void Apply(this BusinessService s, SaveBusinessServiceRequest r)
        {
            s.Name = r.Name.Trim();
            s.Description = r.Description;
            s.Price = r.Price;
            s.Duration = r.Duration;
            s.Order = r.Order;
        }

        public static WorkHourDto ToDto(this BusinessWorkDateHour w) => new()
        {
            DayOfWeek = w.DayOfWeek,
            StartHour = w.StartHour,
            EndHour = w.EndHour,
            IsActive = w.IsActive
        };

        public static BusinessInfoDto ToDto(this BusinessInfo? i) => i == null ? new BusinessInfoDto() : new()
        {
            Address = i.Address,
            City = i.City,
            Region = i.Region,
            Country = i.Country,
            PostalCode = i.PostalCode,
            Notes = i.Notes,
            Company = i.Company,
            CompanyPhone = i.CompanyPhone,
            Latitude = i.Latitude,
            Longitude = i.Longitude,
            LogoPath = i.LogoPath
        };

        public static void Apply(this BusinessInfo i, BusinessInfoDto d)
        {
            i.Address = d.Address;
            i.City = d.City;
            i.Region = d.Region;
            i.Country = d.Country;
            i.PostalCode = d.PostalCode;
            i.Notes = d.Notes;
            i.Company = d.Company;
            i.CompanyPhone = d.CompanyPhone;
            i.Latitude = d.Latitude;
            i.Longitude = d.Longitude;
            i.LogoPath = d.LogoPath;
        }

        public static BusinessSummaryDto ToSummaryDto(this Business b)
        {
            var services = b.BusinessServices.Where(s => !s.IsDeleted).ToList();
            return new BusinessSummaryDto
            {
                No = b.No,
                Name = b.Name,
                BusinessSectorId = b.BusinessSectorId,
                SectorName = b.BusinessSector?.Name,
                City = b.BusinessInfo?.City,
                Address = b.BusinessInfo?.Address,
                LogoPath = b.BusinessInfo?.LogoPath,
                ServiceCount = services.Count,
                MinPrice = services.Count > 0 ? services.Min(s => s.Price) : null,
                Latitude = b.BusinessInfo?.Latitude,
                Longitude = b.BusinessInfo?.Longitude
            };
        }

        public static BusinessDetailDto ToDetailDto(this Business b) => new()
        {
            No = b.No,
            Name = b.Name,
            BusinessSectorId = b.BusinessSectorId,
            SectorName = b.BusinessSector?.Name,
            Mail = b.Mail,
            PhoneCountryCode = b.PhoneCountryCode,
            PhoneNumber = b.PhoneNumber,
            AuthorisedName = b.AuthorisedName,
            Info = b.BusinessInfo.ToDto(),
            Services = b.BusinessServices.Where(s => !s.IsDeleted)
                .OrderBy(s => s.Order).ThenBy(s => s.Name).Select(ToDto).ToList(),
            WorkHours = b.WorkHours.OrderBy(w => ((int)w.DayOfWeek + 6) % 7).Select(ToDto).ToList(),
            Employees = b.Employees.Where(e => !e.IsDeleted && e.Status == EmployeeStatus.Active).OrderBy(e => e.FirstName).Select(ToSummaryDto).ToList()
        };

        public static EmployeeSummaryDto ToSummaryDto(this Employee e) => new()
        {
            No = e.No,
            FullName = e.FullName,
            ProfileImagePath = e.ProfileImagePath,
            ServiceIds = e.EmployeesServices.Select(s => s.BusinessServiceId).ToList()
        };

        public static EmployeeDto ToDto(this Employee e) => new()
        {
            No = e.No,
            BusinessId = e.BusinessId,
            FirstName = e.FirstName,
            LastName = e.LastName,
            FullName = e.FullName,
            MobileNo = e.MobileNo,
            Email = e.Email,
            Phone = e.Phone,
            Address = e.Address,
            City = e.City,
            Notes = e.Notes,
            ProfileImagePath = e.ProfileImagePath,
            CommissionRate = e.CommissionRate,
            ServiceIds = e.EmployeesServices.Select(s => s.BusinessServiceId).ToList(),
            Permission = e.EmployeePermission == null ? new EmployeePermissionDto() : new EmployeePermissionDto
            {
                GainSee = e.EmployeePermission.GainSee,
                AppointmentsSee = e.EmployeePermission.AppointmentsSee,
                AddedCustomer = e.EmployeePermission.AddedCustomer,
                AppointmentsManage = e.EmployeePermission.AppointmentsManage
            },
            Access = e.CustomerId != null ? EmployeeAccess.Active : e.HasInvite ? EmployeeAccess.Invited : EmployeeAccess.None,
            IsInTeam = e.Status == EmployeeStatus.Active,
            LoginEmail = e.InviteEmail,
            InviteExpiresAt = e.InviteExpiresAt is { } expires ? DateTime.SpecifyKind(expires, DateTimeKind.Utc) : null
        };

        public static EmployeeTimeOffDto ToDto(this EmployeeTimeOff o) => new()
        {
            No = o.No,
            EmployeeId = o.EmployeeId,
            Date = o.Date,
            StartHour = o.StartHour,
            EndHour = o.EndHour,
            Note = o.Note
        };

        public static void Apply(this Employee e, SaveEmployeeRequest r)
        {
            e.FirstName = r.FirstName.Trim();
            e.LastName = r.LastName.Trim();
            e.MobileNo = r.MobileNo;
            e.Email = string.IsNullOrWhiteSpace(r.Email) ? null : r.Email.Trim();
            e.Phone = r.Phone;
            e.Address = r.Address;
            e.City = r.City;
            e.Notes = r.Notes;
            e.ProfileImagePath = r.ProfileImagePath;
            e.CommissionRate = r.CommissionRate;
            e.EmployeePermission ??= new EmployeePermission { BusinessId = e.BusinessId };
            e.EmployeePermission.GainSee = r.Permission.GainSee;
            e.EmployeePermission.AppointmentsSee = r.Permission.AppointmentsSee;
            e.EmployeePermission.AddedCustomer = r.Permission.AddedCustomer;
            e.EmployeePermission.AppointmentsManage = r.Permission.AppointmentsManage;
        }

        public static CustomerDto ToDto(this Customer c) => new()
        {
            No = c.No,
            Name = c.Name,
            Email = c.Email,
            PhoneCountryCode = c.PhoneCountryCode,
            MobileNo = c.MobileNo,
            LinkedBusinessId = c.LinkedBusinessId,
            AnnouncementsEnabled = c.AnnouncementsEnabled,
            Address = c.Address,
            Phone = c.Phone,
            City = c.City,
            Region = c.Region,
            Country = c.Country,
            PostalCode = c.PostalCode,
            Notes = c.Notes,
            Company = c.Company,
            CompanyPhone = c.CompanyPhone
        };

        public static void Apply(this Customer c, UpdateCustomerRequest r)
        {
            c.Name = r.Name.Trim();
            c.PhoneCountryCode = string.IsNullOrWhiteSpace(r.PhoneCountryCode) ? "+90" : r.PhoneCountryCode.Trim();
            c.MobileNo = r.MobileNo;
            c.Address = r.Address;
            c.Phone = r.Phone;
            c.City = r.City;
            c.Region = r.Region;
            c.Country = r.Country;
            c.PostalCode = r.PostalCode;
            c.Notes = r.Notes;
            c.Company = r.Company;
            c.CompanyPhone = r.CompanyPhone;
        }

        public static AppointmentDto ToDto(this BusinessAppointment a) => new()
        {
            No = a.No,
            BusinessId = a.BusinessId,
            BusinessName = a.Business?.Name ?? string.Empty,
            EmployeeId = a.EmployeeId,
            EmployeeName = a.Employee?.FullName,
            CustomerId = a.CustomerId,
            CustomerName = a.Customer?.Name ?? string.Empty,
            CustomerMobileNo = a.Customer == null ? null : $"{a.Customer.PhoneCountryCode} {a.Customer.MobileNo}".Trim(),
            BusinessServiceId = a.BusinessServiceId,
            ServiceName = a.BusinessService?.Name ?? string.Empty,
            Price = a.Price,
            AppointmentDate = a.AppointmentDate,
            StartHour = a.StartHour,
            EndHour = a.EndHour,
            Notes = a.Notes,
            Status = a.Status,
            CreatedAt = a.CreatedAt
        };
    }
}
