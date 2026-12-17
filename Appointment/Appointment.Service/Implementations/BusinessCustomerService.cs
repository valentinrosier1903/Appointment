using System.Globalization;
using Appointment.Core.Aggregates.Appointment;
using Appointment.Core.Aggregates.Customer;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class BusinessCustomerService : IBusinessCustomerService
    {
        private readonly IRepository<BusinessCustomer> _records;
        private readonly IRepository<Customer> _customers;
        private readonly IRepository<BusinessAppointment> _appointments;

        public BusinessCustomerService(
            IRepository<BusinessCustomer> records,
            IRepository<Customer> customers,
            IRepository<BusinessAppointment> appointments)
        {
            _records = records;
            _customers = customers;
            _appointments = appointments;
        }

        public async Task<List<BusinessCustomerDto>> GetAsync(int businessId)
        {
            var records = await _records.Query().AsNoTracking().Where(r => r.BusinessId == businessId).ToListAsync();
            var result = records.Select(ToDto).ToList();
            var byPhone = result.ToDictionary(r => (r.PhoneCountryCode, r.MobileNo));

            var counts = await _appointments.Query()
                .Where(a => a.BusinessId == businessId)
                .GroupBy(a => a.CustomerId)
                .Select(g => new { CustomerNo = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.CustomerNo, x => x.Count);

            foreach (var customer in await AppointmentCustomersAsync(businessId))
            {
                // İşletmenin eklediği kişi uygulamadan da randevu almışsa tek satırda birleşir; işletmenin verdiği ad kalır.
                if (byPhone.TryGetValue(PhoneKey(customer), out var row) && row.CustomerNo == null)
                {
                    row.CustomerNo = customer.No;
                    row.Email ??= customer.Email;
                    row.AppointmentCount = counts[customer.No];
                    continue;
                }
                result.Add(new BusinessCustomerDto
                {
                    CustomerNo = customer.No,
                    Name = customer.Name,
                    PhoneCountryCode = customer.PhoneCountryCode,
                    MobileNo = customer.MobileNo,
                    Email = customer.Email,
                    AppointmentCount = counts[customer.No]
                });
            }
            return result.OrderBy(r => r.Name, StringComparer.Create(CultureInfo.GetCultureInfo("tr-TR"), ignoreCase: true)).ToList();
        }

        public async Task<BusinessCustomerDto> AddAsync(int businessId, SaveBusinessCustomerRequest request)
        {
            var record = new BusinessCustomer { BusinessId = businessId };
            Apply(record, request);
            if ((await KnownPhonesAsync(businessId)).Contains((record.PhoneCountryCode, record.MobileNo)))
                throw new ConflictException("Bu telefon numarası müşterilerinizde zaten kayıtlı.");
            await _records.AddAsync(record);
            return ToDto(record);
        }

        public async Task<BusinessCustomerDto> UpdateAsync(int businessId, int recordNo, SaveBusinessCustomerRequest request)
        {
            var record = await GetOwnedAsync(businessId, recordNo);
            Apply(record, request);
            if (await _records.AnyAsync(r => r.BusinessId == businessId && r.No != recordNo
                                             && r.PhoneCountryCode == record.PhoneCountryCode && r.MobileNo == record.MobileNo))
                throw new ConflictException("Bu telefon numarası müşterilerinizde zaten kayıtlı.");
            await _records.UpdateAsync(record);
            return ToDto(record);
        }

        public async Task DeleteAsync(int businessId, int recordNo) =>
            await _records.DeleteAsync(await GetOwnedAsync(businessId, recordNo));

        public async Task<ImportCustomersResult> ImportAsync(int businessId, ImportCustomersRequest request)
        {
            var result = new ImportCustomersResult();
            var known = await KnownPhonesAsync(businessId);
            var records = new List<BusinessCustomer>();
            foreach (var item in request.Customers)
            {
                var name = item.Name?.Trim() ?? string.Empty;
                var countryCode = PhoneNumbers.NormalizeCountryCode(item.PhoneCountryCode);
                var mobileNo = PhoneNumbers.NormalizeNumber(item.MobileNo);
                if (name.Length == 0 || countryCode.Length > 8 || !PhoneNumbers.IsValidNumber(mobileNo))
                    result.Invalid++;
                else if (!known.Add((countryCode, mobileNo)))
                    result.AlreadyRegistered++;
                else
                    records.Add(new BusinessCustomer
                    {
                        BusinessId = businessId,
                        Name = name.Length > 200 ? name[..200] : name,
                        PhoneCountryCode = countryCode,
                        MobileNo = mobileNo
                    });
            }
            if (records.Count > 0) await _records.AddRangeAsync(records);
            result.Added = records.Count;
            return result;
        }

        private async Task<List<Customer>> AppointmentCustomersAsync(int businessId)
        {
            var customerIds = _appointments.Query().Where(a => a.BusinessId == businessId).Select(a => a.CustomerId);
            return await _customers.Query().AsNoTracking().Where(c => customerIds.Contains(c.No)).ToListAsync();
        }

        /// <summary>Listede görünen tüm telefonlar; aynı kişi ikinci kez eklenmesin diye.</summary>
        private async Task<HashSet<(string, string)>> KnownPhonesAsync(int businessId)
        {
            var records = await _records.Query().AsNoTracking().Where(r => r.BusinessId == businessId).ToListAsync();
            return records.Select(r => (r.PhoneCountryCode, r.MobileNo))
                .Concat((await AppointmentCustomersAsync(businessId)).Select(PhoneKey))
                .ToHashSet();
        }

        private async Task<BusinessCustomer> GetOwnedAsync(int businessId, int recordNo) =>
            await _records.Query().FirstOrDefaultAsync(r => r.No == recordNo && r.BusinessId == businessId)
            ?? throw new NotFoundException("Müşteri kaydı bulunamadı.");

        private static (string, string) PhoneKey(Customer c) =>
            (PhoneNumbers.NormalizeCountryCode(c.PhoneCountryCode), PhoneNumbers.NormalizeNumber(c.MobileNo));

        private static void Apply(BusinessCustomer record, SaveBusinessCustomerRequest request)
        {
            record.Name = request.Name.Trim();
            record.PhoneCountryCode = PhoneNumbers.NormalizeCountryCode(request.PhoneCountryCode);
            record.MobileNo = PhoneNumbers.NormalizeNumber(request.MobileNo);
            if (!PhoneNumbers.IsValidNumber(record.MobileNo))
                throw new BusinessRuleException("Geçerli bir telefon numarası giriniz.");
            record.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();
            record.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        }

        private static BusinessCustomerDto ToDto(BusinessCustomer r) => new()
        {
            RecordNo = r.No,
            Name = r.Name,
            PhoneCountryCode = r.PhoneCountryCode,
            MobileNo = r.MobileNo,
            Email = r.Email,
            Notes = r.Notes
        };
    }
}
