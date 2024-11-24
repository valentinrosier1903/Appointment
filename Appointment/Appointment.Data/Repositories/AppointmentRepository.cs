using Appointment.Core.Aggregates.Appointment;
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
    public class AppointmentRepository : IAppointmentRepository<BusinessAppointment>
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BusinessAppointment appointment)
        {
            await _context.BusinessAppointment.AddAsync(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(BusinessAppointment appointment)
        {
            _context.BusinessAppointment.Remove(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BusinessAppointment>> GetAllAsync()
        {
            return await _context.BusinessAppointment.ToListAsync();
        }

        public async Task<BusinessAppointment> GetByIdAsync(int id)
        {
            return await _context.BusinessAppointment
            .FirstOrDefaultAsync(b => b.No == id);
        }

        public async Task UpdateAsync(BusinessAppointment appointment)
        {
            _context.BusinessAppointment.Update(appointment);
            await _context.SaveChangesAsync();
        }
    }
}
