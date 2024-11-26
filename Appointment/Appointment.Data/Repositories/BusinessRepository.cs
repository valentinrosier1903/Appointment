using Appointment.Core.Aggregates.Business;
using Appointment.Data.Context;
using Appointment.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Repositories
{
    public class BusinessRepository : IBusinessRepository<Business>
    {
        private readonly AppDbContext _context;

        public BusinessRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Business> AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);
            await _context.SaveChangesAsync();
            return business;
        }

        public async Task DeleteAsync(Business business)
        {
            _context.Businesses.Remove(business);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Business>> GetAllAsync()
        {
            return await _context.Businesses
                     .Include(b => b.BusinessInfo)
                     .Include(b => b.BusinessServices)
                     .Include(b =>b.BusinessWorkDateHour)
                     .Include(b=>b.BusinessSector)
                     .Include(b=>b.Employees)
                     .ToListAsync();
            //return await _context.Businesses.ToListAsync();
        }

        public Task<List<Business>> GetByFilterAsync(Func<Business, bool> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<Business> GetByIdAsync(int id)
        {
            return await _context.Businesses
                    .Include(b => b.BusinessInfo)
                    .Include(b => b.BusinessServices)
                    .FirstOrDefaultAsync(b => b.No == id);
            //return await _context.Businesses
            //.FirstOrDefaultAsync(b => b.No == id);
        }

        public async Task<Business> UpdateAsync(Business business)
        {
            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();
            var updatedBusiness = await GetByIdAsync(business.No);
            return updatedBusiness;
        }
    }
    public class BusinessSectorRepository : IBusinessRepository<BusinessSector>
    {
        private readonly AppDbContext _context;
        public BusinessSectorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<BusinessSector> AddAsync(BusinessSector businesssector)
        {
            await _context.BusinessSectors.AddAsync(businesssector);
            await _context.SaveChangesAsync();
            return businesssector;
        }
        public async Task DeleteAsync(BusinessSector business)
        {
            _context.BusinessSectors.Remove(business);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessSector>> GetAllAsync()
        {
            return await _context.BusinessSectors.ToListAsync();
        }

        public Task<List<BusinessSector>> GetByFilterAsync(Func<BusinessSector, bool> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<BusinessSector> GetByIdAsync(int id)
        {
            return await _context.BusinessSectors
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task<BusinessSector> UpdateAsync(BusinessSector sector)
        {
            _context.BusinessSectors.Update(sector);
            await _context.SaveChangesAsync();
            var updatedBusinessSector = await GetByIdAsync(sector.No);
            return updatedBusinessSector;
        }
    }
    public class BusinessInfoRepository : IBusinessRepository<BusinessInfo>
    {
        private readonly AppDbContext _context;
        public BusinessInfoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<BusinessInfo> AddAsync(BusinessInfo business)
        {
            await _context.BusinessInfo.AddAsync(business);
            await _context.SaveChangesAsync();
            return business;
        }
        public async Task DeleteAsync(BusinessInfo business)
        {
            _context.BusinessInfo.Remove(business);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessInfo>> GetAllAsync()
        {
            return await _context.BusinessInfo.ToListAsync();
        }

        public Task<List<BusinessInfo>> GetByFilterAsync(Func<BusinessInfo, bool> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<BusinessInfo> GetByIdAsync(int id)
        {
            return await _context.BusinessInfo
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task<BusinessInfo> UpdateAsync(BusinessInfo info)
        {
            _context.BusinessInfo.Update(info);
            await _context.SaveChangesAsync();
            var infos= await GetByIdAsync(info.No);
            return infos;

        }
    }
    public class BusinessServiceRepository : IBusinessRepository<BusinessService>
    {
        private readonly AppDbContext _context;
        public BusinessServiceRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<BusinessService> AddAsync(BusinessService businessservice)
        {
            await _context.BusinessServices.AddAsync(businessservice);
            await _context.SaveChangesAsync();
            return businessservice;
        }
        public async Task DeleteAsync(BusinessService businessservice)
        {
            _context.BusinessServices.Remove(businessservice);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessService>> GetAllAsync()
        {
            return await _context.BusinessServices.ToListAsync();
        }

        public Task<List<BusinessService>> GetByFilterAsync(Func<BusinessService, bool> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<BusinessService> GetByIdAsync(int id)
        {
            return await _context.BusinessServices
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task<BusinessService> UpdateAsync(BusinessService businessservice)
        {
            _context.BusinessServices.Update(businessservice);
            await _context.SaveChangesAsync();
            var services = await GetByIdAsync(businessservice.No);
            return services;
        }
    }
    public class BusinessWorkDateHourRepository : IBusinessRepository<BusinessWorkDateHour>
    {
        private readonly AppDbContext _context;
        public BusinessWorkDateHourRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<BusinessWorkDateHour> AddAsync(BusinessWorkDateHour businessWork)
        {
            await _context.BusinessWorkDateHours.AddAsync(businessWork);
            await _context.SaveChangesAsync();
            return businessWork;
        }
        public async Task DeleteAsync(BusinessWorkDateHour businessWork)
        {
            _context.BusinessWorkDateHours.Remove(businessWork);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessWorkDateHour>> GetAllAsync()
        {
            return await _context.BusinessWorkDateHours.ToListAsync();
        }

        public Task<List<BusinessWorkDateHour>> GetByFilterAsync(Func<BusinessWorkDateHour, bool> filter)
        {
            throw new NotImplementedException();
        }

        public async Task<BusinessWorkDateHour> GetByIdAsync(int id)
        {
            return await _context.BusinessWorkDateHours
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task<BusinessWorkDateHour> UpdateAsync(BusinessWorkDateHour business)
        {
            _context.BusinessWorkDateHours.Update(business);
            await _context.SaveChangesAsync();
            var work = await GetByIdAsync(business.No);
            return work;
        }
    }
}
