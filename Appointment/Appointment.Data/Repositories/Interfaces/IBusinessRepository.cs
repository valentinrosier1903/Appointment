using Appointment.Core.Aggregates.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.Repositories.Interfaces
{
    public interface IBusinessRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> AddAsync(T business);
        Task<T> UpdateAsync(T business);
        Task DeleteAsync(T business);
        Task<List<T>> GetByFilterAsync(Func<T, bool> filter);
    }
}
