using Appointment.Core.Aggregates.Business;
using Appointment.Core.Aggregates.Customer;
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
        private readonly IRepository<CustomerFavorite> _favoriteRepository;
        private readonly ILocationService _locations;

        public BusinessServices(IRepository<Business> businessRepository, IRepository<BusinessInfo> infoRepository, IRepository<BusinessSector> sectorRepository, IRepository<CustomerFavorite> favoriteRepository, ILocationService locations)
        {
            _locations = locations;
            _businessRepository = businessRepository;
            _infoRepository = infoRepository;
            _sectorRepository = sectorRepository;
            _favoriteRepository = favoriteRepository;
        }

        public async Task<List<BusinessSummaryDto>> SearchAsync(BusinessSearchQuery query, int? customerId = null)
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

            var hasOrigin = query.Latitude.HasValue && query.Longitude.HasValue;
            if (query.OnlyWithLocation || (hasOrigin && query.RadiusKm.HasValue))
                q = q.Where(b => b.BusinessInfo != null && b.BusinessInfo.Latitude != null && b.BusinessInfo.Longitude != null);

            if (hasOrigin && query.RadiusKm.HasValue)
            {
                // Önce veritabanında kaba bir kutu filtresi, sonra bellekte kesin mesafe.
                var (minLat, maxLat, minLng, maxLng) = GeoMath.BoundingBox(query.Latitude!.Value, query.Longitude!.Value, query.RadiusKm.Value);
                q = q.Where(b => b.BusinessInfo!.Latitude >= minLat && b.BusinessInfo.Latitude <= maxLat
                              && b.BusinessInfo.Longitude >= minLng && b.BusinessInfo.Longitude <= maxLng);
            }

            var list = await q.OrderBy(b => b.Name).Take(hasOrigin ? 1000 : 200).ToListAsync();
            var result = list.Select(b => b.ToSummaryDto()).ToList();

            if (hasOrigin)
            {
                GeoMath.FillDistances(result, query.Latitude!.Value, query.Longitude!.Value);
                if (query.RadiusKm.HasValue)
                    result = result.Where(b => b.DistanceKm <= query.RadiusKm.Value).ToList();
                result = result.OrderBy(b => b.DistanceKm ?? double.MaxValue).ThenBy(b => b.Name).Take(200).ToList();
            }

            if (customerId.HasValue && result.Count > 0)
            {
                var favoriteIds = (await _favoriteRepository.Query()
                    .Where(f => f.CustomerId == customerId.Value)
                    .Select(f => f.BusinessId)
                    .ToListAsync()).ToHashSet();
                foreach (var b in result) b.IsFavorite = favoriteIds.Contains(b.No);
            }
            return result;
        }

        public async Task<BusinessDetailDto> GetBusinessByIdAsync(int id, int? customerId = null)
        {
            var business = await LoadDetailAsync(id);
            var dto = business.ToDetailDto();
            if (customerId.HasValue)
                dto.IsFavorite = await _favoriteRepository.AnyAsync(f => f.CustomerId == customerId.Value && f.BusinessId == id);
            return dto;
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
            // Liste gelmeden önce serbest yazılmış il/ilçe, değiştirilmediği sürece kaydı engellemez.
            if (request.City != info?.City || request.Region != info?.Region)
                (request.City, request.Region) = _locations.Resolve(request.City, request.Region);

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

    public class FavoriteService : IFavoriteService
    {
        private readonly IRepository<CustomerFavorite> _favoriteRepository;
        private readonly IRepository<Business> _businessRepository;

        public FavoriteService(IRepository<CustomerFavorite> favoriteRepository, IRepository<Business> businessRepository)
        {
            _favoriteRepository = favoriteRepository;
            _businessRepository = businessRepository;
        }

        public async Task<List<BusinessSummaryDto>> GetFavoritesAsync(int customerId, double? latitude = null, double? longitude = null)
        {
            var favoriteIds = _favoriteRepository.Query().Where(f => f.CustomerId == customerId).Select(f => f.BusinessId);
            var businesses = await _businessRepository.Query().AsNoTracking()
                .Include(b => b.BusinessSector)
                .Include(b => b.BusinessInfo)
                .Include(b => b.BusinessServices)
                .Where(b => favoriteIds.Contains(b.No))
                .OrderBy(b => b.Name)
                .ToListAsync();

            var result = businesses.Select(b => b.ToSummaryDto()).ToList();
            foreach (var b in result) b.IsFavorite = true;
            if (latitude.HasValue && longitude.HasValue)
                GeoMath.FillDistances(result, latitude.Value, longitude.Value);
            return result;
        }

        public async Task AddAsync(int customerId, int businessId)
        {
            if (!await _businessRepository.AnyAsync(b => b.No == businessId))
                throw new NotFoundException($"İşletme bulunamadı (No: {businessId}).");
            if (await _favoriteRepository.AnyAsync(f => f.CustomerId == customerId && f.BusinessId == businessId))
                return;
            await _favoriteRepository.AddAsync(new CustomerFavorite { CustomerId = customerId, BusinessId = businessId });
        }

        public async Task RemoveAsync(int customerId, int businessId)
        {
            var favorite = await _favoriteRepository.Query()
                .FirstOrDefaultAsync(f => f.CustomerId == customerId && f.BusinessId == businessId);
            if (favorite != null)
                await _favoriteRepository.DeleteAsync(favorite);
        }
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
