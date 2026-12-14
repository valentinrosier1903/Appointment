using Appointment.Core.Aggregates.Business;
using Appointment.Data.Repositories;
using Appointment.Service.DTOs;
using Appointment.Service.Exceptions;
using Appointment.Service.Interfaces;
using Appointment.Service.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Service.Implementations
{
    public class BusinessServices : IBusinessServices
    {
        private readonly IRepository<Business> _businessRepository;
        private readonly IRepository<BusinessInfo> _infoRepository;
        private readonly IRepository<BusinessSector> _sectorRepository;

        public BusinessServices(IRepository<Business> businessRepository, IRepository<BusinessInfo> infoRepository, IRepository<BusinessSector> sectorRepository)
        {
            _businessRepository = businessRepository;
            _infoRepository = infoRepository;
            _sectorRepository = sectorRepository;
        }

        public async Task<List<BusinessSummaryDto>> SearchAsync(BusinessSearchQuery query)
        {
            var q = _businessRepository.Query()
                .AsNoTracking()
                .Include(b => b.BusinessSector)
                .Include(b => b.BusinessInfo)
                .Include(b => b.BusinessServices)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                q = q.Where(b => b.Name.Contains(term) || b.BusinessServices.Any(s => !s.IsDeleted && s.Name.Contains(term)));
            }
            if (query.SectorId is > 0)
                q = q.Where(b => b.BusinessSectorId == query.SectorId);
            if (!string.IsNullOrWhiteSpace(query.City))
            {
                var city = query.City.Trim();
                q = q.Where(b => b.BusinessInfo != null && b.BusinessInfo.City != null && b.BusinessInfo.City.Contains(city));
            }

            var list = await q.OrderBy(b => b.Name).Take(200).ToListAsync();
            return list.Select(b => b.ToSummaryDto()).ToList();
        }

        public async Task<BusinessDetailDto> GetBusinessByIdAsync(int id)
        {
            var business = await LoadDetailAsync(id);
            return business.ToDetailDto();
        }

        public async Task<BusinessDetailDto> UpdateBusinessAsync(int id, UpdateBusinessRequest request)
        {
            var business = await _businessRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"İşletme bulunamadı (No: {id}).");
            if (!await _sectorRepository.AnyAsync(s => s.No == request.BusinessSectorId))
                throw new BusinessRuleException("Geçersiz sektör.");

            business.Name = request.Name.Trim();
            business.BusinessSectorId = request.BusinessSectorId;
            business.PhoneCountryCode = request.PhoneCountryCode;
            business.PhoneNumber = request.PhoneNumber.Trim();
            business.AuthorisedName = request.AuthorisedName.Trim();
            await _businessRepository.UpdateAsync(business);

            return await GetBusinessByIdAsync(id);
        }

        public async Task<BusinessInfoDto> UpdateBusinessInfoAsync(int businessId, BusinessInfoDto request)
        {
            if (!await _businessRepository.AnyAsync(b => b.No == businessId))
                throw new NotFoundException($"İşletme bulunamadı (No: {businessId}).");

            var info = await _infoRepository.Query().FirstOrDefaultAsync(i => i.BusinessId == businessId);
            if (info == null)
            {
                info = new BusinessInfo { BusinessId = businessId };
                info.Apply(request);
                await _infoRepository.AddAsync(info);
            }
            else
            {
                info.Apply(request);
                await _infoRepository.UpdateAsync(info);
            }
            return info.ToDto();
        }

        public async Task DeleteBusinessAsync(int id)
        {
            var business = await _businessRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"İşletme bulunamadı (No: {id}).");
            await _businessRepository.DeleteAsync(business);
        }

        private async Task<Business> LoadDetailAsync(int id) =>
            await _businessRepository.Query()
                .AsNoTracking()
                .AsSplitQuery()
                .Include(b => b.BusinessSector)
                .Include(b => b.BusinessInfo)
                .Include(b => b.BusinessServices)
                .Include(b => b.WorkHours)
                .Include(b => b.Employees).ThenInclude(e => e.EmployeesServices)
                .FirstOrDefaultAsync(b => b.No == id)
            ?? throw new NotFoundException($"İşletme bulunamadı (No: {id}).");
    }

    public class BusinessSectorService : IBusinessSectorService
    {
        private readonly IRepository<BusinessSector> _sectorRepository;

        public BusinessSectorService(IRepository<BusinessSector> sectorRepository)
        {
            _sectorRepository = sectorRepository;
        }

        public async Task<List<BusinessSectorDto>> GetAllBusinessSectorAsync()
        {
            var sectors = await _sectorRepository.Query().AsNoTracking().OrderBy(s => s.No).ToListAsync();
            return sectors.Select(s => s.ToDto()).ToList();
        }
    }

    public class BusinessServicesService : IBusinessServicesService
    {
        private readonly IRepository<BusinessService> _serviceRepository;

        public BusinessServicesService(IRepository<BusinessService> serviceRepository)
        {
            _serviceRepository = serviceRepository;
        }

        public async Task<List<BusinessServiceDto>> GetByBusinessAsync(int businessId)
        {
            var services = await _serviceRepository.Query().AsNoTracking()
                .Where(s => s.BusinessId == businessId)
                .OrderBy(s => s.Order).ThenBy(s => s.Name)
                .ToListAsync();
            return services.Select(s => s.ToDto()).ToList();
        }

        public async Task<BusinessServiceDto> CreateAsync(int businessId, SaveBusinessServiceRequest request)
        {
            var service = new BusinessService { BusinessId = businessId };
            service.Apply(request);
            await _serviceRepository.AddAsync(service);
            return service.ToDto();
        }

        public async Task<BusinessServiceDto> UpdateAsync(int businessId, int serviceId, SaveBusinessServiceRequest request)
        {
            var service = await GetOwnedAsync(businessId, serviceId);
            service.Apply(request);
            await _serviceRepository.UpdateAsync(service);
            return service.ToDto();
        }

        public async Task DeleteAsync(int businessId, int serviceId)
        {
            var service = await GetOwnedAsync(businessId, serviceId);
            await _serviceRepository.DeleteAsync(service);
        }

        private async Task<BusinessService> GetOwnedAsync(int businessId, int serviceId)
        {
            var service = await _serviceRepository.GetByIdAsync(serviceId)
                ?? throw new NotFoundException($"Hizmet bulunamadı (No: {serviceId}).");
            if (service.BusinessId != businessId)
                throw new ForbiddenException("Bu hizmet işletmenize ait değil.");
            return service;
        }
    }

    public class BusinessWorkDateHourService : IBusinessWorkDateHourService
    {
        private readonly IRepository<BusinessWorkDateHour> _workHourRepository;

        public BusinessWorkDateHourService(IRepository<BusinessWorkDateHour> workHourRepository)
        {
            _workHourRepository = workHourRepository;
        }

        public async Task<List<WorkHourDto>> GetByBusinessAsync(int businessId)
        {
            var hours = await _workHourRepository.Query().AsNoTracking()
                .Where(w => w.BusinessId == businessId)
                .ToListAsync();
            return hours.OrderBy(w => ((int)w.DayOfWeek + 6) % 7).Select(w => w.ToDto()).ToList();
        }

        public async Task<List<WorkHourDto>> SaveAsync(int businessId, List<WorkHourDto> workHours)
        {
            if (workHours.GroupBy(w => w.DayOfWeek).Any(g => g.Count() > 1))
                throw new BusinessRuleException("Her gün yalnızca bir kez gönderilmelidir.");
            foreach (var w in workHours.Where(w => w.IsActive && w.StartHour >= w.EndHour))
                throw new BusinessRuleException($"{w.DayOfWeek} için başlangıç saati bitiş saatinden önce olmalıdır.");

            var existing = await _workHourRepository.Query().Where(w => w.BusinessId == businessId).ToListAsync();
            foreach (var dto in workHours)
            {
                var row = existing.FirstOrDefault(e => e.DayOfWeek == dto.DayOfWeek);
                if (row == null)
                {
                    row = new BusinessWorkDateHour { BusinessId = businessId, DayOfWeek = dto.DayOfWeek };
                    existing.Add(row);
                    await _workHourRepository.AddAsync(Apply(row, dto));
                }
                else
                {
                    Apply(row, dto);
                }
            }
            await _workHourRepository.SaveChangesAsync();
            return await GetByBusinessAsync(businessId);
        }

        private static BusinessWorkDateHour Apply(BusinessWorkDateHour row, WorkHourDto dto)
        {
            row.StartHour = dto.StartHour;
            row.EndHour = dto.EndHour;
            row.IsActive = dto.IsActive;
            return row;
        }
    }
}
