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
        public async Task AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);
            await _context.SaveChangesAsync();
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
                     .ToListAsync();
            //return await _context.Businesses.ToListAsync();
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

        public async Task UpdateAsync(Business business)
        {
            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();
        }
    }
    public class BusinessSectorRepository : IBusinessRepository<BusinessSector>
    {
        private readonly AppDbContext _context;
        public BusinessSectorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BusinessSector business)
        {
            await _context.BusinessSectors.AddAsync(business);
            await _context.SaveChangesAsync();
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
        public async Task<BusinessSector> GetByIdAsync(int id)
        {
            return await _context.BusinessSectors
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task UpdateAsync(BusinessSector business)
        {
            _context.BusinessSectors.Update(business);
            await _context.SaveChangesAsync();
        }
    }
    public class BusinessInfoRepository : IBusinessRepository<BusinessInfo>
    {
        private readonly AppDbContext _context;
        public BusinessInfoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BusinessInfo business)
        {
            await _context.BusinessInfo.AddAsync(business);
            await _context.SaveChangesAsync();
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
        public async Task<BusinessInfo> GetByIdAsync(int id)
        {
            return await _context.BusinessInfo
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task UpdateAsync(BusinessInfo business)
        {
            _context.BusinessInfo.Update(business);
            await _context.SaveChangesAsync();
        }
    }
    public class BusinessServiceRepository : IBusinessRepository<BusinessService>
    {
        private readonly AppDbContext _context;
        public BusinessServiceRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BusinessService business)
        {
            await _context.BusinessServices.AddAsync(business);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(BusinessService business)
        {
            _context.BusinessServices.Remove(business);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessService>> GetAllAsync()
        {
            return await _context.BusinessServices.ToListAsync();
        }
        public async Task<BusinessService> GetByIdAsync(int id)
        {
            return await _context.BusinessServices
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task UpdateAsync(BusinessService business)
        {
            _context.BusinessServices.Update(business);
            await _context.SaveChangesAsync();
        }
    }
    public class BusinessWorkDateHourRepository : IBusinessRepository<BusinessWorkDateHour>
    {
        private readonly AppDbContext _context;
        public BusinessWorkDateHourRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BusinessWorkDateHour business)
        {
            await _context.BusinessWorkDateHours.AddAsync(business);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(BusinessWorkDateHour business)
        {
            _context.BusinessWorkDateHours.Remove(business);
            await _context.SaveChangesAsync();
        }
        public async Task<List<BusinessWorkDateHour>> GetAllAsync()
        {
            return await _context.BusinessWorkDateHours.ToListAsync();
        }
        public async Task<BusinessWorkDateHour> GetByIdAsync(int id)
        {
            return await _context.BusinessWorkDateHours
            .FirstOrDefaultAsync(b => b.No == id);
        }
        public async Task UpdateAsync(BusinessWorkDateHour business)
        {
            _context.BusinessWorkDateHours.Update(business);
            await _context.SaveChangesAsync();
        }
    }
}
